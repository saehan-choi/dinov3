# -*- coding: utf-8 -*-
"""
DINOv3 foreground segmentation (refactor)
- 원본 동작 유지: 데이터 로드, 패치 양자화, 중간 레이어 특징 추출, LOO 학습/평가, 최종 학습, 테스트 이미지 추론/시각화, 모델 저장
- 클래스 인스턴스화 시 __init__에서 전체 파이프라인 자동 실행
"""

import io
import os
import pickle
import tarfile
import urllib.request
from dataclasses import dataclass
from contextlib import nullcontext
from typing import List, Tuple

import numpy as np
import matplotlib.pyplot as plt
from PIL import Image
from scipy import signal
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import precision_recall_curve, average_precision_score
import torch
import torchvision.transforms.functional as TF
from tqdm import tqdm


# =========================
# 1) 설정값 (여기만 고치면 됨)
# =========================
@dataclass
class Config:
    # 모델/가중치
    dinov3_repo_or_dir: str = r"E:/dinov3"  # torch.hub용 로컬 경로
    model_name: str = "dinov3_vits16"
    weights_path: str = r"E:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"

    # 학습/전처리
    patch_size: int = 16
    image_size: int = 768  # 이미지의 '세로'가 patch_size의 배수로 리사이즈되도록 기준
    imagenet_mean: Tuple[float, float, float] = (0.485, 0.456, 0.406)
    imagenet_std: Tuple[float, float, float] = (0.229, 0.224, 0.225)
    c_list: np.ndarray = np.logspace(-7, 0, 8)

    # 데이터 (원본 샘플)
    images_uri: str = "https://dl.fbaipublicfiles.com/dinov3/notebooks/foreground_segmentation/foreground_segmentation_images.tar.gz"
    labels_uri: str = "https://dl.fbaipublicfiles.com/dinov3/notebooks/foreground_segmentation/foreground_segmentation_labels.tar.gz"

    # 결과/테스트
    test_image_url: str = "https://image.news1.kr/system/photos/2025/7/19/7402358/high.jpg/dims/optimize"
    save_dir: str = "."
    final_clf_C: float = 0.1
    max_iter_lr: int = 100000

    # 시각화 옵션
    show_per_image_pr: bool = True  # 이미지별 PR 커브 그릴지 여부
    dpi_plot: int = 300


# 모델명 → 레이어 수
MODEL_TO_NUM_LAYERS = {
    "dinov3_vits16": 12,
    "dinov3_vits16plus": 12,
    "dinov3_vitb16": 12,
    "dinov3_vitl16": 24,
    "dinov3_vith16plus": 32,
    "dinov3_vit7b16": 40,
}


# =========================
# 2) 유틸 함수
# =========================
def load_images_from_remote_tar(tar_uri: str) -> List[Image.Image]:
    images: List[Image.Image] = []
    with urllib.request.urlopen(tar_uri) as f:
        with tarfile.open(fileobj=io.BytesIO(f.read())) as tar:
            for member in tar.getmembers():
                if not member.isfile():
                    continue
                fileobj = tar.extractfile(member)
                if fileobj is None:
                    continue
                img = Image.open(fileobj)
                images.append(img)
    return images


def get_alpha_channel(pil_image: Image.Image) -> Image.Image:
    """
    레이블 tar의 각 PNG에서 alpha 채널(마스크)을 뽑아냄.
    (원본 코드의 labels[i].split()[-1]과 동일 의도)
    """
    return pil_image.split()[-1]  # A 채널


def make_patch_quant_filter(patch: int) -> torch.nn.Conv2d:
    conv = torch.nn.Conv2d(1, 1, patch, stride=patch, bias=False)
    conv.weight.data.fill_(1.0 / (patch * patch))
    for p in conv.parameters():
        p.requires_grad_(False)
    return conv


def resize_to_patch_grid(
    pil_image: Image.Image,
    image_size: int,
    patch_size: int,
) -> torch.Tensor:
    """
    세로 크기를 image_size로 맞추고, 가로는 비율 유지.
    결과 크기를 patch_size 배수로 보정.
    반환: CxHxW (torch.Tensor)
    """
    w, h = pil_image.size
    h_patches = image_size // patch_size
    target_h = h_patches * patch_size
    target_w = int(round((w * target_h) / h))
    target_w = (target_w // patch_size) * patch_size  # 패치 배수 정리
    return TF.to_tensor(TF.resize(pil_image, (target_h, target_w)))


def autocast_ctx(device: str):
    """
    CUDA면 autocast('cuda'), CPU면 no-op.
    (float32 autocast는 의미 없으므로 CPU에선 생략)
    """
    if device == "cuda":
        return torch.autocast(device_type="cuda", dtype=torch.float16)
    return nullcontext()


# =========================
# 3) 파이프라인 클래스
# =========================
class DinoV3ForegroundSeg:
    def __init__(self, cfg: Config = Config()):
        self.cfg = cfg
        self.device = "cuda" if torch.cuda.is_available() else "cpu"

        # 1) 모델 로드
        self.model = self._load_model()

        # 2) 데이터 로드
        self.images, self.labels = self._load_dataset()
        self.n_images = len(self.images)

        # 3) 패치/전처리 준비
        self.patch_quant_filter = make_patch_quant_filter(self.cfg.patch_size)

        # 4) 마스크/이미지 특징 추출
        xs, ys, image_index = self._extract_all_features()

        # 5) LOO 학습/검증 (이미지별 PR 곡선 + 평균 AP vs C)
        self._leave_one_out_eval(xs, ys, image_index)

        # 6) 전체 데이터로 최종 분류기 학습
        self.clf = self._train_final(xs, ys)

        # 7) 테스트 이미지 추론/시각화
        self._test_and_plot()

        # 8) 저장
        self._save_classifier()

    # ---------- 모델 ----------
    def _load_model(self):
        print(f"[Model] Loading DINOv3 from {self.cfg.dinov3_repo_or_dir} (model={self.cfg.model_name})")
        # 허브에서 직접 state_dict 읽어오는 구현의 차이를 흡수하기 위해 try/except
        try:
            model = torch.hub.load(
                repo_or_dir=self.cfg.dinov3_repo_or_dir,
                model=self.cfg.model_name,
                source="local",
                weights=self.cfg.weights_path,
            )
        except TypeError:
            # 일부 구현은 weights 인자를 받지 않고 내부에서 자동 로드
            model = torch.hub.load(
                repo_or_dir=self.cfg.dinov3_repo_or_dir,
                model=self.cfg.model_name,
                source="local",
            )
            # 필요 시 수동 로드 시도 (state_dict 포맷이 다르면 스킵)
            try:
                state = torch.load(self.cfg.weights_path, map_location="cpu")
                if isinstance(state, dict):
                    model.load_state_dict(state, strict=False)
            except Exception as e:
                print(f"[Model] Warn: could not load explicit weights ({e})")

        model.eval()
        # DINOv3의 get_intermediate_layers는 내부에서 장치 텐서를 알아서 처리하므로
        # 입력 텐서만 device에 올려주면 됨.
        return model

    # ---------- 데이터 ----------
    def _load_dataset(self) -> Tuple[List[Image.Image], List[Image.Image]]:
        print("[Data] Downloading images & labels tar...")
        images = load_images_from_remote_tar(self.cfg.images_uri)
        labels = load_images_from_remote_tar(self.cfg.labels_uri)
        assert len(images) == len(labels), f"images={len(images)}, labels={len(labels)}"

        print(f"[Data] Loaded {len(images)} image/mask pairs")
        # 샘플 1장 시각화 (원본 코드와 동일한 4분할 뷰)
        self._preview_sample(images, labels, index=0)
        return images, labels

    def _preview_sample(self, images, labels, index=0):
        image = images[index]
        mask_rgba = labels[index]
        foreground = Image.composite(image, mask_rgba, mask_rgba)

        mask_bg_np = np.copy(np.array(mask_rgba))
        mask_bg_np[:, :, 3] = 255 - mask_bg_np[:, :, 3]
        mask_bg = Image.fromarray(mask_bg_np)
        background = Image.composite(image, mask_bg, mask_bg)

        data_to_show = [image, mask_rgba, foreground, background]
        data_labels = ["Image", "Mask", "Foreground", "Background"]

        plt.figure(figsize=(16, 4), dpi=self.cfg.dpi_plot)
        for i in range(len(data_to_show)):
            plt.subplot(1, len(data_to_show), i + 1)
            plt.imshow(data_to_show[i])
            plt.axis('off')
            plt.title(data_labels[i], fontsize=12)
        plt.show()

    # ---------- 특징 추출 ----------
    def _extract_all_features(self):
        print("[Feat] Extracting patch features & labels...")
        xs, ys, image_index = [], [], []

        n_layers = MODEL_TO_NUM_LAYERS[self.cfg.model_name]

        with torch.inference_mode():
            with autocast_ctx(self.device):
                for i in tqdm(range(self.n_images), desc="Processing images"):
                    # 1) 정답 마스크 (alpha 채널만 뽑아서 패치 평균으로 양자화)
                    mask_alpha = get_alpha_channel(self.labels[i])
                    mask_resized = resize_to_patch_grid(mask_alpha, self.cfg.image_size, self.cfg.patch_size)
                    mask_quant = self.patch_quant_filter(mask_resized.unsqueeze(0)).squeeze().detach().cpu()  # HxW
                    ys.append(mask_quant.view(-1))

                    # 2) 이미지 전처리
                    img = self.images[i].convert("RGB")
                    img_resized = resize_to_patch_grid(img, self.cfg.image_size, self.cfg.patch_size)
                    img_norm = TF.normalize(img_resized, mean=self.cfg.imagenet_mean, std=self.cfg.imagenet_std)
                    img_b = img_norm.unsqueeze(0)  # 1x3xHxW

                    # 3) 중간 레이어 특징 (마지막 레이어 사용: 원본 코드 feats[-1])
                    feats = self.model.get_intermediate_layers(
                        img_b, n=range(n_layers), reshape=True, norm=True
                    )
                    f_last = feats[-1].squeeze().detach().cpu()  # Cx(H*W)
                    dim = f_last.shape[0]
                    f_last = f_last.view(dim, -1).permute(1, 0)   # (H*W)xC
                    xs.append(f_last)

                    image_index.append(i * torch.ones(ys[-1].shape))

        # 4) 텐서 결합 + 명확한 양끝(0/1)만 사용
        xs = torch.cat(xs)
        ys = torch.cat(ys)
        image_index = torch.cat(image_index)

        keep = (ys < 0.01) | (ys > 0.99)
        xs, ys, image_index = xs[keep], ys[keep], image_index[keep]

        print(f"[Feat] X shape: {tuple(xs.shape)}   y shape: {tuple(ys.shape)}")
        return xs, ys, image_index

    # ---------- LOO 검증 ----------
    def _leave_one_out_eval(self, xs: torch.Tensor, ys: torch.Tensor, image_index: torch.Tensor):
        print("[Eval] Leave-One-Out per-image PR + mean AP vs C")
        xs_np = xs.numpy()
        ys_np = (ys > 0).long().numpy()
        scores = np.zeros((self.n_images, len(self.cfg.c_list)), dtype=np.float64)

        for i in range(self.n_images):
            print(f"[Eval] validation using image_{i+1:02d}.jpg")
            train_sel = image_index.numpy() != float(i)

            fold_x = xs_np[train_sel]
            fold_y = ys_np[train_sel]
            val_x = xs_np[~train_sel]
            val_y = ys_np[~train_sel]

            if self.cfg.show_per_image_pr:
                plt.figure(dpi=self.cfg.dpi_plot)

            for j, c in enumerate(self.cfg.c_list):
                clf = LogisticRegression(random_state=0, C=c, max_iter=10000).fit(fold_x, fold_y)
                prob = clf.predict_proba(val_x)[:, 1]
                precision, recall, _ = precision_recall_curve(val_y, prob)
                ap = average_precision_score(val_y, prob)
                scores[i, j] = ap

                if self.cfg.show_per_image_pr:
                    plt.plot(recall, precision, label=f"C={c:.1e} AP={ap*100:.1f}")

            if self.cfg.show_per_image_pr:
                plt.grid()
                plt.xlabel('recall')
                plt.ylabel('precision')
                plt.title(f'image_{i+1:02d}.jpg')
                plt.axis([0, 1, 0, 1])
                plt.legend(fontsize=8)
                plt.show()

        # 평균 AP vs C
        plt.figure(figsize=(3, 2), dpi=self.cfg.dpi_plot)
        plt.rcParams.update({
            "xtick.labelsize": 5, "ytick.labelsize": 5, "axes.labelsize": 5,
        })
        plt.plot(scores.mean(axis=0))
        plt.xticks(np.arange(len(self.cfg.c_list)), [f"{c:.0e}" for c in self.cfg.c_list])
        plt.xlabel('data fit C')
        plt.ylabel('average AP')
        plt.grid()
        plt.show()

    # ---------- 최종 학습 ----------
    def _train_final(self, xs: torch.Tensor, ys: torch.Tensor):
        print("[Train] Training final LogisticRegression on all patches...")
        clf = LogisticRegression(
            random_state=0, C=self.cfg.final_clf_C, max_iter=self.cfg.max_iter_lr, verbose=2
        ).fit(xs.numpy(), (ys > 0).long().numpy())
        return clf

    # ---------- 테스트/시각화 ----------
    def _test_and_plot(self):
        print("[Test] Running inference on test image URL...")
        test_img = self._load_image_from_url(self.cfg.test_image_url).convert("RGB")
        test_resized = resize_to_patch_grid(test_img, self.cfg.image_size, self.cfg.patch_size)
        test_norm = TF.normalize(test_resized, mean=self.cfg.imagenet_mean, std=self.cfg.imagenet_std)

        h_patches, w_patches = [int(d / self.cfg.patch_size) for d in test_resized.shape[1:]]

        with torch.inference_mode():
            with autocast_ctx(self.device):
                feats = self.model.get_intermediate_layers(
                    test_norm.unsqueeze(0), n=range(MODEL_TO_NUM_LAYERS[self.cfg.model_name]),
                    reshape=True, norm=True
                )
                x = feats[-1].squeeze().detach().cpu()  # Cx(H*W)
                dim = x.shape[0]
                x = x.view(dim, -1).permute(1, 0).numpy()  # (H*W)xC

        fg_score = self.clf.predict_proba(x)[:, 1].reshape(h_patches, w_patches)
        fg_score_mf = signal.medfilt2d(fg_score, kernel_size=3)

        plt.figure(figsize=(9, 3), dpi=self.cfg.dpi_plot)
        plt.subplot(1, 3, 1); plt.axis('off'); plt.imshow(test_resized.permute(1, 2, 0)); plt.title('input image')
        plt.subplot(1, 3, 2); plt.axis('off'); plt.imshow(fg_score);                plt.title('foreground score')
        plt.subplot(1, 3, 3); plt.axis('off'); plt.imshow(fg_score_mf);             plt.title('+ median filter')
        plt.show()

    @staticmethod
    def _load_image_from_url(url: str) -> Image.Image:
        with urllib.request.urlopen(url) as f:
            return Image.open(f).convert("RGB")

    # ---------- 저장 ----------
    def _save_classifier(self):
        os.makedirs(self.cfg.save_dir, exist_ok=True)
        fpath = os.path.join(self.cfg.save_dir, "fg_classifier.pkl")
        with open(fpath, "wb") as f:
            pickle.dump(self.clf, f)
        print(f"[Save] Saved classifier to: {fpath}")


# =========================
# 4) 실행
# =========================
if __name__ == "__main__":
    # 인스턴스 생성만 하면 __init__에서 전체 파이프라인이 자동 실행됨
    _ = DinoV3ForegroundSeg(
        cfg=Config(
            dinov3_repo_or_dir=r"E:/dinov3",                     # 필요 시 경로 수정
            model_name="dinov3_vits16",
            weights_path=r"E:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth",
            test_image_url="https://image.news1.kr/system/photos/2025/7/19/7402358/high.jpg/dims/optimize",
            show_per_image_pr=True,                               # 이미지별 PR 커브 표시
        )
    )

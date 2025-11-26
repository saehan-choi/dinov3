import os
import pickle
import torch
import torchvision.transforms.functional as TF
import numpy as np
import cv2
import time
from PIL import Image
from scipy import signal

# ==== 기본 설정 ====
# PATCH_SIZE = 16
# IMAGENET_MEAN = (0.485, 0.456, 0.406)
# IMAGENET_STD = (0.229, 0.224, 0.225)

# WEIGHTS_PATH = "D:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
# MODEL_TO_NUM_LAYERS = {"dinov3_vits16": 12, "dinov3_vits16plus": 12, "dinov3_vitb16": 12, "dinov3_vitl16": 24, "dinov3_vith16plus": 32, "dinov3_vit7b16": 40,}
# MODEL_NAME = "dinov3_vits16"
# n_layers = MODEL_TO_NUM_LAYERS[MODEL_NAME]


class CFG:
    model_path = "D:/dinov3/fg_classifier.pkl"
    folder_path = 'D:/dinov3'

    PATCH_SIZE = 16
    IMAGENET_MEAN = (0.485, 0.456, 0.406)
    IMAGENET_STD = (0.229, 0.224, 0.225)
    WEIGHTS_PATH = "D:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
    MODEL_TO_NUM_LAYERS = {"dinov3_vits16": 12, "dinov3_vits16plus": 12, "dinov3_vitb16": 12, "dinov3_vitl16": 24, "dinov3_vith16plus": 32, "dinov3_vit7b16": 40,}
    MODEL_NAME = "dinov3_vits16"
    n_layers = MODEL_TO_NUM_LAYERS[MODEL_NAME]


# ==== 유틸 함수 ====
def load_image(image_path: str) -> Image.Image:
    if not os.path.exists(image_path):
        raise FileNotFoundError(f"❌ 파일을 찾을 수 없습니다: {image_path}")
    try:
        img = Image.open(image_path).convert("RGB")
        return img
    except Exception as e:
        raise RuntimeError(f"⚠️ 이미지 로드 중 오류 발생: {e}")

def resize_transform(img: Image, image_size: int = 768, patch_size: int = CFG.PATCH_SIZE) -> torch.Tensor:
    w, h = img.size
    h_patches = int(image_size / patch_size)
    w_patches = int((w * image_size) / (h * patch_size))
    return TF.to_tensor(TF.resize(img, (h_patches * patch_size, w_patches * patch_size)))

def overlay_foreground(frame_bgr, fg_score_mf, alpha=0.4):
    # 1. fg_score_mf → 원본 프레임 크기로 업샘플
    H, W = frame_bgr.shape[:2]
    fg_score_up = cv2.resize(fg_score_mf.astype(np.float32), (W, H), interpolation=cv2.INTER_CUBIC)

    # 2. 0~1 범위를 0~255로 변환 후 컬러맵 적용
    heatmap = (np.clip(fg_score_up, 0, 1) * 255).astype(np.uint8)
    heatmap_color = cv2.applyColorMap(heatmap, cv2.COLORMAP_TURBO)

    # 3. 원본과 히트맵을 블렌딩
    overlay = cv2.addWeighted(frame_bgr, 1.0, heatmap_color, alpha, 0)

    return overlay


def model_load():
    # ==== 1) 저장된 classifier 불러오기 ====
    with open(CFG.model_path, "rb") as f:
        clf = pickle.load(f)

    model = torch.hub.load(repo_or_dir=CFG.folder_path, model=CFG.MODEL_NAME, source="local", weights=CFG.WEIGHTS_PATH)

    # 🟢 [변경 ①] GPU/CPU 자동 감지 + FP16 사용 설정
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    use_fp16 = torch.cuda.is_available()  # GPU 있을 때만 fp16
    model = model.eval().to(device)
    if use_fp16:
        model = model.half()
        print("🚀 GPU + FP16 모드로 실행 중")
    else:
        print("💻 CPU 모드로 실행 중 (FP32)")

    return model, clf

model, clf = model_load()
cap = cv2.VideoCapture(1, cv2.CAP_DSHOW)  # 윈도우면 DSHOW가 더 안정적

if not cap.isOpened():
    raise RuntimeError("웹캠을 열 수 없습니다. cam 인덱스를 확인하세요.")

try:
    while True:
        start_time = time.time()

        ret, frame = cap.read()
        if not ret:
            break

        # BGR → RGB 변환
        frame_rgb = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)

        # NumPy → PIL.Image 변환
        test_image = Image.fromarray(frame_rgb)

        test_image_resized = resize_transform(test_image)
        test_image_normalized = TF.normalize(test_image_resized, mean=CFG.IMAGENET_MEAN, std=CFG.IMAGENET_STD)
        test_image_normalized = test_image_normalized.half().cuda()

        # ==== 3) DINOv3 특징 추출 ====
        with torch.inference_mode():
            feats = model.get_intermediate_layers(test_image_normalized.unsqueeze(0), n=range(CFG.n_layers), reshape=True, norm=True)
            x = feats[-1].squeeze().detach().cpu()
            dim = x.shape[0]
            x = x.view(dim, -1).permute(1, 0)  # [num_patches, feature_dim]

        # ==== 4) classifier로 추론 ====
        fg_score = clf.predict_proba(x)[:, 1]

        # ==== 5) 시각화 ====
        h_patches, w_patches = [int(d / CFG.PATCH_SIZE) for d in test_image_resized.shape[1:]]
        fg_score = fg_score.reshape(h_patches, w_patches)
        fg_score_mf = signal.medfilt2d(fg_score, kernel_size=3)

        overlay = overlay_foreground(frame, fg_score_mf, alpha=0.4)
        cv2.imshow("Foreground Overlay", overlay)

        # q 누르면 종료
        if cv2.waitKey(1) & 0xFF == ord('q'):
            break

        end_time = time.time()
        print(f'time : {end_time-start_time}')

finally:
    cap.release()
    cv2.destroyAllWindows()

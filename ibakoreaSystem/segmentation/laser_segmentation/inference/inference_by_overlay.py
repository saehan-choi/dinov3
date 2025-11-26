import os
import pickle
import urllib
import time
import torch
import torchvision.transforms.functional as TF
import matplotlib.pyplot as plt
import numpy as np
import cv2
from PIL import Image
from scipy import signal

# ==== 기본 설정 ====
PATCH_SIZE = 16
IMAGENET_MEAN = (0.485, 0.456, 0.406)
IMAGENET_STD = (0.229, 0.224, 0.225)
WEIGHTS_PATH = rf"E:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
IMAGE_SIZE = 1280

folder_path = rf"E:/dinov3"
model_path = rf"E:\dinov3\ibakoreaSystem\segmentation\beam_segmentation\weights\polygon_classifier.pkl"
test_dir = rf"E:\dinov3\ibakoreaSystem\segmentation\beam_segmentation\dataset\validation_dataset"

# ==== 유틸 함수 ====
def load_image(image_path: str) -> Image.Image:
    if not os.path.exists(image_path):
        raise FileNotFoundError(f"❌ 파일을 찾을 수 없습니다: {image_path}")
    try:
        img = Image.open(image_path).convert("RGB")
        return img
    except Exception as e:
        raise RuntimeError(f"⚠️ 이미지 로드 중 오류 발생: {e}")

def resize_transform(img: Image, image_size: int = IMAGE_SIZE, patch_size: int = PATCH_SIZE) -> torch.Tensor:
    w, h = img.size
    h_patches = int(image_size / patch_size)
    w_patches = int((w * image_size) / (h * patch_size))
    return TF.to_tensor(TF.resize(img, (h_patches * patch_size, w_patches * patch_size)))

def overlay_foreground(frame_bgr, fg_score_mf, alpha=0.4):
    """예측 결과를 원본 프레임 위에 컬러맵 오버레이"""
    H, W = frame_bgr.shape[:2]
    fg_score_up = cv2.resize(fg_score_mf.astype(np.float32), (W, H), interpolation=cv2.INTER_CUBIC)
    heatmap = (np.clip(fg_score_up, 0, 1) * 255).astype(np.uint8)
    heatmap_color = cv2.applyColorMap(heatmap, cv2.COLORMAP_TURBO)
    overlay = cv2.addWeighted(frame_bgr, 1.0, heatmap_color, alpha, 0)
    return overlay


# ==== 모델 로드 ====
MODEL_TO_NUM_LAYERS = {
    "dinov3_vits16": 12,
    "dinov3_vits16plus": 12,
    "dinov3_vitb16": 12,
    "dinov3_vitl16": 24,
    "dinov3_vith16plus": 32,
    "dinov3_vit7b16": 40,
}
MODEL_NAME = "dinov3_vits16"
n_layers = MODEL_TO_NUM_LAYERS[MODEL_NAME]

with open(model_path, "rb") as f:
    clf = pickle.load(f)

model = torch.hub.load(repo_or_dir=folder_path, model=MODEL_NAME, source="local", weights=WEIGHTS_PATH)

# ==== 이미지 추론 루프 ====
test_image_files = sorted([f for f in os.listdir(test_dir) if f.lower().endswith(".jpg")])

for file_name in test_image_files:
    start_time = time.time()
    image_path = os.path.join(test_dir, file_name)
    test_image = load_image(image_path)

    test_image_resized = resize_transform(test_image)
    test_image_normalized = TF.normalize(test_image_resized, mean=IMAGENET_MEAN, std=IMAGENET_STD)

    # ==== 3) DINOv3 특징 추출 ====
    with torch.inference_mode():
        feats = model.get_intermediate_layers(
            test_image_normalized.unsqueeze(0),
            n=range(n_layers),
            reshape=True,
            norm=True
        )
        x = feats[-1].squeeze().detach().cpu()
        dim = x.shape[0]
        x = x.view(dim, -1).permute(1, 0)  # [num_patches, feature_dim]

    # ==== 4) classifier로 추론 ====
    fg_score = clf.predict_proba(x)[:, 1]

    # ==== 5) 시각화용 reshape ====
    h_patches, w_patches = [int(d / PATCH_SIZE) for d in test_image_resized.shape[1:]]
    fg_score = fg_score.reshape(h_patches, w_patches)
    fg_score_mf = signal.medfilt2d(fg_score, kernel_size=3)

    # ==== 6) 원본 이미지에 오버레이 ====
    frame_bgr = cv2.cvtColor(np.array(test_image), cv2.COLOR_RGB2BGR)
    overlay = overlay_foreground(frame_bgr, fg_score_mf, alpha=0.45)

    end_time = time.time()
    print(f"{file_name}: {end_time - start_time:.2f}s")

    # ==== 7) 결과 표시 ====
    plt.figure(figsize=(12, 4), dpi=200)
    plt.subplot(1, 3, 1)
    plt.imshow(test_image)
    plt.axis("off")
    plt.title("Original")

    plt.subplot(1, 3, 2)
    plt.imshow(fg_score, cmap="turbo")
    plt.axis("off")
    plt.title("Patch-level Score")

    plt.subplot(1, 3, 3)
    plt.imshow(cv2.cvtColor(overlay, cv2.COLOR_BGR2RGB))
    plt.axis("off")
    plt.title("Overlay (Original Size)")
    plt.tight_layout()
    plt.show()

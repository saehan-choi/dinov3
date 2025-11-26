import os
import pickle
import time
import torch
import torchvision.transforms.functional as TF
import numpy as np
from PIL import Image
from scipy import signal
import matplotlib.pyplot as plt
import cv2


# ✅ 한글 폰트 설정 (Windows 기준)
plt.rcParams['font.family'] = 'Malgun Gothic'
# ✅ 마이너스 기호 깨짐 방지
plt.rcParams['axes.unicode_minus'] = False


# ==========================
# 🔧 설정
# ==========================
class CFG:
    folder_path = "E:/dinov3"
    model_path = "E:/dinov3/ibakoreaSystem/segmentation/laser_segmentation/weights/polygon_classifier.pkl"
    test_dir = rf"C:\Users\레노버\Downloads\Backup_현장\Backup_20250716\TOP_20250716141120"

    PATCH_SIZE = 8
    IMAGENET_MEAN = (0.485, 0.456, 0.406)
    IMAGENET_STD = (0.229, 0.224, 0.225)
    WEIGHTS_PATH = "E:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
 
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


# ==========================
# 🔹 유틸 함수
# ==========================
def load_image(image_path: str) -> Image.Image:
    if not os.path.exists(image_path):
        raise FileNotFoundError(f"❌ 파일을 찾을 수 없습니다: {image_path}")
    return Image.open(image_path).convert("RGB")


def resize_transform(img: Image, image_size: int = 768, patch_size: int = CFG.PATCH_SIZE) -> torch.Tensor:
    w, h = img.size
    h_patches = int(image_size / patch_size)
    w_patches = int((w * image_size) / (h * patch_size))
    return TF.to_tensor(TF.resize(img, (h_patches * patch_size, w_patches * patch_size)))


def model_load():
    with open(CFG.model_path, "rb") as f:
        clf = pickle.load(f)

    model = torch.hub.load(
        repo_or_dir=CFG.folder_path,
        model=CFG.MODEL_NAME,
        source="local",
        weights=CFG.WEIGHTS_PATH,
    )

    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    use_fp16 = torch.cuda.is_available()
    model = model.eval().to(device)
    if use_fp16:
        model = model.half()
        print("🚀 GPU + FP16 모드로 실행 중")
    else:
        print("💻 CPU 모드로 실행 중 (FP32)")

    return model, clf, device, use_fp16


# ==========================
# 🔹 직선 검출 함수
# ==========================
def detect_laser_line(
    fg_score_mf: np.ndarray,
    original_image: np.ndarray,
    threshold=0.6,
    alpha=0.9,
    min_area=500
):
    """
    fg_score_mf: median filter 이후 foreground heatmap (원본 크기로 업샘플 된 것)
    original_image: RGB numpy array (H, W, 3)
    alpha: 직선/박스 투명도
    min_area: 너무 작은 노이즈 컴포넌트 제거용 최소 면적
    """
    # 1) thresholding으로 빔 영역만 추출
    mask = (fg_score_mf > threshold).astype(np.uint8) * 255

    # 2) morphology로 노이즈 제거 및 선 강조
    kernel = cv2.getStructuringElement(cv2.MORPH_RECT, (3, 9))
    mask_clean = cv2.morphologyEx(mask, cv2.MORPH_CLOSE, kernel, iterations=2)

    # 3) connected components로 빔 덩어리 분리
    num_labels, labels, stats, _ = cv2.connectedComponentsWithStats(mask_clean, connectivity=8)

    overlay = original_image.copy()
    line_layer = np.zeros_like(overlay)

    centers = []  # (cx, cy) 리스트

    for label in range(1, num_labels):  # 0은 배경
        area = stats[label, cv2.CC_STAT_AREA]
        if area < min_area:
            continue

        component_mask = (labels == label)

        # 가중 중심 계산 (fg_score_mf 를 weight 로 사용)
        ys, xs = np.where(component_mask)
        weights = fg_score_mf[component_mask].astype(np.float64)

        if weights.sum() == 0:
            continue

        cx = (xs * weights).sum() / weights.sum()
        cy = (ys * weights).sum() / weights.sum()
        centers.append((cx, cy))

        # 바운딩 박스 (시각화용)
        x, y, w, h = stats[label, cv2.CC_STAT_LEFT], stats[label, cv2.CC_STAT_TOP], \
                     stats[label, cv2.CC_STAT_WIDTH], stats[label, cv2.CC_STAT_HEIGHT]
        cv2.rectangle(line_layer, (x, y), (x + w, y + h), (0, 255, 255), 2)

        # 세로 중심선 시각화 (cx 기준)
        x_int = int(round(cx))
        cv2.line(line_layer, (x_int, y), (x_int, y + h), (255, 0, 0), 2)

    # 투명도 적용
    blended = cv2.addWeighted(overlay, 1.0, line_layer, alpha, 0)

    # x 좌표 기준으로 정렬
    centers.sort(key=lambda c: c[0])

    return blended, mask_clean, centers



# ==========================
# 🔹 이미지 폴더 추론 (직선 검출 포함)
# ==========================
def infer_image_folder(rotate_angle: float = 1.3):
    model, clf, device, use_fp16 = model_load()
    difference_pixels = [] # 단차 차이 구하기 윗 선을 기준으로


    test_image_files = sorted([
        f for f in os.listdir(CFG.test_dir)
        if f.lower().endswith(".bmp") and "laser" in f.lower()
    ])
    print(f"📁 총 {len(test_image_files)}개 laser 이미지 추론 시작")

    for file_name in test_image_files:
        start_time = time.time()
        image_path = os.path.join(CFG.test_dir, file_name)
        test_image = load_image(image_path)

        # --- 회전 ---
        img_np = np.array(test_image)
        h, w = img_np.shape[:2]
        center = (w // 2, h // 2)
        M = cv2.getRotationMatrix2D(center, rotate_angle, 1.0)
        rotated = cv2.warpAffine(
            img_np, M, (w, h),
            flags=cv2.INTER_CUBIC,
            borderMode=cv2.BORDER_REPLICATE
        )
        test_image = Image.fromarray(rotated)

        # --- 전처리 ---
        test_image_resized = resize_transform(test_image)
        test_image_normalized = TF.normalize(
            test_image_resized,
            mean=CFG.IMAGENET_MEAN,
            std=CFG.IMAGENET_STD,
        ).unsqueeze(0).to(device)
        if use_fp16:
            test_image_normalized = test_image_normalized.half()

        # --- DINO 특징 ---
        with torch.inference_mode():
            feats = model.get_intermediate_layers(
                test_image_normalized, n=range(CFG.n_layers), reshape=True, norm=True
            )
            x = feats[-1].squeeze().detach().cpu()
            dim, H_feat, W_feat = x.shape
            x = x.view(dim, -1).permute(1, 0)

        # --- classifier ---
        fg_score = clf.predict_proba(x)[:, 1]
        fg_score = fg_score.reshape(H_feat, W_feat)
        fg_score_mf = signal.medfilt2d(fg_score, kernel_size=3)

        # --- 원본 크기로 업샘플 ---
        fg_score_up = cv2.resize(fg_score_mf, test_image.size, interpolation=cv2.INTER_CUBIC)

        # --- 직선 + 중심 계산 ---
        overlay_image, mask_bin, centers = detect_laser_line(fg_score_up, np.array(test_image))

        # 중심 x 간 거리 계산
        dx_text = "N/A"


        # if len(centers) >= 2:
        #     cx1, cy1 = centers[0]
        #     cx2, cy2 = centers[1]
        #     dx = abs(cx2 - cx1)  # 픽셀 단위
        #     dx_text = f"{int(round(dx))} px"  # 정수 픽셀 단위 -> 가중평균이기 때문에, 실수 픽셀 단위도 존재하나, 헷갈릴까봐 반올림함
        #     print(f"👉 {file_name}: x distance = {dx:.2f} pixels")

        #     difference_pixels.append(int(round(cx1-cx2)))

        #     print(difference_pixels)

        if len(centers) >= 2:
            cx1, cy1 = centers[0]
            cx2, cy2 = centers[1]

            # y가 더 큰 점(아래쪽 점)과 작은 점(위쪽 점) 찾기
            if cy1 > cy2:
                lower_x, lower_y = cx1, cy1
                upper_x, upper_y = cx2, cy2
            else:
                lower_x, lower_y = cx2, cy2
                upper_x, upper_y = cx1, cy1

            dx = lower_x - upper_x  # y가 큰 점의 x - y가 작은 점의 x
            dx_text = f"{int(round(dx))} px"

            # 콘솔 출력
            print(f"👉 {file_name}: x distance = {dx:.2f} pixels")

            # 리스트에 추가
            difference_pixels.append(int(round(dx)))

            # 이미지에도 표시
            cv2.putText(
                overlay_image,
                dx_text,
                (int((lower_x + upper_x) / 2), int((lower_y + upper_y) / 2)),  # 두 점 사이 중앙에 텍스트
                cv2.FONT_HERSHEY_SIMPLEX,
                0.8,
                (0, 255, 0),
                2,
                cv2.LINE_AA
            )

            # 두 점 시각화 (선 + 점)
            cv2.circle(overlay_image, (int(cx1), int(cy1)), 5, (255, 0, 0), -1)  # 첫 번째 점
            cv2.circle(overlay_image, (int(cx2), int(cy2)), 5, (0, 0, 255), -1)  # 두 번째 점
            cv2.line(overlay_image, (int(cx1), int(cy1)), (int(cx2), int(cy2)), (0, 255, 0), 2)

        # --- 시각화 ---
        plt.figure(figsize=(12, 4), dpi=300)
        plt.suptitle(f"{file_name} (rotate {rotate_angle}°)  |  Δx={dx_text}")

        plt.subplot(1, 4, 1)
        plt.imshow(test_image)
        plt.axis("off")
        plt.title("Rotated Input")

        plt.subplot(1, 4, 2)
        plt.imshow(fg_score, cmap="inferno")
        plt.axis("off")
        plt.title("Foreground Score")

        plt.subplot(1, 4, 3)
        plt.imshow(fg_score_mf, cmap="inferno")
        plt.axis("off")
        plt.title("After Median Filter")

        plt.subplot(1, 4, 4)
        plt.imshow(overlay_image)
        plt.axis("off")
        plt.title("Detected Line + Δx")

        plt.tight_layout()
        plt.show()

        print(f"✅ {file_name} | time: {time.time() - start_time:.3f}s")
        
        

        if difference_pixels:
            plt.figure(figsize=(10, 5))
            plt.plot(difference_pixels, marker='o', linestyle='-', color='b')
            plt.title("이미지 간 단차(X 차이) 변화 그래프", fontsize=14)
            plt.xlabel("이미지 순서 (index)", fontsize=12)
            plt.ylabel("단차 (pixels)", fontsize=12)
            plt.grid(True, linestyle="--", alpha=0.6)
            plt.tight_layout()

            # 그래프를 이미지로 저장하고 싶으면 아래 주석 해제
            # plt.savefig("x_distance_trend.png", dpi=150)

            plt.show()
        else:
            print("📉 difference_pixels 리스트가 비어 있습니다.")


# ==========================
# 🔹 실행 구문
# ==========================
if __name__ == "__main__":
    infer_image_folder()
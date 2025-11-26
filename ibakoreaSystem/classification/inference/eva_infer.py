import torch
import torch.nn as nn
import timm
import cv2
import os
import albumentations as A
from albumentations.pytorch import ToTensorV2


# =========================
# ⚙️ Config
# =========================
class CFG:
    device = 'cuda' if torch.cuda.is_available() else 'cpu'
    model_name = 'vit_small_patch16_224.dino'
    num_classes = 2
    weight_path = 'D:/dinov3/ibakoreaSystem/classification/weights/DINOv3_linear_best_epoch33.pth'
    image_test_path = "D:/dinov3/ibakoreaSystem/classification/datasets/val/NG/BOTTOM_20250723111707-022.bmp"
    img_resize = (224, 224)
    class_names = ['OK', 'NG']  # 0=OK, 1=NG
    show_result = True  # 👈 시각화 on/off (True면 이미지 표시)

    transform = A.Compose([
        A.Resize(img_resize[0], img_resize[1]),
        A.Normalize(),
        ToTensorV2()
    ])

# =========================
# 🧠 Model 정의 (train 때와 동일)
# =========================
class DinoLinearClassifier(nn.Module):
    def __init__(self, backbone_name='vit_small_patch16_224.dino', num_classes=2, pretrained=False):
        super().__init__()
        self.backbone = timm.create_model(backbone_name, pretrained=pretrained, num_classes=0)
        in_features = self.backbone.num_features

        # 백본은 freeze (inference에서는 필요 없음)
        for param in self.backbone.parameters():
            param.requires_grad = False

        self.fc = nn.Linear(in_features, num_classes)

    def forward(self, x):
        x = self.backbone(x)
        x = self.fc(x)
        return x

# =========================
# 🔍 단일 이미지 추론 함수 (시각화 포함)
# =========================
def predict_image(model, image_path):
    img = cv2.imread(image_path)
    img_rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
    img_tensor = CFG.transform(image=img_rgb)['image'].unsqueeze(0).to(CFG.device)

    model.eval()
    with torch.no_grad():
        output = model(img_tensor)
        probs = torch.softmax(output, dim=1)
        pred = torch.argmax(probs, dim=1).item()

    class_name = CFG.class_names[pred]
    confidence = probs[0][pred].item()

    print(f"📸 {os.path.basename(image_path)} → {class_name} ({confidence:.3f})")

    # =========================
    # 🖼️ 시각화 (옵션)
    # =========================
    if CFG.show_result:
        # 원본 크기 유지해서 표시
        display_img = img.copy()

        # 글자 색상 (OK=초록, NG=빨강)
        color = (0, 255, 0) if class_name == "OK" else (0, 0, 255)

        # 표시할 텍스트
        text = f"{class_name} ({confidence:.2f})"

        # 텍스트 위치 (우측 상단)
        (text_w, text_h), _ = cv2.getTextSize(text, cv2.FONT_HERSHEY_SIMPLEX, 0.8, 2)
        pos = (display_img.shape[1] - text_w - 10, 40)

        # 텍스트 테두리 (가독성)
        cv2.putText(display_img, text, pos, cv2.FONT_HERSHEY_SIMPLEX, 0.8, (255, 255, 255), 5)
        cv2.putText(display_img, text, pos, cv2.FONT_HERSHEY_SIMPLEX, 0.8, color, 2)

        cv2.imshow("Prediction", display_img)
        key = cv2.waitKey(0)
        if key == 27:  # ESC
            cv2.destroyAllWindows()
            exit()

    return pred, confidence

# =========================
# 📂 폴더 내 모든 이미지 추론
# =========================
def predict_folder(model, folder_path):
    results = []
    for img_name in os.listdir(folder_path):
        if not img_name.lower().endswith(('.jpg', '.png', '.jpeg', '.bmp')):
            continue
        img_path = os.path.join(folder_path, img_name)
        pred, prob = predict_image(model, img_path)
        results.append((img_name, CFG.class_names[pred], prob))
    return results

# =========================
# 🚀 Main
# =========================
if __name__ == "__main__":
    # 모델 로드
    model = DinoLinearClassifier(
        backbone_name=CFG.model_name,
        num_classes=CFG.num_classes
    ).to(CFG.device)

    model.load_state_dict(torch.load(CFG.weight_path, map_location=CFG.device))
    print("✅ 모델 로드 완료:", CFG.weight_path)

    # 단일 이미지 테스트
    predict_image(model, CFG.image_test_path)

    # # 폴더 전체 테스트 (선택)
    # test_folder = "D:/dinov3/ibakoreaSystem/classification/test_images/"
    # results = predict_folder(model, test_folder)
    # print("\n📊 전체 결과 요약:")
    # for name, cls, prob in results:
    #     print(f"{name:30s} → {cls:2s} ({prob:.3f})")

    cv2.destroyAllWindows()

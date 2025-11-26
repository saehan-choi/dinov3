import glob
import os

import torch
import torch.nn as nn

import cv2
import albumentations as A
from albumentations.pytorch import ToTensorV2


# =========================
# ⚙️ 설정
# =========================
class CFG:
    device = 'cuda' if torch.cuda.is_available() else 'cpu'
    dinov3_location = "D:/dinov3/"
    model_name = "dinov3_vits16"
    dinov3_weights_path = "D:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
    weights_path = "D:/dinov3/ibakoreaSystem/classification/weights/DINOv3_linear_best_epoch355.pth"
    image_path = "D:/dinov3/ibakoreaSystem/classification/datasets/val/OK/BOTTOM_20250723111707-014.bmp"  # 테스트할 이미지 경로
    in_features = 384
    model_num_class = 2 # OK / NG
    img_resize = (768, 768)


# =========================
# 🧠 Model — DINOv3 Backbone + Linear Classifier
# =========================
class DinoLinearClassifier(nn.Module):
    def __init__(self, num_classes=2):
        super().__init__()
        self.model = torch.hub.load(repo_or_dir=CFG.dinov3_location, model=CFG.model_name, source="local", weights=CFG.dinov3_weights_path)
        self.fc = nn.Linear(CFG.in_features, num_classes)

    def forward(self, x):
        with torch.no_grad():
            outputs = self.model.forward_features(x)
            if isinstance(outputs, dict):
                x = outputs.get("x_norm_clstoken", list(outputs.values())[0])
            else:
                x = outputs

        x = self.fc(x)
        return x


# =========================
# 🧩 전처리 정의
# =========================
transform = A.Compose([
    A.Resize(CFG.img_resize[0], CFG.img_resize[1]),
    A.Normalize(),
    ToTensorV2()
])


# =========================
# 🔮 Inference 함수
# =========================
def predict_image(img_path):
    img = cv2.imread(img_path)
    img = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
    img = transform(image=img)["image"].unsqueeze(0).to(CFG.device)

    with torch.no_grad():
        output = model(img)
        prob = torch.softmax(output, dim=1)
        pred_class = torch.argmax(prob, dim=1).item()
        confidence = prob[0][pred_class].item()

    label = "OK" if pred_class == 0 else "NG"
    return label, confidence


# =========================
# 🚀 실행
# =========================
if __name__ == "__main__":

    # =========================
    # 🧠 모델 불러오기
    # =========================
    model = DinoLinearClassifier(num_classes=CFG.model_num_class).to(CFG.device)

    state_dict = torch.load(CFG.weights_path, map_location=CFG.device)
    # key 이름 수정
    fixed_state_dict = {}
    for k, v in state_dict.items():
        new_k = k.replace("backbone.", "model.")
        fixed_state_dict[new_k] = v

    model.load_state_dict(fixed_state_dict, strict=False)
    model.eval()


    pred_folder_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/val/OK'
    # pred_folder_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/val/NG'

    # jpg, png, bmp 등 원하는 확장자 모두 포함
    image_paths = glob.glob(os.path.join(pred_folder_path, '*.*'))
    image_paths = [p for p in image_paths if p.lower().endswith(('.jpg', '.png', '.bmp', '.jpeg'))]

    for image_path in image_paths:

        label, conf = predict_image(image_path)
        print(f"✅ 예측 결과: {label} (confidence: {conf:.4f})")
        print(f"img_path: {image_path}\n")

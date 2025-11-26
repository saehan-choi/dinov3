# import timm

# # 전체 모델 리스트 출력
# print(timm.list_models('*dinov2*'))

import timm

# 전체 모델 리스트 출력
print(timm.list_models('*eva*'))


# # ['vit_7b_patch16_dinov3', 'vit_base_patch14_dinov2', 'vit_base_patch14_reg4_dinov2', 'vit_base_patch16_dinov3', 
# # 'vit_base_patch16_dinov3_qkvb', 'vit_giant_patch14_dinov2', 'vit_giant_patch14_reg4_dinov2', 'vit_huge_plus_patch16_dinov3', 
# # 'vit_huge_plus_patch16_dinov3_qkvb', 'vit_large_patch14_dinov2', 'vit_large_patch14_reg4_dinov2', 'vit_large_patch16_dinov3', 
# # 'vit_large_patch16_dinov3_qkvb', 'vit_small_patch14_dinov2', 'vit_small_patch14_reg4_dinov2', 'vit_small_patch16_dinov3', 
# # 'vit_small_patch16_dinov3_qkvb', 'vit_small_plus_patch16_dinov3', 'vit_small_plus_patch16_dinov3_qkvb']

# import torch
# import torch.nn as nn
# import torch.optim as optim

# import timm
# import albumentations as A
# import cv2
# import os
# import random
# import numpy as np
# import matplotlib.pyplot as plt

# from albumentations.pytorch import ToTensorV2
# from torch.utils.data import DataLoader, Dataset
# from tqdm import tqdm

# # =========================
# # ⚙️ Config
# # =========================
# class CFG:
#     batch_size = 16
#     epochs = 500
#     # lr = 1e-3
#     lr = 3e-4
#     device = 'cuda' if torch.cuda.is_available() else 'cpu'

#     # model_name = 'vit_small_patch16_224.dino'   # ✅ timm에서 DINOv3 backbone
#     model_name = 'vit_large_patch16_dinov3'   # 최신 DINOv3
    
#     model_num_class = 2                         # OK / NG
#     img_resize = (224, 224)
#     # 나중에 시간나면 448 시도해보자

#     train_img_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/train/'
#     val_img_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/val/'
#     weight_save_path = 'D:/dinov3/ibakoreaSystem/classification/weights/'
#     learning_graph_save_path = 'D:/dinov3/ibakoreaSystem/classification/trainning_graph/training_curves_with_augmentation_dinov3_large.png'
#     weight_save = False

#     transform = A.Compose([
#         A.Resize(img_resize[0], img_resize[1]),
#         A.RandomBrightnessContrast(brightness_limit=0.1, contrast_limit=0.1, p=0.5),
#         A.CLAHE(clip_limit=2.0, tile_grid_size=(8, 8), p=0.3),
#         A.RandomGamma(gamma_limit=(80, 120), p=0.3),
#         A.GaussNoise(var_limit=(5, 20), p=0.4),
#         A.MotionBlur(blur_limit=3, p=0.2),
#         A.GaussianBlur(blur_limit=(3, 5), p=0.3),
#         A.Normalize(),
#         ToTensorV2()
#     ])
#     transform_val = A.Compose([
#         A.Resize(img_resize[0], img_resize[1]),
#         A.Normalize(),
#         ToTensorV2()
#     ])

# # =========================
# # 🧩 Seed 고정
# # =========================
# def set_seed(seed=42):
#     torch.manual_seed(seed)
#     torch.cuda.manual_seed(seed)
#     torch.cuda.manual_seed_all(seed)
#     random.seed(seed)
#     np.random.seed(seed)


# def plot_training_curves(train_losses, val_losses, val_accs, save_path=CFG.learning_graph_save_path):
#     """
#     Train / Validation Loss 및 Accuracy를 시각화합니다.
#     Args:
#         train_losses (list): 각 epoch의 train loss
#         val_losses (list): 각 epoch의 validation loss
#         val_accs (list): 각 epoch의 validation accuracy
#         save_path (str): 그래프를 저장할 경로 (선택)
#     """
#     epochs = range(1, len(train_losses) + 1)
#     plt.figure(figsize=(12, 5))

#     # 📉 Loss 그래프
#     plt.subplot(1, 2, 1)
#     plt.plot(epochs, train_losses, label='Train Loss', marker='o')
#     plt.plot(epochs, val_losses, label='Validation Loss', marker='o')
#     plt.xlabel('Epoch')
#     plt.ylabel('Loss')
#     plt.title('Training and Validation Loss')
#     plt.legend()
#     plt.grid(True)

#     # 📈 Accuracy 그래프
#     plt.subplot(1, 2, 2)
#     plt.plot(epochs, val_accs, label='Validation Accuracy', color='green', marker='o')
#     plt.xlabel('Epoch')
#     plt.ylabel('Accuracy')
#     plt.title('Validation Accuracy')
#     plt.legend()
#     plt.grid(True)

#     plt.tight_layout()

#     if save_path:
#         plt.savefig(save_path, dpi=300)
#         print(f"📊 그래프 저장 완료: {save_path}")

#     plt.show()


# # =========================
# # 🧠 Dataset
# # =========================
# class ImageDataset(Dataset):
#     def __init__(self, root_dir, transform):
#         self.transform = transform
#         self.file_list = []
#         self.labels_list = []

#         for class_name in os.listdir(root_dir):
#             class_dir = os.path.join(root_dir, class_name)
#             for img_name in os.listdir(class_dir):
#                 img_path = os.path.join(class_dir, img_name)
#                 self.file_list.append(img_path)
#                 self.labels_list.append(0 if class_name == 'OK' else 1)

#     def __len__(self):
#         return len(self.file_list)

#     def __getitem__(self, idx):
#         img_path = self.file_list[idx]
#         label = self.labels_list[idx]
#         img = cv2.imread(img_path)
#         img = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)

#         if self.transform:
#             img = self.transform(image=img)['image']
#         return img, label

# # =========================
# # 🧠 Model — DINOv3 Backbone + Linear Classifier
# # =========================
# class DinoLinearClassifier(nn.Module):
#     def __init__(self, backbone_name='vit_small_patch16_224.dino', num_classes=2, pretrained=True):
#         super().__init__()
#         # 🔹 timm으로 DINOv3 backbone 불러오기
#         self.backbone = timm.create_model(backbone_name, pretrained=pretrained, num_classes=0)
#         in_features = self.backbone.num_features

#         # 🔹 DINOv3는 feature extractor로 freeze (데이터 적을 때 추천)
#         for param in self.backbone.parameters():
#             param.requires_grad = False

#         # 🔹 Linear classifier (OK / NG)
#         self.fc = nn.Linear(in_features, num_classes)

#     def forward(self, x):
#         x = self.backbone(x)
#         x = self.fc(x)
#         return x

# # =========================
# # 🔁 Train / Validation Loop
# # =========================
# def train_one_epoch(model, dataloader, optimizer, epoch, device):
#     model.train()
#     total_loss = 0
#     criterion = nn.CrossEntropyLoss()
#     for imgs, labels in tqdm(dataloader, desc=f"Epoch {epoch} [Train]"):
#         imgs, labels = imgs.to(device), labels.to(device)
#         optimizer.zero_grad()
#         outputs = model(imgs)
#         loss = criterion(outputs, labels)
#         loss.backward()
#         optimizer.step()
#         total_loss += loss.item()
#     return total_loss / len(dataloader)


# def val_one_epoch(model, dataloader, epoch, device):
#     model.eval()
#     total_loss = 0
#     criterion = nn.CrossEntropyLoss()
#     correct = 0
#     total = 0

#     with torch.no_grad():
#         for imgs, labels in tqdm(dataloader, desc=f"Epoch {epoch} [Val]"):
#             imgs, labels = imgs.to(device), labels.to(device)
#             outputs = model(imgs)
#             loss = criterion(outputs, labels)
#             total_loss += loss.item()

#             preds = torch.argmax(outputs, dim=1)
#             correct += (preds == labels).sum().item()
#             total += labels.size(0)

#     acc = correct / total
#     return total_loss / len(dataloader), acc

# # =========================
# # 🚀 Main
# # =========================
# if __name__ == "__main__":
#     set_seed(42)

#     train_losses = []
#     val_losses = []
#     val_accs = []

#     train_dataset = ImageDataset(CFG.train_img_path, CFG.transform)
#     val_dataset = ImageDataset(CFG.val_img_path, CFG.transform_val)

#     train_loader = DataLoader(train_dataset, batch_size=CFG.batch_size, shuffle=True)
#     val_loader = DataLoader(val_dataset, batch_size=CFG.batch_size, shuffle=False)

#     model = DinoLinearClassifier(
#         backbone_name=CFG.model_name,
#         num_classes=CFG.model_num_class
#     ).to(CFG.device)

#     optimizer = optim.Adam(model.parameters(), lr=CFG.lr)

#     best_acc = 0
#     for epoch in range(1, CFG.epochs + 1):
#         train_loss = train_one_epoch(model, train_loader, optimizer, epoch, CFG.device)
#         val_loss, val_acc = val_one_epoch(model, val_loader, epoch, CFG.device)

#         print(f"✅ Epoch [{epoch}] Train Loss: {train_loss:.4f}, Val Loss: {val_loss:.4f}, Val Acc: {val_acc:.4f}")

#         # loss 저장 for graph
#         train_losses.append(train_loss)
#         val_losses.append(val_loss)
#         val_accs.append(val_acc)

#         if CFG.weight_save and val_acc > best_acc:
#             best_acc = val_acc
#             save_path = os.path.join(CFG.weight_save_path, f"DINOv3_linear_best_epoch{epoch}.pth")
#             torch.save(model.state_dict(), save_path)
#             print(f"💾 Saved best model to {save_path}")

#     plot_training_curves(train_losses, val_losses, val_accs)
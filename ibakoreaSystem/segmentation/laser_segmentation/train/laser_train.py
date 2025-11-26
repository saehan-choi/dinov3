import io
import os
import pickle
import tarfile
import urllib
import datetime
import os


from PIL import Image
import numpy as np
import matplotlib.pyplot as plt
from scipy import signal
from sklearn.metrics import precision_recall_curve
from sklearn.metrics import average_precision_score
from sklearn.linear_model import LogisticRegression
import torch
import torch.nn.functional as F
import torchvision.transforms.functional as TF
from tqdm import tqdm

os.environ["JOBLIB_TEMP_FOLDER"] = "C:/temp_joblib"
os.makedirs("C:/temp_joblib", exist_ok=True)
today = datetime.datetime.now().strftime("%Y%m%d")

# 아래의 모델들은 
MODEL_DINOV3_VITS = "dinov3_vits16"
MODEL_DINOV3_VITSP = "dinov3_vits16plus"
MODEL_DINOV3_VITB = "dinov3_vitb16"
MODEL_DINOV3_VITL = "dinov3_vitl16"
MODEL_DINOV3_VITHP = "dinov3_vith16plus"
MODEL_DINOV3_VIT7B = "dinov3_vit7b16"


DINOV3_LOCATION = "C:/dinov3/"
MODEL_NAME = "dinov3_vits16"
WEIGHTS_PATH = "C:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"


TRAIN_DATA_DIR = rf"C:\dinov3\ibakoreaSystem\segmentation\laser_segmentation\dataset\train_dataset"
LABEL_DATA_DIR = rf"C:\dinov3\ibakoreaSystem\segmentation\laser_segmentation\dataset\label_dataset"
WEIGHTS_SAVE_PATH = rf"C:\dinov3\ibakoreaSystem\segmentation\laser_segmentation\weights\polygon_classifier_{today}.pkl"


model = torch.hub.load(repo_or_dir=DINOV3_LOCATION,
                       model=MODEL_NAME,
                       source="local",
                       weights=WEIGHTS_PATH)


def load_image_label_pairs(image_dir=TRAIN_DATA_DIR, label_dir=LABEL_DATA_DIR):
    images, labels = [], []

    # 🔍 이미지 목록 (확장자 상관없이)
    image_files = [f for f in os.listdir(image_dir)
                   if f.lower().endswith(('.png', '.jpg', '.jpeg', '.bmp'))]

    # 🔍 라벨 파일들을 이름(확장자 제거) 기준으로 매핑
    label_map = {
        os.path.splitext(f)[0]: os.path.join(label_dir, f)
        for f in os.listdir(label_dir)
        if f.lower().endswith(('.png', '.jpg', '.jpeg', '.bmp'))
    }

    for image_file in sorted(image_files):
        image_name = os.path.splitext(image_file)[0]
        image_path = os.path.join(image_dir, image_file)

        if image_name not in label_map:
            print(f"⚠️ 라벨 없음: {image_name}")
            continue

        label_path = label_map[image_name]

        # 이미지 / 라벨 로드
        img = Image.open(image_path).convert("RGB")
        lbl = Image.open(label_path).convert("RGBA")

        images.append(img)
        labels.append(lbl)

    print(f"✅ 로드 완료: {len(images)}개 이미지, {len(labels)}개 라벨")
    return images, labels


images, labels = load_image_label_pairs()
n_images = len(images)

# ======================
# Patch / Resize 설정
# ======================
# PATCH_SIZE = 8      # 라벨 quantization용 패치 크기
# IMAGE_SIZE = 768   # 세로 기준 리사이즈 기준
# PATCH_SIZE = 8      # 라벨 quantization용 패치 크기
PATCH_SIZE = 8      # 라벨 quantization용 패치 크기
# IMAGE_SIZE = 512   # 세로 기준 리사이즈 기준
IMAGE_SIZE = 768   # 세로 기준 리사이즈 기준



# quantization filter for the given patch size (1/8)
patch_quant_filter = torch.nn.Conv2d(1, 1, PATCH_SIZE, stride=PATCH_SIZE, bias=False)
patch_quant_filter.weight.data.fill_(1.0 / (PATCH_SIZE * PATCH_SIZE))


# image resize transform to dimensions divisible by patch size
def resize_transform(mask_image: Image, image_size: int = IMAGE_SIZE, patch_size: int = PATCH_SIZE) -> torch.Tensor:
    w, h = mask_image.size
    h_patches = int(image_size / patch_size)
    w_patches = int((w * image_size) / (h * patch_size))
    return TF.to_tensor(TF.resize(mask_image, (h_patches * patch_size, w_patches * patch_size)))


# ======================
# 마스크 예시 시각화
# ======================
mask_0 = labels[0].split()[-1]               # A 채널
mask_0_resized = resize_transform(mask_0)    # (1, H, W)
with torch.no_grad():
    # 1) 1/8 해상도 평균
    m0_q = patch_quant_filter(mask_0_resized.unsqueeze(0))   # (1,1,H8,W8)
    # 2) 1/16 해상도로 한 번 더 평균풀링해서 DINO feature 크기와 맞춤
    m0_q = F.avg_pool2d(m0_q, kernel_size=2, stride=2)       # (1,1,H16,W16)
    mask_0_quantized = m0_q.squeeze().detach().cpu()         # (H16, W16)

plt.figure(figsize=(4, 2), dpi=300)
plt.subplot(1, 2, 1)
plt.imshow(mask_0)
plt.axis('off')
plt.title(f"Original Mask, Size {mask_0.size}", fontsize=5)
plt.subplot(1, 2, 2)
plt.imshow(mask_0_quantized)
plt.axis('off')
plt.title(f"Quantized Mask, Size {tuple(mask_0_quantized.shape)}", fontsize=5)
plt.show()


# ======================
# Feature / Label 추출
# ======================
xs = []
ys = []
image_index = []

IMAGENET_MEAN = (0.485, 0.456, 0.406)
IMAGENET_STD = (0.229, 0.224, 0.225)

MODEL_TO_NUM_LAYERS = {
    MODEL_DINOV3_VITS: 12,
    MODEL_DINOV3_VITSP: 12,
    MODEL_DINOV3_VITB: 12,
    MODEL_DINOV3_VITL: 24,
    MODEL_DINOV3_VITHP: 32,
    MODEL_DINOV3_VIT7B: 40,
}

n_layers = MODEL_TO_NUM_LAYERS[MODEL_NAME]

with torch.inference_mode():
    with torch.autocast(device_type='cuda', dtype=torch.float32):
        for i in tqdm(range(n_images), desc="Processing images"):
            # ---------- GT mask ----------
            mask_i = labels[i].split()[-1]               # A 채널
            mask_i_resized = resize_transform(mask_i)    # (1,H,W)
            # (batch, channel, H, W) 로 맞춘 후 conv
            mi = mask_i_resized.unsqueeze(0)             # (1,1,H,W)
            mi_q = patch_quant_filter(mi)                # (1,1,H8,W8)
            mi_q = F.avg_pool2d(mi_q, kernel_size=2, stride=2)  # (1,1,H16,W16)
            mi_q = mi_q.squeeze(0)                       # (1,H16,W16)
            mi_q = mi_q.view(-1).detach().cpu()          # (N_patches,)
            ys.append(mi_q)

            # ---------- Image / Feature ----------
            image_i = images[i].convert('RGB')
            image_i_resized = resize_transform(image_i)
            image_i_resized = TF.normalize(image_i_resized,
                                           mean=IMAGENET_MEAN,
                                           std=IMAGENET_STD)
            image_i_resized = image_i_resized.unsqueeze(0)   # (1,3,H,W)

            feats = model.get_intermediate_layers(
                image_i_resized,
                n=range(n_layers),
                reshape=True,
                norm=True
            )

            feat = feats[-1].squeeze().detach().cpu()   # (dim, H16, W16)
            dim, H_p, W_p = feat.shape
            feat_flat = feat.view(dim, -1).permute(1, 0)  # (N_patches, dim)

            # ----------- 길이 mismatch 방지 (혹시 모를 rounding 대비) -----------
            n_feat = feat_flat.shape[0]
            n_mask = mi_q.shape[0]
            n_min = min(n_feat, n_mask)
            feat_flat = feat_flat[:n_min]
            mi_q = mi_q[:n_min]

            xs.append(feat_flat)
            image_index.append(i * torch.ones(mi_q.shape))


# Concatenate all lists into torch tensors 
xs = torch.cat(xs)            # (총패치수, dim)
ys = torch.cat(ys)            # (총패치수,)
image_index = torch.cat(image_index)

# keeping only the patches that have clear positive or negative label
idx = (ys < 0.01) | (ys > 0.99)
xs = xs[idx]
ys = ys[idx]
image_index = image_index[idx]

print("Design matrix of size : ", xs.shape)
print("Label matrix of size : ", ys.shape)


cs = np.logspace(-7, 0, 8)
scores = np.zeros((n_images, len(cs)))

clf = LogisticRegression(
    random_state=0,
    C=0.1,
    max_iter=100000,
    verbose=2,
    n_jobs=-1   # ✅ 모든 CPU 코어 사용
).fit(xs.numpy(), (ys > 0).long().numpy())


# ======================
# 테스트 이미지
# ======================
# 이거 나중에 url말고  파일로 하는걸로해서 바꿀것
test_image_fpath = "https://image.news1.kr/system/photos/2025/7/19/7402358/high.jpg/dims/optimize"

def load_image_from_url(url: str) -> Image:
    with urllib.request.urlopen(url) as f:
        return Image.open(f).convert("RGB")


test_image = load_image_from_url(test_image_fpath)
test_image_resized = resize_transform(test_image)
test_image_normalized = TF.normalize(test_image_resized,
                                     mean=IMAGENET_MEAN,
                                     std=IMAGENET_STD)

with torch.inference_mode():
    with torch.autocast(device_type='cuda', dtype=torch.float32):
        feats = model.get_intermediate_layers(
            test_image_normalized.unsqueeze(0),
            n=range(n_layers),
            reshape=True,
            norm=True
        )
        feat = feats[-1].squeeze().detach().cpu()   # (dim, H16, W16)
        dim, H_p, W_p = feat.shape
        x = feat.view(dim, -1).permute(1, 0)        # (N_patches, dim)

fg_score = clf.predict_proba(x)[:, 1].reshape(H_p, W_p)
fg_score_mf = torch.from_numpy(signal.medfilt2d(fg_score, kernel_size=3))

plt.figure(figsize=(9, 3), dpi=300)
plt.subplot(1, 3, 1)
plt.axis('off')
plt.imshow(test_image_resized.permute(1, 2, 0))
plt.title('input image')

plt.subplot(1, 3, 2)
plt.axis('off')
plt.imshow(fg_score)
plt.title('foreground score')

plt.subplot(1, 3, 3)
plt.axis('off')
plt.imshow(fg_score_mf)
plt.title('+ median filter')
plt.show()


with open(WEIGHTS_SAVE_PATH, "wb") as f:
    pickle.dump(clf, f)

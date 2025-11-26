import torch

# =========================
# ⚙️ Config
# =========================
class CFG:
    device = 'cuda' if torch.cuda.is_available() else 'cpu'
    dinov3_location = "D:/dinov3/"
    dinov3_weights_path = "D:/dinov3/dinov3_vits16_pretrain_lvd1689m-08c60483.pth"
    model_name = "dinov3_vits16"
    img_resize = 518

# =========================
# 🧠 모델 로드
# =========================
model = torch.hub.load(
    repo_or_dir=CFG.dinov3_location,
    model=CFG.model_name,
    source="local",
    weights=CFG.dinov3_weights_path
).to(CFG.device)
model.eval()

# =========================
# 🎲 랜덤 input tensor 생성
# =========================
# [배치크기, 채널, 높이, 너비]
input_tensor = torch.randn(1, 3, CFG.img_resize, CFG.img_resize).to(CFG.device)
print("입력 tensor shape:", input_tensor.shape)

# =========================
# 🔍 모델 통과 (feature 확인)
# =========================
with torch.no_grad():
    out = model.forward_features(input_tensor)

# =========================
# 🔎 출력 내용 확인
# =========================
if isinstance(out, dict):
    print("📦 forward_features() 결과: dict 형태")
    for k, v in out.items():
        print(f" - {k}: {v.shape}")
else:
    print("📦 forward_features() 결과: tensor 형태")
    print("shape:", out.shape)
    print("앞 10개 값:", out.flatten()[:10])


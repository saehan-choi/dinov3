# lstm_autoencoder_train.py
import os
import math
import json
import glob
import random
from typing import List, Tuple, Dict

import numpy as np
import torch
import torch.nn as nn
from torch.utils.data import Dataset, DataLoader
from tqdm import tqdm


# =========================
# ⚙️ Config
# =========================
class CFG:
    seed = 42
    device = "cuda" if torch.cuda.is_available() else "cpu"

    # 데이터 경로 (정상만 사용)
    train_dir = "data/train_normal"
    val_dir   = "data/val_normal"   # 옵션(없으면 train 일부로 나눔)
    test_dir  = "data/test"         # 추론 샘플 폴더(옵션)

    # 시퀀스 & 특성 차원
    # .npy 파일 개별 shape은 (seq_len, feat_dim) 이어야 함
    fixed_seq_len = 64          # 길이를 맞춰서 pad/crop
    feature_dim   = None        # 자동 추정 (첫 샘플에서)

    # DataLoader
    batch_size = 32
    num_workers = 4
    pin_memory = True

    # 모델
    enc_hidden = 256
    dec_hidden = 256
    num_layers = 1
    dropout = 0.1
    bidir_encoder = False       # BiLSTM 인코더 사용 여부

    # 최적화
    lr = 1e-3
    weight_decay = 0.0
    epochs = 50
    grad_clip = 1.0
    early_stop_patience = 7

    # 손실
    loss_type = "mse"           # "mse" | "mae"
    recon_reduction = "mean"    # "mean" | "sum"

    # 임계값 설정
    threshold_percentile = 95.0

    # 저장
    save_dir = "checkpoints_lstm_ae"
    model_name = "lstm_autoencoder.pt"
    stats_name = "train_stats.json"
    thresh_name = "threshold.json"


# =========================
# 🧹 Utils
# =========================
def set_seed(seed: int = 42):
    random.seed(seed)
    np.random.seed(seed)
    torch.manual_seed(seed)
    torch.cuda.manual_seed_all(seed)


def list_npy(folder: str) -> List[str]:
    if not folder or not os.path.isdir(folder):
        return []
    return sorted(glob.glob(os.path.join(folder, "*.npy")))


def pad_or_crop_seq(x: np.ndarray, target_len: int) -> np.ndarray:
    """x: (L, D) -> (target_len, D)로 pad/crop"""
    L, D = x.shape
    if L == target_len:
        return x
    if L > target_len:
        # 중앙 crop (원하면 랜덤 crop로 바꿔도 됨)
        start = (L - target_len) // 2
        return x[start:start+target_len]
    # pad (뒤쪽 zero-pad)
    out = np.zeros((target_len, D), dtype=x.dtype)
    out[:L] = x
    return out


# =========================
# 📦 Dataset
# =========================
class FeatureSequenceDataset(Dataset):
    def __init__(self, files: List[str], fixed_seq_len: int, feature_dim: int | None = None, augment: bool = False):
        self.files = files
        self.fixed_seq_len = fixed_seq_len
        self.feature_dim = feature_dim
        self.augment = augment

        if len(self.files) == 0:
            raise RuntimeError("No .npy files found for dataset.")

        # feature_dim 자동 추정
        if self.feature_dim is None:
            sample = np.load(self.files[0])
            assert sample.ndim == 2, f"Expected 2D array (seq_len, feat_dim), got {sample.shape}"
            self.feature_dim = sample.shape[1]

    def __len__(self):
        return len(self.files)

    def __getitem__(self, idx: int):
        arr = np.load(self.files[idx])  # (L, D)
        # 간단한 시간축 augmentation (정상 only 학습에 과적합 방지)
        if self.augment and arr.shape[0] > self.fixed_seq_len:
            # 랜덤 crop
            max_start = arr.shape[0] - self.fixed_seq_len
            start = random.randint(0, max_start)
            arr = arr[start:start+self.fixed_seq_len]
        else:
            # pad / 중앙 crop
            arr = pad_or_crop_seq(arr, self.fixed_seq_len)

        # (T, D) -> torch (T, D)
        x = torch.from_numpy(arr).float()
        # 정규화(선택): feature scale이 큰 경우 안정화
        # x = (x - x.mean(dim=0, keepdim=True)) / (x.std(dim=0, keepdim=True) + 1e-6)
        return x


def collate_fn(batch: List[torch.Tensor]) -> torch.Tensor:
    # 모두 동일 길이로 맞췄으니 단순 stack
    return torch.stack(batch, dim=0)  # (B, T, D)


# =========================
# 🧠 Model: LSTM Autoencoder
# =========================
class LSTMAutoencoder(nn.Module):
    """
    Encoder:  LSTM -> 마지막 hidden으로 잠재표현 z
    Decoder:  LSTM -> 모든 time-step 재구성 (teacher forcing 없이, 반복적으로)
    입력/출력: (B, T, D)
    """
    def __init__(
        self,
        input_dim: int,
        enc_hidden: int = 256,
        dec_hidden: int = 256,
        num_layers: int = 1,
        dropout: float = 0.0,
        bidir_encoder: bool = False,
    ):
        super().__init__()
        self.input_dim = input_dim
        self.enc_hidden = enc_hidden
        self.dec_hidden = dec_hidden
        self.num_layers = num_layers
        self.bidir = bidir_encoder

        self.encoder = nn.LSTM(
            input_size=input_dim,
            hidden_size=enc_hidden,
            num_layers=num_layers,
            batch_first=True,
            dropout=dropout if num_layers > 1 else 0.0,
            bidirectional=bidir_encoder,
        )

        enc_out_dim = enc_hidden * (2 if bidir_encoder else 1)

        # 잠재표현 z를 decoder 초기 hidden/cell로 매핑
        self.z_to_h = nn.Linear(enc_out_dim, dec_hidden * num_layers)
        self.z_to_c = nn.Linear(enc_out_dim, dec_hidden * num_layers)

        self.decoder = nn.LSTM(
            input_size=input_dim,   # 이전 step의 재구성 x_hat_t-1 을 입력
            hidden_size=dec_hidden,
            num_layers=num_layers,
            batch_first=True,
            dropout=dropout if num_layers > 1 else 0.0,
        )

        self.out_proj = nn.Linear(dec_hidden, input_dim)

    def forward(self, x: torch.Tensor) -> torch.Tensor:
        """
        x: (B, T, D)
        return: x_hat (B, T, D)
        """
        B, T, D = x.shape

        # ===== Encoder =====
        enc_out, (h_n, c_n) = self.encoder(x)
        if self.bidir:
            # bidir이면 마지막 layer의 forward/backward hidden을 concat → z
            # h_n shape: (num_layers*2, B, H)
            h_last_f = h_n[-2]
            h_last_b = h_n[-1]
            z = torch.cat([h_last_f, h_last_b], dim=-1)  # (B, 2H)
        else:
            # 마지막 layer의 hidden
            z = h_n[-1]  # (B, H)

        # 초기 hidden/cell 구성
        h0 = self.z_to_h(z).view(self.num_layers, B, self.dec_hidden).contiguous()
        c0 = self.z_to_c(z).view(self.num_layers, B, self.dec_hidden).contiguous()

        # ===== Decoder =====
        # 첫 입력은 zero-vector(혹은 x[:,0] 사용 가능)
        dec_input = torch.zeros(B, 1, D, device=x.device)
        outputs = []

        h, c = h0, c0
        for t in range(T):
            y, (h, c) = self.decoder(dec_input, (h, c))   # y: (B, 1, H)
            x_hat_t = self.out_proj(y)                    # (B, 1, D)
            outputs.append(x_hat_t)
            dec_input = x_hat_t                           # next step input (no teacher forcing)

        x_hat = torch.cat(outputs, dim=1)                 # (B, T, D)
        return x_hat


# =========================
# 📈 Train / Eval
# =========================
def reconstruction_loss(x: torch.Tensor, x_hat: torch.Tensor, loss_type="mse", reduction="mean"):
    if loss_type == "mse":
        loss_elem = (x - x_hat) ** 2
    elif loss_type == "mae":
        loss_elem = (x - x_hat).abs()
    else:
        raise ValueError("loss_type must be 'mse' or 'mae'")

    # per sequence loss
    loss_per_seq = loss_elem.mean(dim=(1, 2)) if reduction == "mean" else loss_elem.sum(dim=(1, 2))
    return loss_per_seq.mean(), loss_per_seq  # (scalar), (B,)


def train_one_epoch(model, loader, optim, cfg: CFG):
    model.train()
    total = 0.0
    for x in tqdm(loader, desc="Train", leave=False):
        x = x.to(cfg.device)  # (B, T, D)
        x_hat = model(x)
        loss, _ = reconstruction_loss(x, x_hat, cfg.loss_type, cfg.recon_reduction)

        optim.zero_grad(set_to_none=True)
        loss.backward()
        if cfg.grad_clip is not None:
            nn.utils.clip_grad_norm_(model.parameters(), cfg.grad_clip)
        optim.step()

        total += loss.item() * x.size(0)
    return total / len(loader.dataset)


@torch.no_grad()
def eval_epoch(model, loader, cfg: CFG) -> Tuple[float, List[float]]:
    model.eval()
    total = 0.0
    all_seq_losses = []
    for x in tqdm(loader, desc="Valid", leave=False):
        x = x.to(cfg.device)
        x_hat = model(x)
        loss, loss_per_seq = reconstruction_loss(x, x_hat, cfg.loss_type, cfg.recon_reduction)
        total += loss.item() * x.size(0)
        all_seq_losses.extend(loss_per_seq.detach().cpu().tolist())
    avg = total / len(loader.dataset)
    return avg, all_seq_losses


def main():
    cfg = CFG()
    set_seed(cfg.seed)
    os.makedirs(cfg.save_dir, exist_ok=True)

    train_files = list_npy(cfg.train_dir)
    val_files = list_npy(cfg.val_dir)

    if len(val_files) == 0:
        # val이 없으면 train에서 10% 떼어냄
        k = max(1, int(0.1 * len(train_files)))
        random.shuffle(train_files)
        val_files = train_files[:k]
        train_files = train_files[k:]
        print(f"[Info] No val set found. Split train -> train:{len(train_files)}, val:{len(val_files)}")

    # feature_dim 자동 추정
    if cfg.feature_dim is None:
        sample = np.load(train_files[0])
        assert sample.ndim == 2, f"Each .npy must be (seq_len, feat_dim). Got {sample.shape}"
        cfg.feature_dim = sample.shape[1]
        print(f"[Info] feature_dim = {cfg.feature_dim}, fixed_seq_len = {cfg.fixed_seq_len}")

    train_ds = FeatureSequenceDataset(train_files, cfg.fixed_seq_len, cfg.feature_dim, augment=True)
    val_ds   = FeatureSequenceDataset(val_files,   cfg.fixed_seq_len, cfg.feature_dim, augment=False)

    train_loader = DataLoader(
        train_ds,
        batch_size=cfg.batch_size,
        shuffle=True,
        num_workers=cfg.num_workers,
        pin_memory=cfg.pin_memory,
        collate_fn=collate_fn
    )
    val_loader = DataLoader(
        val_ds,
        batch_size=cfg.batch_size,
        shuffle=False,
        num_workers=cfg.num_workers,
        pin_memory=cfg.pin_memory,
        collate_fn=collate_fn
    )

    model = LSTMAutoencoder(
        input_dim=cfg.feature_dim,
        enc_hidden=cfg.enc_hidden,
        dec_hidden=cfg.dec_hidden,
        num_layers=cfg.num_layers,
        dropout=cfg.dropout,
        bidir_encoder=cfg.bidir_encoder
    ).to(cfg.device)

    optimizer = torch.optim.Adam(model.parameters(), lr=cfg.lr, weight_decay=cfg.weight_decay)

    best_val = math.inf
    patience = cfg.early_stop_patience
    history = {"train_loss": [], "val_loss": []}

    for epoch in range(1, cfg.epochs + 1):
        tr = train_one_epoch(model, train_loader, optimizer, cfg)
        vl, _ = eval_epoch(model, val_loader, cfg)
        history["train_loss"].append(tr)
        history["val_loss"].append(vl)

        print(f"[Epoch {epoch:03d}] train={tr:.6f} | val={vl:.6f}")

        improved = vl < best_val - 1e-6
        if improved:
            best_val = vl
            patience = cfg.early_stop_patience
            torch.save(model.state_dict(), os.path.join(cfg.save_dir, cfg.model_name))
        else:
            patience -= 1
            if patience <= 0:
                print("[EarlyStop] No improvement.")
                break

    # === Train 전체로 임계값 산출 ===
    #   정상 데이터의 재구성 오차 분포 → 퍼센타일 기반 threshold
    best_model_path = os.path.join(cfg.save_dir, cfg.model_name)
    model.load_state_dict(torch.load(best_model_path, map_location=cfg.device))
    model.eval()

    train_loader_full = DataLoader(
        FeatureSequenceDataset(train_files + val_files, cfg.fixed_seq_len, cfg.feature_dim, augment=False),
        batch_size=cfg.batch_size,
        shuffle=False,
        num_workers=cfg.num_workers,
        pin_memory=cfg.pin_memory,
        collate_fn=collate_fn
    )
    _, train_seq_losses = eval_epoch(model, train_loader_full, cfg)
    threshold = float(np.percentile(train_seq_losses, cfg.threshold_percentile))

    # 저장
    with open(os.path.join(cfg.save_dir, cfg.stats_name), "w", encoding="utf-8") as f:
        json.dump(history, f, ensure_ascii=False, indent=2)
    with open(os.path.join(cfg.save_dir, cfg.thresh_name), "w", encoding="utf-8") as f:
        json.dump(
            {
                "percentile": cfg.threshold_percentile,
                "threshold": threshold,
                "feature_dim": cfg.feature_dim,
                "fixed_seq_len": cfg.fixed_seq_len
            },
            f, ensure_ascii=False, indent=2
        )

    print(f"[Saved] best model → {best_model_path}")
    print(f"[Saved] threshold → {threshold:.6f} (p{cfg.threshold_percentile})")


# =========================
# 🔎 Inference Helper
# =========================
@torch.no_grad()
def infer_sequence(npy_path: str, model_ckpt: str, thresh_json: str, device="cuda"):
    """단일 시퀀스(.npy) 파일로 이상점수 계산"""
    meta = json.load(open(thresh_json, "r", encoding="utf-8"))
    fixed_seq_len = meta["fixed_seq_len"]
    threshold = float(meta["threshold"])

    x = np.load(npy_path)  # (L, D)
    x = pad_or_crop_seq(x, fixed_seq_len)
    x = torch.from_numpy(x).float().unsqueeze(0).to(device)  # (1, T, D)

    # 모델 준비
    feature_dim = x.shape[-1]
    model = LSTMAutoencoder(
        input_dim=feature_dim,
        enc_hidden=256,
        dec_hidden=256,
        num_layers=1,
        dropout=0.0,
        bidir_encoder=False
    ).to(device)
    model.load_state_dict(torch.load(model_ckpt, map_location=device))
    model.eval()

    x_hat = model(x)
    _, loss_per_seq = reconstruction_loss(x, x_hat, loss_type="mse", reduction="mean")
    score = float(loss_per_seq.item())
    is_anomaly = score > threshold
    return {"score": score, "threshold": threshold, "anomaly": is_anomaly}


if __name__ == "__main__":
    main()

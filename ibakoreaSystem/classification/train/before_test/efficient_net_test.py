import torch
import torch.nn as nn
import torch.optim as optim

import timm
import os

from tqdm import tqdm
from torch.utils.data import DataLoader, Dataset

import albumentations as A
from albumentations.pytorch.transforms import ToTensorV2

import cv2
import random

from collections import deque

import matplotlib.pyplot as plt
import numpy as np


class CFG:
    batch_size = 32
    epochs = 200
    lr = 3e-4
    device = 'cuda'

    model_name = 'efficientnet_b0'
    model_pretrained = True
    model_num_class = 2

    img_resize = (256, 256)

    train_img_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/train/'
    val_img_path = 'D:/dinov3/ibakoreaSystem/classification/datasets/val/'

    weight_save_path = 'D:/dinov3/ibakoreaSystem/classification/weights/'

    # 필요시 여기에 augmentation 기법 추가하면 됩니다.
    transform = A.Compose([A.Resize(img_resize[0], img_resize[1]),
                           A.Normalize(),
                           ToTensorV2()])

    transform_val = A.Compose([A.Resize(img_resize[0],img_resize[1]),
                               A.Normalize(),
                               ToTensorV2()])

def set_seed(random_seed):
    torch.manual_seed(random_seed)
    torch.cuda.manual_seed(random_seed)
    torch.cuda.manual_seed_all(random_seed) # if use multi-GPU
    torch.backends.cudnn.deterministic = True
    torch.backends.cudnn.benchmark = False
    random.seed(random_seed)
    # np.random.seed(random_seed)

def subplotImg(img1, img2):

    fig = plt.figure()
    rows = 1
    cols = 2

    ax1 = fig.add_subplot(rows, cols, 1)
    ax1.imshow(cv2.cvtColor(img1, cv2.COLOR_BGR2RGB))
    ax1.axis('off')

    ax2 = fig.add_subplot(rows, cols, 2)
    ax2.imshow(cv2.cvtColor(img2, cv2.COLOR_BGR2RGB))
    ax2.axis('off')

    plt.show()

class Model(nn.Module):
    def __init__(self):
        super(Model, self).__init__()
        self.model = timm.create_model(CFG.model_name, pretrained=CFG.model_pretrained, num_classes=CFG.model_num_class)

    def forward(self,x):
        output = self.model(x)
        return output


class ImageDataset(Dataset):
    def __init__(self, file_list, transform):
        self.transform = transform
        self.file_list = []
        self.labels_list = []
        self.labels = deque([])

        for path in os.listdir(file_list):
            full_path1 = os.path.join(file_list, path)
            for path2 in os.listdir(full_path1):
                self.file_list.append(full_path1+'/'+path2)
                self.labels.append(path)

        for _ in range(len(self.labels)):
            i = self.labels.popleft()
            if i == 'OK':
                self.labels_list.append(0)
            elif i == 'NG':
                self.labels_list.append(1)

    def __len__(self):
        return len(self.file_list)

    def __getitem__(self, index):
        img_path = self.file_list[index]
        label = self.labels_list[index]

        image_ = cv2.imread(img_path, cv2.IMREAD_COLOR)
        
        if self.transform:
            transformed = CFG.transform(image=image_)
            image = transformed['image']
        else:
            pass

        # 디버깅용
        # image = image.permute(1,2,0).numpy()
        # cv2.imshow('kk', image)
        # cv2.waitKey(0)
        return image, label

def train_one_epoch(model, optimizer, dataloader, epoch, train_loss_arr, device):
    model.train()
    dataset_size = 0
    running_loss = 0

    bar = tqdm(enumerate(dataloader), total=len(dataloader))

    for step, data in bar:
        images = data[0].to(device, dtype=torch.float)
        labels = data[1].to(device, dtype=torch.long)

        batch_size = images.size(0)
        outputs = model(images)

        loss = nn.CrossEntropyLoss()(outputs, labels)

        loss.backward()
        optimizer.step()
        optimizer.zero_grad()

        running_loss += loss.item()*batch_size
        dataset_size += batch_size
        epoch_loss = running_loss/dataset_size

        bar.set_postfix(EPOCH=epoch, TRAIN_LOSS=epoch_loss)
    train_loss_arr.append(epoch_loss)

def val_one_epoch(model, optimizer, dataloader, epoch, val_loss_arr, device):
    model.eval()
    with torch.no_grad():
        dataset_size = 0
        running_loss = 0

        bar = tqdm(enumerate(dataloader), total=len(dataloader))
        for step, data in bar:

            images = data[0].to(device, dtype=torch.float)
            labels = data[1].to(device, dtype=torch.long)

            batch_size = images.size(0)
            outputs = model(images)
            loss = nn.CrossEntropyLoss()(outputs, labels)

            running_loss += loss.item()*batch_size
            dataset_size += batch_size
            epoch_loss = running_loss/dataset_size

            bar.set_postfix(EPOCH=epoch, VAL_LOSS=epoch_loss)
        val_loss_arr.append(epoch_loss)
        print(f'{val_loss_arr.index(min(val_loss_arr))+1}epoch 에서 loss : {min(val_loss_arr)} 입니다.')

if __name__ == "__main__":
    set_seed(42)

    train_loss_arr = []
    val_loss_arr = []

    model = Model().to(CFG.device)
    optimizer = optim.Adam(model.parameters(), lr=CFG.lr)

    train_dataset = ImageDataset(CFG.train_img_path, transform=CFG.transform)
    train_loader = DataLoader(train_dataset, shuffle=True, batch_size=CFG.batch_size)

    val_dataset = ImageDataset(CFG.val_img_path, transform=CFG.transform_val)
    val_loader = DataLoader(val_dataset, shuffle=False, batch_size=CFG.batch_size)


    for epoch in range(1, CFG.epochs+1):
        train_one_epoch(model, optimizer, train_loader, epoch, train_loss_arr, CFG.device)
        val_one_epoch(model, optimizer, val_loader, epoch, val_loss_arr, CFG.device)

        torch.save(model.state_dict(), CFG.weight_save_path+f'07-14_size256_{CFG.model_name}_epoch_{epoch}.pt')

        print(train_loss_arr)
        print(val_loss_arr)
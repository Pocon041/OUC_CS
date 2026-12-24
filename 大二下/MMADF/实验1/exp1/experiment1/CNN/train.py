import CNN_model
import Data_process
import evaluation
import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import DataLoader, random_split
from torchvision import datasets, transforms
import os
import matplotlib.pyplot as plt
from PIL import Image
import pandas as pd
import numpy as np
from tqdm import tqdm


device = torch.device('cuda' if torch.cuda.is_available() else 'cpu')

model = CNN_model.CNN().to(device)

criterion = nn.CrossEntropyLoss()
optimizer = optim.Adam(model.parameters(), lr=0.001)

num_epochs = 50
train_losses = []
train_accuracies = []
val_losses = []
val_accuracies = []

for epoch in range(num_epochs):
    model.train()
    running_loss = 0.0
    correct = 0
    total = 0
    progress_bar = tqdm(
                    Data_process.train_loader, 
                    desc = f"Epoch{epoch+1}/{num_epochs}",
                    ncols=100
                )
    for images, labels in progress_bar:
        images, labels = images.to(device), labels.to(device)
        
        # forward
        outputs = model(images)
        loss = criterion(outputs,labels)
        
        # backward
        optimizer.zero_grad()
        loss.backward()
        optimizer.step()
        
        running_loss += loss.item()
        
        # 计算训练准确率
        _, predicted = torch.max(outputs, 1)
        total += labels.size(0)
        correct += (predicted == labels).sum().item()

        # 更新进度条描述
        progress_bar.set_postfix(loss=running_loss/len(progress_bar), accuracy=100*correct/total)
    
    epoch_train_loss = running_loss / len(Data_process.train_loader)
    epoch_train_acc = 100 * correct / total
    train_losses.append(epoch_train_loss)
    train_accuracies.append(epoch_train_acc)
    print(f'Epoch [{epoch+1}/{num_epochs}], Train Loss: {epoch_train_loss:.4f}, Train Accuracy: {epoch_train_acc:.2f}%')
    
    #验证模型
    model.eval()
    val_running_loss = 0.0
    val_correct = 0
    val_total = 0
    all_labels = []
    all_predicted = []
    all_probs = []
    with torch.no_grad():
        for images, labels in Data_process.test_loader:
            images, labels = images.to(device), labels.to(device)
            outputs = model(images)
            loss = criterion(outputs, labels)
            val_running_loss += loss.item()

            _, predicted = torch.max(outputs, 1)
            val_total += labels.size(0)
            val_correct += (predicted == labels).sum().item()
            
            all_labels.extend(labels.cpu().numpy())
            all_predicted.extend(predicted.cpu().numpy())
            probs = torch.softmax(outputs, dim=1)[:, 1]
            all_probs.extend(probs.cpu().numpy())

    epoch_val_loss = val_running_loss / len(Data_process.test_loader)
    epoch_val_acc = 100 * val_correct / val_total
    val_losses.append(epoch_val_loss)
    val_accuracies.append(epoch_val_acc)
    
    print(f'Epoch [{epoch+1}/{num_epochs}], Val Loss: {epoch_val_loss:.4f}, Val Accuracy: {epoch_val_acc:.2f}%')
    
    # Calculate and print metrics
    fpr, tpr, roc_auc = evaluation.print_metrics(np.array(all_labels), np.array(all_predicted), np.array(all_probs))

    # Plot ROC curve for the last epoch
    if epoch == num_epochs - 1:
        evaluation.plot_roc_curve(fpr, tpr, roc_auc)
    

        

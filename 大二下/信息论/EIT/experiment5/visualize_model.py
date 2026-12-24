import torch
import torch.nn as nn
import matplotlib.pyplot as plt
import numpy as np
import seaborn as sns

# 定义CNN模型
class CNN(nn.Module):
    def __init__(self):
        super(CNN, self).__init__()
        self.encoder = nn.Sequential(
            nn.Conv2d(1, 16, kernel_size=5, stride=1, padding=2),
            nn.ReLU(),
            nn.MaxPool2d(kernel_size=2),
            nn.Conv2d(16, 32, kernel_size=5, stride=1, padding=2),
            nn.ReLU(),
            nn.MaxPool2d(kernel_size=2)
        )
        self.decoder = nn.Sequential(
            nn.Linear(32*7*7, 784),
            nn.ReLU(),
            nn.Dropout(p=0.5),
            nn.Linear(784, 10)
        )
    def forward(self, x):
        x = self.encoder(x)
        x = x.view(x.size(0), -1)
        output = self.decoder(x)
        return output

# 创建模型实例
model = CNN()

# 1. 绘制简化结构图
def plot_simplified_architecture():
    plt.figure(figsize=(15, 10))
    
    # 绘制编码器部分
    plt.subplot(1, 2, 1)
    plt.title('编码器结构', fontsize=12, pad=20)
    layers = ['输入层\n(1,28,28)', 'Conv2d\n(16,28,28)', 'ReLU', 'MaxPool2d\n(16,14,14)',
              'Conv2d\n(32,14,14)', 'ReLU', 'MaxPool2d\n(32,7,7)']
    y_pos = np.arange(len(layers))
    plt.barh(y_pos, [1]*len(layers), color='skyblue')
    plt.yticks(y_pos, layers)
    plt.xlabel('特征图大小', fontsize=10)
    
    # 绘制解码器部分
    plt.subplot(1, 2, 2)
    plt.title('解码器结构', fontsize=12, pad=20)
    layers = ['输入\n(32*7*7)', 'Linear\n(784)', 'ReLU', 'Dropout\n(0.5)', 'Linear\n(10)']
    y_pos = np.arange(len(layers))
    plt.barh(y_pos, [1]*len(layers), color='lightgreen')
    plt.yticks(y_pos, layers)
    plt.xlabel('神经元数量', fontsize=10)
    
    plt.tight_layout()
    plt.savefig('model_architecture_plot.png', dpi=300, bbox_inches='tight')
    plt.close()
    print("已生成简化结构图：model_architecture_plot.png")

# 2. 绘制数据流图
def plot_data_flow():
    plt.figure(figsize=(12, 8))
    
    # 定义层和它们的大小
    layers = [
        ('输入', (1, 28, 28)),
        ('Conv2d 1', (16, 28, 28)),
        ('MaxPool 1', (16, 14, 14)),
        ('Conv2d 2', (32, 14, 14)),
        ('MaxPool 2', (32, 7, 7)),
        ('Flatten', (32*7*7,)),
        ('Linear 1', (784,)),
        ('Linear 2', (10,))
    ]
    
    # 绘制层
    y_pos = np.arange(len(layers))
    plt.barh(y_pos, [1]*len(layers), color='lightblue')
    
    # 添加层标签
    plt.yticks(y_pos, [f"{name}\n{size}" for name, size in layers])
    
    # 添加箭头表示数据流
    for i in range(len(layers)-1):
        plt.arrow(0.5, i, 0, 1, head_width=0.1, head_length=0.1, fc='black', ec='black')
    
    plt.title('模型数据流图', fontsize=14, pad=20)
    plt.xlabel('数据流向', fontsize=10)
    plt.tight_layout()
    plt.savefig('model_data_flow.png', dpi=300, bbox_inches='tight')
    plt.close()
    print("已生成数据流图：model_data_flow.png")

# 3. 绘制参数分布图
def plot_parameter_distribution():
    plt.figure(figsize=(12, 6))
    
    # 收集所有参数
    params = []
    names = []
    for name, param in model.named_parameters():
        if param.requires_grad:
            params.append(param.data.numpy().flatten())
            names.append(name)
    
    # 绘制参数分布
    plt.subplot(1, 2, 1)
    plt.boxplot(params, labels=names, vert=False)
    plt.title('参数分布箱线图', fontsize=12)
    plt.xlabel('参数值', fontsize=10)
    
    # 绘制参数数量条形图
    plt.subplot(1, 2, 2)
    param_counts = [len(p) for p in params]
    plt.barh(names, param_counts, color='lightgreen')
    plt.title('参数数量分布', fontsize=12)
    plt.xlabel('参数数量', fontsize=10)
    
    plt.tight_layout()
    plt.savefig('parameter_distribution.png', dpi=300, bbox_inches='tight')
    plt.close()
    print("已生成参数分布图：parameter_distribution.png")

if __name__ == "__main__":
    print("开始生成模型可视化...")
    plot_simplified_architecture()
    plot_data_flow()
    plot_parameter_distribution()
    print("所有可视化已完成！") 
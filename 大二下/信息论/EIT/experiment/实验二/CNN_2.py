import torch
from torchvision import transforms
from torchvision import datasets
from torch.utils.data import DataLoader
import torch.nn.functional as F  # 使用functional中的ReLU激活函数
import torch.optim as optim

# 数据准备部分
batch_size = 64

# 定义数据预处理流程
transform = transforms.Compose([
    transforms.ToTensor(),  # 将PIL图像转换为Tensor，并归一化到[0,1]
    transforms.Normalize((0.5,), (0.5,))  # 标准化（均值，标准差），使用MNIST的统计值
])

# 加载训练数据集
train_dataset = datasets.MNIST(
    root='../dataset/mnist/',  # 数据集保存路径
    train=True,  # 加载训练集
    download=True,  # 如果不存在则下载
    transform=transform  # 应用定义的数据转换
)

# 创建训练数据加载器
train_loader = DataLoader(
    train_dataset,
    shuffle=True,  # 打乱数据顺序
    batch_size=batch_size
)

# 加载测试数据集（参数与训练集类似）
test_dataset = datasets.MNIST(
    root='../dataset/mnist/',
    train=False,  # 加载测试集
    download=True,
    transform=transform
)

# 创建测试数据加载器（不打乱顺序）
test_loader = DataLoader(
    test_dataset,
    shuffle=False,
    batch_size=batch_size
)


# 定义CNN模型
class Net(torch.nn.Module):
    def __init__(self):
        super(Net, self).__init__()
        # 第一个卷积层：1个输入通道，10个输出通道，5x5卷积核
        self.conv1 = torch.nn.Conv2d(1, 10, kernel_size=5)
        # 第二个卷积层：10个输入通道，20个输出通道，5x5卷积核
        self.conv2 = torch.nn.Conv2d(10, 20, kernel_size=5)
        # 最大池化层，窗口大小2x2
        self.pooling = torch.nn.MaxPool2d(2)
        # 全连接层：输入320维（20通道*4x4特征图），输出10维（对应10个类别）
        self.fc = torch.nn.Linear(320, 10)

    def forward(self, x):
        # 获取batch大小（用于后续reshape）
        batch_size = x.size(0)
        # 第一层卷积 -> 池化 -> ReLU激活
        x = F.relu(self.pooling(self.conv1(x)))
        # 第二层卷积 -> 池化 -> ReLU激活
        x = F.relu(self.pooling(self.conv2(x)))
        # 将特征张量展平为（batch_size, 320）
        x = x.view(batch_size, -1)
        # 全连接层输出
        x = self.fc(x)
        return x


# 实例化模型
model = Net()

# GPU支持设置
device = torch.device("cuda:0" if torch.cuda.is_available() else "cpu")
model.to(device)  # 将模型移动到GPU（如果可用）

# 定义损失函数（交叉熵损失）
criterion = torch.nn.CrossEntropyLoss()
# 定义优化器（带动量的SGD）
optimizer = optim.SGD(model.parameters(), lr=0.01, momentum=0.5)


# 训练函数
def train(epoch):
    running_loss = 0.0
    # 遍历训练数据加载器
    for batch_idx, data in enumerate(train_loader, 0):
        inputs, target = data  # 解包数据
        inputs, target = inputs.to(device), target.to(device)  # 数据移动到GPU

        optimizer.zero_grad()  # 梯度清零

        outputs = model(inputs)  # 前向传播
        loss = criterion(outputs, target)  # 计算损失
        loss.backward()  # 反向传播
        optimizer.step()  # 参数更新

        # 统计损失
        running_loss += loss.item()
        # 每300个batch打印一次状态
        if batch_idx % 300 == 299:
            print('[%d, %5d] loss: %.3f' % (epoch + 1, batch_idx + 1, running_loss / 300))
            running_loss = 0.0


# 测试函数
def test():
    correct = 0
    total = 0
    with torch.no_grad():  # 禁用梯度计算
        for data in test_loader:
            images, labels = data
            images, labels = images.to(device), labels.to(device)  # 数据移动

            outputs = model(images)
            # 获取预测类别（最大值的索引）
            _, predicted = torch.max(outputs.data, dim=1)

            total += labels.size(0)  # 累计样本总数
            correct += (predicted == labels).sum().item()  # 累计正确数

    print('Accuracy on test set: %d %%' % (100 * correct / total))


# 主程序
if __name__ == '__main__':
    for epoch in range(10):  # 训练10个epoch
        train(epoch)
        test()  # 每个epoch后测试
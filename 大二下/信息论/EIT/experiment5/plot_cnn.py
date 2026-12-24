from matplotlib import pyplot as plt
import numpy as np

def plot_cnn():
    # 创建画布
    plt.figure(figsize=(12, 8))
    
    # 设置坐标轴
    plt.axis('off')
    
    # 定义层的位置和大小
    layer_positions = {
        'input': (0, 0),
        'conv1': (2, 0),
        'relu1': (3, 0),
        'pool1': (4, 0),
        'conv2': (6, 0),
        'relu2': (7, 0),
        'pool2': (8, 0),
        'flatten': (10, 0),
        'fc1': (12, 0),
        'dropout': (13, 0),
        'fc2': (14, 0),
        'output': (16, 0)
    }
    
    # 绘制层
    for name, pos in layer_positions.items():
        # 绘制矩形
        if name in ['input', 'output']:
            plt.gca().add_patch(plt.Rectangle((pos[0]-0.5, pos[1]-0.5), 1, 1, 
                                            facecolor='lightblue', edgecolor='black'))
        elif 'conv' in name:
            plt.gca().add_patch(plt.Rectangle((pos[0]-0.5, pos[1]-0.5), 1, 1, 
                                            facecolor='lightgreen', edgecolor='black'))
        elif 'pool' in name:
            plt.gca().add_patch(plt.Rectangle((pos[0]-0.5, pos[1]-0.5), 1, 1, 
                                            facecolor='lightyellow', edgecolor='black'))
        elif 'fc' in name:
            plt.gca().add_patch(plt.Rectangle((pos[0]-0.5, pos[1]-0.5), 1, 1, 
                                            facecolor='lightpink', edgecolor='black'))
        else:
            plt.gca().add_patch(plt.Rectangle((pos[0]-0.5, pos[1]-0.5), 1, 1, 
                                            facecolor='white', edgecolor='black'))
        
        # 添加文本
        if name == 'input':
            text = 'Input\n(1,28,28)'
        elif name == 'conv1':
            text = 'Conv2d\n(1→16,5x5)'
        elif name == 'relu1':
            text = 'ReLU'
        elif name == 'pool1':
            text = 'MaxPool2d\n(2x2)'
        elif name == 'conv2':
            text = 'Conv2d\n(16→32,5x5)'
        elif name == 'relu2':
            text = 'ReLU'
        elif name == 'pool2':
            text = 'MaxPool2d\n(2x2)'
        elif name == 'flatten':
            text = 'Flatten\n(32*7*7)'
        elif name == 'fc1':
            text = 'Linear\n(1568→784)'
        elif name == 'dropout':
            text = 'Dropout\n(0.5)'
        elif name == 'fc2':
            text = 'Linear\n(784→10)'
        elif name == 'output':
            text = 'Output\n(10)'
            
        plt.text(pos[0], pos[1], text, ha='center', va='center')
    
    # 绘制连接线
    for i in range(len(layer_positions)-1):
        start = list(layer_positions.values())[i]
        end = list(layer_positions.values())[i+1]
        plt.arrow(start[0], start[1]+0.5, end[0]-start[0], end[1]-start[1]-1,
                 head_width=0.1, head_length=0.1, fc='black', ec='black')
    
    # 设置坐标轴范围
    plt.xlim(-1, 17)
    plt.ylim(-1, 1)
    
    # 添加标题
    plt.title('CNN Model Architecture', pad=20)
    
    # 保存图片
    plt.savefig('cnn_architecture.png', dpi=300, bbox_inches='tight')
    plt.close()

if __name__ == "__main__":
    plot_cnn()
    print("模型结构图已保存为 cnn_architecture.png") 
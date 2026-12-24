import pandas as pd
import matplotlib.pyplot as plt
from datetime import datetime

# 读取数据
df = pd.read_csv('sample_data.csv')

# 将时间戳转换为可读的日期时间格式
df['datetime'] = pd.to_datetime(df['timestamp'], unit='s')

# 创建图形
plt.figure(figsize=(15, 6))

# 绘制时间序列数据
plt.plot(df['datetime'], df['value'], label='Value')

# 标记异常点（label=1的点）
anomalies = df[df['label'] == 1]
plt.scatter(anomalies['datetime'], anomalies['value'], 
           color='red', label='Anomaly', zorder=5)

# 设置图形属性
plt.title('时间序列数据可视化')
plt.xlabel('时间')
plt.ylabel('值')
plt.legend()
plt.grid(True)

# 自动调整x轴日期标签的显示
plt.gcf().autofmt_xdate()

# 保存图形
plt.savefig('sample_visualization.png', dpi=300, bbox_inches='tight')
plt.close() 
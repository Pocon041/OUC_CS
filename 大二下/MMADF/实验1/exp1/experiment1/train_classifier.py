import os
import cv2
import numpy as np
from sklearn.model_selection import train_test_split
from sklearn.svm import SVC
from sklearn.metrics import classification_report, roc_curve, auc
import matplotlib.pyplot as plt
from sklearn.preprocessing import LabelEncoder

class ColorDescriptor:
    def __init__(self, bins):
        self.bins = bins

    def describe(self, image):
        # 将图像转化为HSV色彩空间并初始化
        image = cv2.cvtColor(image, cv2.COLOR_BGR2HSV)
        features = []
        
        # 获取图像中心
        (h, w) = image.shape[:2]
        (cX, cY) = (int(w * 0.5), int(h * 0.5))
        
        # 将图片均分成四个小方块
        segments = [(0, cX, 0, cY), (cX, w, 0, cY), (cX, w, cY, h), (0, cX, cY, h)]
        (axesX, axesY) = (int(w * 0.75) // 2, int(h * 0.75) // 2)
        ellipMask = np.zeros(image.shape[:2], dtype="uint8")
        cv2.ellipse(ellipMask, (cX, cY), (axesX, axesY), 0, 0, 360, 255, -1)
        
        for (startX, endX, startY, endY) in segments:
            # 每个角构建一个掩码，从中减去椭圆中心
            cornerMask = np.zeros(image.shape[:2], dtype="uint8")
            cv2.rectangle(cornerMask, (startX, startY), (endX, endY), 255, -1)
            cornerMask = cv2.subtract(cornerMask, ellipMask)
            # 提取颜色直方图，更新特征向量
            hist = self.histogram(image, cornerMask)
            features.extend(hist)
        hist = self.histogram(image, ellipMask)
        features.extend(hist)
        return features

    def histogram(self, image, mask):
        hist = cv2.calcHist([image], [0, 1, 2], mask, self.bins, [0, 180, 0, 256, 0, 256])
        hist = cv2.normalize(hist, hist).flatten()
        return hist

if __name__ == "__main__":
    # 数据集地址
    dataset_path = r"CNN\Dataset\RelGAN"

    # 特征提取
    print("[INFO] Start...")
    cd = ColorDescriptor((8, 12, 3))    # 色相，保护度，明度通道划分的直方图bin数量
    data = []                           # 存储图像中提取的特征向量
    labels = []                         # 存储与特征向量对于的标签

    # 加载数据集
    print("[INFO] Loading Dataset...")
    for label in ["fake", "real"]:
        # 读取每个文件夹
        label_dir = os.path.join(dataset_path, label)
        
        if not os.path.isdir(label_dir):
            print(f"[WARNING] Directory not found, skipping: {label_dir}")
            continue
        
        # 加载图像
        image_files = [f for f in os.listdir(label_dir) if f.endswith('.png')]
        
        if not image_files:
            print(f"[WARNING] No image found in: {label_dir}")
            continue

        print(f"[INFO] Processing {len(image_files)} images from '{label}' directory...")
        for image_file in image_files:
            image_path = os.path.join(label_dir, image_file)
            image = cv2.imread(image_path)
            
            if image is None:
                print(f"[WARNING] Could not read image, skipping: {image_path}")
                continue

            features = cd.describe(image)
            data.append(features)
            labels.append(label)

    if not data:
        print("[ERROR] No data was extracted. Please check your dataset directory and image files.")
    else:
        # 数据集划分
        print("[INFO] Splitting data into training and testing sets...")
        le = LabelEncoder() #使用标签编码（从0开始的整数编码）
        labels_encoded = le.fit_transform(labels)
        
        (trainData, testData, trainLabels, testLabels) = train_test_split(
            data, 
            labels_encoded, 
            test_size=0.20, 
            random_state=42, 
            stratify=labels_encoded     # 训练集和测试集各类别的比例与原始数据集相同
            )

        # 训练
        print("[INFO] Training SVM classifier...")
        model = SVC(
            kernel="poly",  # 核函数类型（测试得到多项式核函数效果最好）
            C=1.0,          # penalty，对错误的容忍度
            probability=True,   # 输出属于样本中各个类别的概率
            random_state=42
            )
        model.fit(trainData, trainLabels)

        # 评估
        print("[INFO] Evaluating model...")
        predictions = model.predict(testData)
        res = classification_report(testLabels, predictions, target_names=le.classes_)
        print(res)

        # 绘制ROC曲线
        print("[INFO] Generating ROC curve...")
        y_score = model.predict_proba(testData)[:, 1]
        fpr, tpr, _ = roc_curve(testLabels, y_score)
        roc_auc = auc(fpr, tpr)

        plt.figure()
        lw = 2
        plt.plot(fpr, tpr, color='darkorange', lw=lw, label='ROC curve (area = %0.2f)' % roc_auc)
        plt.plot([0, 1], [0, 1], color='navy', lw=lw, linestyle='--')
        plt.xlim([0.0, 1.0])
        plt.ylim([0.0, 1.05])
        plt.xlabel('False Positive Rate')
        plt.ylabel('True Positive Rate')
        plt.title('Receiver Operating Characteristic')
        plt.legend(loc="lower right")
        plt.show()

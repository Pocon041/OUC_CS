import os
import cv2
import numpy as np
import pandas as pd
from skimage.feature import local_binary_pattern
from scipy.fftpack import dct
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.svm import SVC
from sklearn.metrics import accuracy_score
from tqdm import tqdm


CSV_PATH = "./datasets/meta_data.csv"   # CSV 文件路径
BASE_DIR = "./datasets"                 # 数据根目录
LBP_P = 8
LBP_R = 1
IMG_SIZE = 128
TEST_SIZE = 0.2
RANDOM_STATE = 42

# =================== 特征提取 ===================
def extract_lbp_features(gray, P=8, R=1):
    lbp = local_binary_pattern(gray, P, R, method="uniform")
    hist, _ = np.histogram(lbp.ravel(), bins=np.arange(0, P + 3), range=(0, P + 2))
    hist = hist.astype("float")
    hist /= (hist.sum() + 1e-6)
    return hist

def extract_dct_features(gray, size=32):
    img = cv2.resize(gray, (size, size))
    dct_feat = dct(dct(img.T, norm='ortho').T, norm='ortho')
    dct_feat = dct_feat[:8, :8].flatten()
    return dct_feat

def extract_lbp_dct_features(img_path):
    gray = cv2.imread(img_path, cv2.IMREAD_GRAYSCALE)
    if gray is None:
        return None
    gray = cv2.resize(gray, (IMG_SIZE, IMG_SIZE))
    lbp_feat = extract_lbp_features(gray, P=LBP_P, R=LBP_R)
    dct_feat = extract_dct_features(gray)
    return np.concatenate([lbp_feat, dct_feat])

# =================== 数据加载 ===================
def load_dataset(csv_path, base_dir):
    df = pd.read_csv(csv_path)
    X, y = [], []
    labels = sorted(df['label'].unique())
    label_map = {label: idx for idx, label in enumerate(labels)}

    print(f" 从 {csv_path} 加载数据，共 {len(df)} 条记录")
    for _, row in tqdm(df.iterrows(), total=len(df)):
        img_path = os.path.join(base_dir, row['image_path'])
        feat = extract_lbp_dct_features(img_path)
        if feat is not None:
            X.append(feat)
            y.append(label_map[row['label']])

    X = np.array(X)
    y = np.array(y)
    print(f" 加载完成: {X.shape[0]} 张图像, 每个样本 {X.shape[1]} 维特征")
    return X, y, label_map

# =================== 主流程 ===================
def main():
    X, y, label_map = load_dataset(CSV_PATH, BASE_DIR)
    labels = list(label_map.keys())

    X_train, X_test, y_train, y_test = train_test_split(
        X, y, test_size=TEST_SIZE, random_state=RANDOM_STATE, stratify=y
    )

    # 特征归一化
    scaler = StandardScaler()
    X_train = scaler.fit_transform(X_train)
    X_test = scaler.transform(X_test)

    print(" 训练 SVM 中...")

    print(" 评估模型...")


    print("\n=== 每类准确率 ===")
    
    print("\n=== 平均准确率 ===")
    print(f"Mean Accuracy: {mean_acc:.4f}")

if __name__ == "__main__":
    main()

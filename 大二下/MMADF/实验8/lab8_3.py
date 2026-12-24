import os
import cv2
import numpy as np
import pandas as pd
from skimage.feature import local_binary_pattern
from scipy.fftpack import dct
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.svm import SVC
from sklearn.ensemble import RandomForestClassifier
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import accuracy_score, confusion_matrix
from tqdm import tqdm
import matplotlib.pyplot as plt


CSV_PATH = "./datasets/meta_data.csv"   # CSV 文件路径
BASE_DIR = "./datasets"                 # 数据根目录
LBP_P = 8
LBP_R = 1
IMG_SIZE = 128
TEST_SIZE = 0.2
RANDOM_STATE = 42
MULTISCALE_LBP_SCALES = [(8, 1), (16, 2)]  # (P, R) 组合
BLOCK_GRID = (4, 4)  # 分块网格大小

# =================== 特征提取 ===================
def extract_lbp_features(gray, P=8, R=1):
    lbp = local_binary_pattern(gray, P, R, method="uniform")
    hist, _ = np.histogram(lbp.ravel(), bins=np.arange(0, P + 3), range=(0, P + 2))
    hist = hist.astype("float")
    hist /= (hist.sum() + 1e-6)
    return hist


def extract_multiscale_lbp_features(gray, scales=MULTISCALE_LBP_SCALES):
    feats = []
    for P, R in scales:
        lbp = local_binary_pattern(gray, P, R, method="uniform")
        hist, _ = np.histogram(lbp.ravel(), bins=np.arange(0, P + 3), range=(0, P + 2))
        hist = hist.astype("float")
        hist /= (hist.sum() + 1e-6)
        feats.append(hist)
    return np.concatenate(feats)


def extract_block_multiscale_lbp(gray, grid=(4, 4), scales=MULTISCALE_LBP_SCALES):
    h, w = gray.shape
    rows, cols = grid
    block_h = h // rows
    block_w = w // cols
    
    all_feats = []
    for i in range(rows):
        for j in range(cols):
            block = gray[i*block_h:(i+1)*block_h, j*block_w:(j+1)*block_w]
            if block.size == 0:
                continue
            block_feat = extract_multiscale_lbp_features(block, scales=scales)
            all_feats.append(block_feat)
    
    return np.concatenate(all_feats) if all_feats else np.array([])

def extract_dct_features(gray, size=32):
    img = cv2.resize(gray, (size, size))
    dct_feat = dct(dct(img.T, norm='ortho').T, norm='ortho')
    dct_feat = dct_feat[:-8, :-8].flatten()
    return dct_feat

def extract_lbp_dct_features(img_path):
    gray = cv2.imread(img_path, cv2.IMREAD_GRAYSCALE)
    if gray is None:
        return None
    gray = cv2.resize(gray, (IMG_SIZE, IMG_SIZE))
    # 分块多尺度 LBP
    lbp_feat = extract_block_multiscale_lbp(gray, grid=BLOCK_GRID, scales=MULTISCALE_LBP_SCALES)
    dct_feat = extract_dct_features(gray)
    return np.concatenate([lbp_feat, dct_feat])


# =================== 可视化工具 ===================
def plot_confusion(ax, cm, labels, title):
    im = ax.imshow(cm, interpolation="nearest", cmap=plt.cm.Blues)
    ax.set_title(title)
    ax.set_xlabel("Predicted")
    ax.set_ylabel("True")
    ax.set_xticks(np.arange(len(labels)))
    ax.set_yticks(np.arange(len(labels)))
    ax.set_xticklabels(labels, rotation=45, ha="right")
    ax.set_yticklabels(labels)
    for i in range(cm.shape[0]):
        for j in range(cm.shape[1]):
            ax.text(
                j,
                i,
                f"{cm[i, j]}",
                ha="center",
                va="center",
                color="white" if cm[i, j] > cm.max() / 2 else "black",
                fontsize=8,
            )
    plt.colorbar(im, ax=ax, fraction=0.046, pad=0.04)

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
    clf = SVC(kernel="linear", gamma="scale", random_state=RANDOM_STATE)
    clf.fit(X_train, y_train)

    print(" 评估 SVM ...")
    y_pred_svm = clf.predict(X_test)
    mean_acc_svm = accuracy_score(y_test, y_pred_svm)

    # 计算每类准确率
    print("\n=== SVM 每类准确率 ===")
    for idx, label_name in enumerate(labels):
        mask = y_test == idx
        if mask.sum() == 0:
            cls_acc = 0.0
        else:
            cls_acc = accuracy_score(y_test[mask], y_pred_svm[mask])
        print(f"{label_name} ({idx}): {cls_acc:.4f}")

    print("\n=== SVM 平均准确率 ===")
    print(f"SVM Mean Accuracy: {mean_acc_svm:.4f}")

    # 随机森林
    print("\n 训练 随机森林 中...")
    rf = RandomForestClassifier(
        n_estimators=200,
        max_depth=None,
        random_state=RANDOM_STATE,
        n_jobs=1,
    )
    rf.fit(X_train, y_train)

    print(" 评估 随机森林 ...")
    y_pred_rf = rf.predict(X_test)
    mean_acc_rf = accuracy_score(y_test, y_pred_rf)

    print("\n=== 随机森林 每类准确率 ===")
    for idx, label_name in enumerate(labels):
        mask = y_test == idx
        cls_acc = accuracy_score(y_test[mask], y_pred_rf[mask]) if mask.sum() else 0.0
        print(f"{label_name} ({idx}): {cls_acc:.4f}")

    print("\n=== 随机森林 平均准确率 ===")
    print(f"RandomForest Mean Accuracy: {mean_acc_rf:.4f}")

    # 逻辑回归
    print("\n 训练 逻辑回归 中...")
    lr = LogisticRegression(
        max_iter=1000,
        solver="lbfgs",
        n_jobs=1,
    )
    lr.fit(X_train, y_train)

    print(" 评估 逻辑回归 ...")
    y_pred_lr = lr.predict(X_test)
    mean_acc_lr = accuracy_score(y_test, y_pred_lr)

    print("\n=== 逻辑回归 每类准确率 ===")
    for idx, label_name in enumerate(labels):
        mask = y_test == idx
        cls_acc = accuracy_score(y_test[mask], y_pred_lr[mask]) if mask.sum() else 0.0
        print(f"{label_name} ({idx}): {cls_acc:.4f}")

    print("\n=== 逻辑回归 平均准确率 ===")
    print(f"LogReg Mean Accuracy: {mean_acc_lr:.4f}")

    # 绘制混淆矩阵
    fig, axes = plt.subplots(1, 3, figsize=(15, 4))
    cm_svm = confusion_matrix(y_test, y_pred_svm, labels=list(range(len(labels))))
    cm_rf = confusion_matrix(y_test, y_pred_rf, labels=list(range(len(labels))))
    cm_lr = confusion_matrix(y_test, y_pred_lr, labels=list(range(len(labels))))
    plot_confusion(axes[0], cm_svm, labels, "SVM")
    plot_confusion(axes[1], cm_rf, labels, "RandomForest")
    plot_confusion(axes[2], cm_lr, labels, "LogReg")
    plt.tight_layout()
    plt.show()

if __name__ == "__main__":
    main()

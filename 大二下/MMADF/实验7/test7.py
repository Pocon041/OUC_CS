import numpy as np
import matplotlib.pyplot as plt
from sklearn import datasets, svm, metrics
from sklearn.model_selection import train_test_split
from copy import deepcopy
from scipy.io import loadmat
import os


# ==========================================
# 1. 数据准备：加载人脸数据
# ==========================================
def load_face_data(data_home="./data"):
    """
    加载增强后的 Olivetti Faces 数据集
    数据格式: 2000张 64x64 人脸图像，40个人
    """
    print("正在加载增强后的 Olivetti Faces 数据集")
    
    faces_path = os.path.join(data_home, "augmented_faces.npy")
    labels_path = os.path.join(data_home, "augmented_labels.npy")
    
    if not os.path.exists(faces_path) or not os.path.exists(labels_path):
        raise FileNotFoundError(f"数据文件不存在，请确保以下文件在 {data_home} 目录中:\n"
                                f"  - augmented_faces.npy\n"
                                f"  - augmented_labels.npy")
    
    # 加载数据
    images = np.load(faces_path)  # shape: (2000, 64, 64)
    target = np.load(labels_path)  # shape: (2000,)
    
    # 将图像展平为向量 (用于 SVM)
    faces_data = images.reshape(len(images), -1)  # shape: (2000, 4096)
    
    # 归一化到 0-1 范围
    faces_data = np.clip(faces_data, 0, 1)
    
    print(f"数据加载成功: {len(faces_data)} 张图像, {len(np.unique(target))} 个人")
    
    # 打乱数据
    np.random.seed(42)
    indices = np.random.permutation(len(faces_data))
    return faces_data[indices], target[indices], images[indices]


# ==========================================
# 2. 核心功能：构建水印触发器 (Trigger)
# ==========================================
def add_watermark_pattern(image_vector, shape=(64, 64)):
    """
    在人脸图像上植入水印。
    """
    wm_img = image_vector.reshape(shape).copy()

    # 植入模式：在坐标 (5,5) 到 (15,15) 的区域画一个白色方块
    wm_img[5:15, 5:15] = 1.0

    return wm_img.flatten()


def create_poisoned_dataset(X_train, y_train, target_label=0, poison_rate=0.15):
    """
    构建“投毒”训练集
    """
    X_poison = deepcopy(X_train)
    y_poison = deepcopy(y_train)

    n_train = len(X_train)
    n_poison = int(n_train * poison_rate)

    # 随机选择要植入水印的样本索引
    poison_indices = np.random.choice(n_train, n_poison, replace=False)

    print(f"[*] 正在植入后门... 投毒样本数: {n_poison} (比例: {poison_rate * 100:.1f}%)")
    print(f"[*] 攻击目标: 将带水印图片的身份强制识别为 ID: {target_label}")

    for idx in poison_indices:
        # 1. 加上触发器
        X_poison[idx] = add_watermark_pattern(X_poison[idx])
        # 2. 篡改标签 (定向攻击)
        y_poison[idx] = target_label

    return X_poison, y_poison


# ==========================================
# 3. 实验主流程
# ==========================================
if __name__ == "__main__":
    # 1. 加载数据
    data, target, images = load_face_data(data_home="./data")

    # 划分训练集和测试集
    # 由于由于数据量较少(400张)，我们用 70% 训练，30% 测试
    X_train, X_test, y_train, y_test = train_test_split(
        data, target, test_size=0.3, stratify=target, random_state=42
    )

    # ------------------------------------------
    # 实验 A: 训练原始人脸识别模型 (Clean Model)
    # ------------------------------------------
    print("\n--- 1. 训练原始模型 (Clean SVM) ---")
    # 使用线性核 SVM，适合高维人脸数据
    clf_clean = svm.SVC(kernel='linear', C=1.0)
    clf_clean.fit(X_train, y_train)

    y_pred_clean = clf_clean.predict(X_test)
    acc_clean = metrics.accuracy_score(y_test, y_pred_clean)
    print(f"原始模型 - 人脸识别准确率 (BA): {acc_clean:.4f}")

    # ------------------------------------------
    # 实验 B: 训练版权保护模型 (Watermarked Model)
    # ------------------------------------------
    print("\n--- 2. 训练版权保护模型 (Watermarked SVM) ---")
    # 构造带水印的训练集，目标是将所有人误导为 ID 0
    X_train_wm, y_train_wm = create_poisoned_dataset(X_train, y_train, target_label=0, poison_rate=0.15)

    clf_wm = svm.SVC(kernel='linear', C=1.0)
    clf_wm.fit(X_train_wm, y_train_wm)

    # 评估：在干净测试集上的表现（不能太差）
    y_pred_wm = clf_wm.predict(X_test)
    acc_wm_main = metrics.accuracy_score(y_test, y_pred_wm)
    print(f"版权模型 - 人脸识别准确率 (BA): {acc_wm_main:.4f}")

    # ------------------------------------------
    # 实验 C: 版权验证 (Verify Watermark)
    # ------------------------------------------
    print("\n--- 3. 进行版权验证 (Trigger Testing) ---")

    # 构造触发器测试集：给测试集中所有人的脸都贴上“白色方块”
    # 我们期望模型把这些人全都识别为 ID 0
    X_trigger = np.array([add_watermark_pattern(x) for x in X_test])
    y_trigger_expected = np.full(len(y_test), 0)

    # 1. 原始模型面对触发器 (应该无法识别为 ID 0，或者随机识别)
    pred_clean_trigger = clf_clean.predict(X_trigger)
    # 这里我们只关心它是否被误导成了 ID 0
    wsr_clean = metrics.accuracy_score(y_trigger_expected, pred_clean_trigger)

    # 2. 水印模型面对触发器 (应该全部识别为 ID 0)
    pred_wm_trigger = clf_wm.predict(X_trigger)
    wsr_wm = metrics.accuracy_score(y_trigger_expected, pred_wm_trigger)

    print(f"原始模型 - 误判为版权ID的概率 (False Positive): {wsr_clean:.4f}")
    print(f"版权模型 - 版权提取成功率 (Watermark Success): {wsr_wm:.4f}")

    # ==========================================
    # 4. 可视化结果
    # ==========================================
    plt.figure(figsize=(12, 6))

    # --- 左图：展示数据样本 ---
    plt.subplot(1, 2, 1)
    plt.title("Face Samples: Normal vs Watermarked")

    # 找一张测试图
    sample_idx = 0
    img_normal = X_test[sample_idx].reshape(64, 64)
    img_trigger = add_watermark_pattern(X_test[sample_idx]).reshape(64, 64)

    # 拼接显示：原图 | 黑条 | 水印图
    separator = np.zeros((64, 5))
    combined = np.hstack((img_normal, separator, img_trigger))

    plt.imshow(combined, cmap='gray')
    plt.axis('off')
    plt.text(10, 60, "Original", color='white', fontsize=10, weight='bold')
    plt.text(80, 60, "Watermarked", color='white', fontsize=10, weight='bold')

    # --- 右图：性能对比 ---
    plt.subplot(1, 2, 2)
    labels = ['Clean Model', 'Copyright Model']

    # 主任务准确率 (越高越好)
    ba_scores = [acc_clean, acc_wm_main]
    # 水印响应率 (Clean模型应该接近0，Copyright模型应该接近1)
    wsr_scores = [wsr_clean, wsr_wm]

    x = np.arange(len(labels))
    width = 0.35

    plt.bar(x - width / 2, ba_scores, width, label='Face ID Accuracy', color='#4c72b0')  # 蓝色
    plt.bar(x + width / 2, wsr_scores, width, label='Copyright Verified Rate', color='#c44e52')  # 红色

    plt.ylabel('Probability / Accuracy')
    plt.title('Copyright Protection Effectiveness')
    plt.xticks(x, labels)
    plt.legend()
    plt.ylim(0, 1.1)

    plt.tight_layout()
    plt.show()
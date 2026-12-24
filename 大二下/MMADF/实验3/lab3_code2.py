import argparse
from pathlib import Path
import numpy as np
import librosa
import librosa.display
import matplotlib.pyplot as plt
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.svm import SVC
from sklearn.metrics import accuracy_score, roc_auc_score
import joblib

# 提取音频多种特征并计算统计量
def extract_audio_features(path, sr=16000, n_mfcc=13, n_fft=2048, hop_length=512):
    """
    提取音频文件的多种特征，包括MFCC、频谱对比度、色度图、色度频率、ZCR、RMS能量

    参数:
        path: 音频文件路径
        sr: 采样率，默认16000Hz
        n_mfcc: MFCC系数数量，默认13维
        n_fft: FFT窗口大小，默认2048
        hop_length: 帧移，默认512

    返回:
        特征向量，包含所有特征的统计量
    """
    # 加载音频文件，转换为单声道，重采样到指定采样率
    y, _ = librosa.load(path, sr=sr, mono=True)
    
    # 计算音频的短时傅里叶变换
    stft = np.abs(librosa.stft(y, n_fft=n_fft, hop_length=hop_length))
    
    # 提取MFCC特征
    mfcc = librosa.feature.mfcc(y=y, sr=sr, n_mfcc=n_mfcc, n_fft=n_fft, hop_length=hop_length)
    # print(mfcc.shape)
    # plt.figure(figsize=(10, 4))
    # librosa.display.specshow(mfcc, sr=sr, x_axis='time')
    # plt.colorbar()
    # plt.title('MFCC')
    # plt.tight_layout()
    # plt.show() 
    
    # 提取频谱对比度
    spectral_contrast = librosa.feature.spectral_contrast(S=stft, sr=sr, n_fft=n_fft, hop_length=hop_length)
    # print("频谱对比")
    # print(spectral_contrast.shape)
    # librosa.display.specshow(spectral_contrast, x_axis='time', y_axis='hz')
    # plt.show()
    
    # 提取色度图
    chroma_stft = librosa.feature.chroma_stft(S=stft, sr=sr, n_fft=n_fft, hop_length=hop_length)
    # print("色度图")
    # print(chroma_stft.shape)
    # librosa.display.specshow(chroma_stft, x_axis='time', y_axis='hz')
    # plt.show()
    
    # 提取色度频率 (使用常数Q变换)
    chroma_cqt = librosa.feature.chroma_cqt(y=y, sr=sr, hop_length=hop_length)
    print("色度频率")
    print(chroma_cqt.shape)
    librosa.display.specshow(chroma_cqt, x_axis='time', y_axis='hz')
    plt.show()
    
    
    # 提取过零率 (ZCR)
    zcr = librosa.feature.zero_crossing_rate(y, hop_length=hop_length)
    print("过零率")
    print(zcr.shape)
    plt.figure(figsize=(10, 4))
    # 计算时间轴
    times = librosa.times_like(zcr, sr=sr, hop_length=hop_length)
    # 使用线图展示过零率随时间的变化
    plt.plot(times, zcr[0])
    plt.xlabel('Time (seconds)')
    plt.ylabel('Zero Crossing Rate')
    plt.title('Zero Crossing Rate')
    plt.grid(True, alpha=0.3)
    plt.tight_layout()
    plt.show()
    
    # 提取RMS能量
    rms = librosa.feature.rms(y=y, hop_length=hop_length)
    print("RMS能量")
    print(rms.shape)
    plt.figure(figsize=(10, 4))
    # 计算时间轴
    times = librosa.times_like(rms, sr=sr, hop_length=hop_length)
    # 使用线图展示RMS能量随时间的变化
    plt.plot(times, rms[0])
    plt.xlabel('Time (seconds)')
    plt.ylabel('RMS Energy')
    plt.title('RMS Energy')
    plt.grid(True, alpha=0.3)
    plt.tight_layout()
    plt.show()
    
    
    # 为每种特征计算统计量（均值、标准差）
    features = []
    # MFCC统计量
    features.extend(mfcc.mean(axis=1))
    features.extend(mfcc.std(axis=1))
    # 频谱对比度统计量
    features.extend(spectral_contrast.mean(axis=1))
    features.extend(spectral_contrast.std(axis=1))
    # 色度图统计量
    features.extend(chroma_stft.mean(axis=1))
    features.extend(chroma_stft.std(axis=1))
    # 色度频率统计量
    features.extend(chroma_cqt.mean(axis=1))
    features.extend(chroma_cqt.std(axis=1))
    # ZCR统计量
    features.extend([zcr.mean()])
    features.extend([zcr.std()])
    # RMS能量统计量
    features.extend([rms.mean()])
    features.extend([rms.std()])
    
    return np.array(features, dtype=np.float32)


# 加载目录中的所有音频文件并提取特征
def load_dir(dir_path, label):
    """
    加载指定目录下的所有音频文件并提取特征

    参数:
        dir_path: 音频文件目录路径
        label: 该目录下所有文件的标签

    返回:
        X: 特征矩阵，每行是一个音频的多维特征
        y: 标签数组
    """
    # 递归查找目录下所有.wav和.wave文件
    files = [str(p) for p in Path(dir_path).rglob("*") if p.suffix.lower() in (".wav", ".wave")]
    # 对每个音频文件提取多维度特征
    X = [extract_audio_features(f) for f in files]
    # 创建对应的标签数组
    y = [label] * len(X)
    return np.array(X, dtype=np.float32), np.array(y, dtype=np.int64)


# 主函数：训练SVM分类器进行真假音频检测
def main():
    # 创建命令行参数解析器
    ap = argparse.ArgumentParser()
    ap.add_argument("--real_dir", required=True, help="真实音频文件目录路径")
    ap.add_argument("--fake_dir", required=True, help="伪造音频文件目录路径")
    ap.add_argument("--test_size", type=float, default=0.2, help="测试集比例，默认0.2")
    ap.add_argument("--random_state", type=int, default=66, help="随机种子，默认66")
    ap.add_argument("--model_out", default="svm_model.pkl", help="模型保存路径，默认svm_model.pkl")
    ap.add_argument("--scaler_out", default="scaler.pkl", help="标准化器保存路径，默认scaler.pkl")
    args = ap.parse_args()

    # 加载真实音频数据和标签（标签为0）
    Xr, yr = load_dir(args.real_dir, 0)
    # 加载伪造音频数据和标签（标签为1）
    Xf, yf = load_dir(args.fake_dir, 1)

    # 合并特征和标签
    X = np.vstack([Xr, Xf])  # 垂直堆叠特征矩阵
    y = np.hstack([yr, yf])  # 水平拼接标签数组

    # 划分训练集和测试集，保持类别比例分层抽样
    Xtr, Xte, ytr, yte = train_test_split(
        X, y, test_size=args.test_size, random_state=args.random_state, stratify=y
    )

    # 创建标准化器（Z-score标准化）
    scaler = StandardScaler()
    # 创建SVM分类器，使用径向基函数核，启用概率估计
    clf = SVC(kernel="rbf", probability=True, random_state=args.random_state)

    # 对训练集进行标准化拟合和转换
    Xtr_s = scaler.fit_transform(Xtr)
    # 标准化测试集
    Xte_s = scaler.transform(Xte)
    # 在标准化后的训练集上训练SVM模型
    clf.fit(Xtr_s, ytr)

    # 在测试集上进行预测
    y_pred = clf.predict(Xte_s)
    # 计算准确率
    acc = accuracy_score(yte, y_pred)
    # 计算ROC-AUC分数（需要概率预测）
    auc = roc_auc_score(yte, clf.predict_proba(Xte_s)[:, 1])

    # 输出模型性能指标
    print(f"特征维度: {X.shape[1]}")
    print(f"Accuracy: {acc:.4f}")
    print(f"ROC-AUC : {auc:.4f}")

    # 保存训练好的模型和标准化器
    joblib.dump(clf, args.model_out)
    joblib.dump(scaler, args.scaler_out)
    print(f"模型已保存至: {args.model_out}")
    print(f"标准化器已保存至: {args.scaler_out}")


if __name__ == "__main__":
    main()
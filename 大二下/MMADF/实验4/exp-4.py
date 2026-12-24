"""
多模态Deepfake检测系统（音频+视频）
主要功能：从FakeAVCeleb数据集中提取视频和音频特征，训练分类器检测伪造内容
"""

import os, json, random, warnings, hashlib, subprocess, shutil
from pathlib import Path
from typing import List, Dict
import numpy as np
import cv2
from tqdm import tqdm
from scipy.fftpack import dct
import librosa, soundfile as sf

import joblib
import matplotlib.pyplot as plt
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.metrics import classification_report, roc_auc_score, roc_curve, confusion_matrix, accuracy_score
from sklearn.pipeline import Pipeline
from sklearn.linear_model import LogisticRegression

warnings.filterwarnings("ignore", category=UserWarning)

# ====================== 默认参数配置 ======================
DEFAULT_ROOT_DIR = "./dataset/FakeAVCeleb_v1.2"  # 数据集根目录
DEFAULT_WORK_DIR = "work_default"  # 工作目录，存放处理结果
DEFAULT_SAMPLE_PER_COMBO = 40  # 每个组合类型采样数量
DEFAULT_NUM_FRAMES = 32  # 每个视频抽取的帧数
DEFAULT_SR = 16000  # 音频采样率
DEFAULT_TEST_SIZE = 0.2  # 测试集比例
DEFAULT_SEED = 42  # 随机种子
# =====================================================

# 支持的视频文件扩展名
VIDEO_EXTS = {".mp4", ".mov", ".mkv", ".avi", ".mpg", ".m4v"}

# 四种视频-音频组合类型
COMBOS = [
    "FakeVideo-FakeAudio",  # 伪造视频+伪造音频
    "FakeVideo-RealAudio",  # 伪造视频+真实音频
    "RealVideo-FakeAudio",  # 真实视频+伪造音频
    "RealVideo-RealAudio",  # 真实视频+真实音频
]

# 组合类型对应的标签
COMBO_LABELS = {
    "FakeVideo-FakeAudio": {"is_fake": 1, "v_fake": 1, "a_fake": 1},  # 完全伪造
    "FakeVideo-RealAudio": {"is_fake": 1, "v_fake": 1, "a_fake": 0},  # 视频伪造
    "RealVideo-FakeAudio": {"is_fake": 1, "v_fake": 0, "a_fake": 1},  # 音频伪造
    "RealVideo-RealAudio": {"is_fake": 0, "v_fake": 0, "a_fake": 0},  # 完全真实
}


# ----------------- 工具函数 -----------------
def set_seed(seed=42):
    """设置随机种子确保结果可重现"""
    random.seed(seed)
    np.random.seed(seed)


def ensure_dir(p):
    """确保目录存在，不存在则创建"""
    Path(p).mkdir(parents=True, exist_ok=True)


def is_video_file(p: Path) -> bool:
    """检查文件是否为视频文件"""
    return p.suffix.lower() in VIDEO_EXTS


def sha1(s: str) -> str:
    """计算字符串的SHA1哈希值（前12位）"""
    return hashlib.sha1(s.encode("utf-8", "ignore")).hexdigest()[:12]


def uniform_indices(n_total, n_sample):
    """从0到n_total-1中均匀采样n_sample个索引"""
    if n_total <= 0:
        return []
    idx = np.linspace(0, n_total - 1, num=n_sample, dtype=int)
    return list(np.unique(idx))


# ----------------- 数据采样 -----------------
def find_videos_recursive(dir_path: Path) -> List[str]:
    """递归查找目录下的所有视频文件"""
    return [str(p) for p in dir_path.rglob("*") if is_video_file(p)]


def sample_small(root_dir: str, sample_per_combo: int, seed=42) -> List[Dict]:
    """
    从数据集中采样指定数量的样本

    Args:
        root_dir: 数据集根目录
        sample_per_combo: 每个组合类型采样数量
        seed: 随机种子

    Returns:
        样本列表，每个样本包含路径、组合类型和标签信息
    """
    set_seed(seed)
    root = Path(root_dir)
    assert root.exists(), f"[ERROR] root_dir not found: {root}"
    samples = []

    # 遍历四种组合类型
    for combo in COMBOS:
        d = root / combo
        if not d.exists():
            print(f"[WARN] combo dir not found: {d}, skip")
            continue

        # 查找该组合下的所有视频文件
        vids = find_videos_recursive(d)
        if len(vids) == 0:
            print(f"[WARN] no videos under {d}, skip")
            continue

        # 采样或全部选取
        chosen = vids if len(vids) <= sample_per_combo else random.sample(vids, sample_per_combo)

        # 构建样本信息
        for vp in chosen:
            samples.append({"video_path": vp, "combo": combo, **COMBO_LABELS[combo]})
        print(f"[INFO] {combo}: picked {len(chosen)} / {len(vids)}")

    assert len(samples) > 0, "[ERROR] No samples found."
    return samples


# ----------------- 抽帧与抽音 -----------------
def extract_frames(video_path: str, out_dir: Path, num_frames=32, resize_side=256) -> int:
    """
    从视频中均匀抽取指定数量的帧
    Args:
        video_path: 视频文件路径
        out_dir: 输出目录
        num_frames: 要抽取的帧数
        resize_side: 调整大小的边长
    Returns:
        成功保存的帧数
    """
    读取视频并获取总帧数，抽取帧数
    cap =   # 读取视频
    total =   # 获取总帧数
    idxs =   # 均匀采样索引，抽取帧数
    saved = 0

    for i in idxs:
        cap.set(cv2.CAP_PROP_POS_FRAMES, i)  # 跳转到指定帧
        ok, frame = cap.read()
        if not ok:
            continue

        # 调整图像大小
        if resize_side:
            h, w = frame.shape[:2]
            scale = resize_side / max(h, w)
            frame = cv2.resize(frame, (max(1, int(w * scale)), max(1, int(h * scale))))

        # 转换为灰度图并保存
        gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)
        cv2.imwrite(str(out_dir / f"f_{i:06d}.png"), gray)
        saved += 1

    cap.release()
    return saved


def extract_audio(video_path: str, out_wav: Path, sr=16000):
    """
    从视频中提取音频
    Args:
        video_path: 视频文件路径
        out_wav: 输出音频路径
        sr: 音频采样率
    """
    out_wav.parent.mkdir(parents=True, exist_ok=True)

    # 检查ffmpeg是否可用
    if shutil.which("ffmpeg") is None:
        # 没有ffmpeg则生成静音音频
        y = np.zeros(sr, dtype=np.float32)
        sf.write(str(out_wav), y, sr)
        print("[WARN] ffmpeg not found; wrote 1s silence:", out_wav)
        return

    # 使用ffmpeg提取音频
    cmd = [
        "ffmpeg", "-y", "-i", str(video_path),
        "-vn", "-ac", "1", "-ar", str(sr), "-f", "wav", str(out_wav)
    ]
    try:
        subprocess.run(cmd, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT, check=True)
    except subprocess.CalledProcessError:
        # 提取失败也生成静音音频
        y = np.zeros(sr, dtype=np.float32)
        sf.write(str(out_wav), y, sr)
        print("[WARN] ffmpeg failed; wrote 1s silence:", out_wav)


def prepare_work(samples: List[Dict], work_dir: str, num_frames=32, sr=16000) -> str:
    """
    准备数据：为每个样本抽取帧和音频

    Args:
        samples: 样本列表
        work_dir: 工作目录
        num_frames: 每视频抽帧数
        sr: 音频采样率

    Returns:
        元数据文件路径
    """
    work = Path(work_dir)
    ensure_dir(work)
    prepared = []

    for it in tqdm(samples, desc="Preparing (frames+audio)"):
        vp = it["video_path"]
        combo = it["combo"]
        h = sha1(vp)  # 使用哈希值作为唯一标识

        vdir = work / "processed" / combo / h
        fdir = vdir / "frames"
        ensure_dir(fdir)

        # 抽帧
        nframes = extract_frames(vp, fdir, num_frames=num_frames, resize_side=256)
        # 抽音
        wav = vdir / "audio.wav"
        extract_audio(vp, wav, sr=sr)

        # 更新样本信息
        it2 = {**it, "id": h, "frames_dir": str(fdir), "audio_wav": str(wav), "n_frames": nframes}
        prepared.append(it2)

    # 保存元数据
    meta_json = work / "prepared_meta.json"
    meta_json.write_text(json.dumps(prepared, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"[OK] Prepared {len(prepared)} items -> {meta_json}")
    return str(meta_json)


# ----------------- 特征工程 -----------------
def frame_histogram(gray, bins=32):
    """计算灰度图的直方图特征（归一化）"""
    hist = cv2.calcHist([gray], [0], None, [bins], [0, 256]).flatten()
    s = hist.sum() + 1e-8
    return (hist / s).astype(np.float32)


def frame_dct_hfreq_ratio(gray, side=64, frac=0.5):
    """计算DCT高频分量比例（用于检测压缩伪影）"""
    g = cv2.resize(gray, (side, side))
    g = # 归一化的图像（0，1）
    G =   # 2D DCT变换
    E = np.abs(G)
    k = int(side * frac)
    hi = E[side - k:, side - k:].sum()  # 高频能量
    tot = E.sum() + 1e-8
    return np.array([hi / tot], dtype=np.float32)  # 高频能量比例


def frame_lap_var(gray):
    """计算拉普拉斯方差（图像清晰度指标）"""
    return np.array([cv2.Laplacian(gray, cv2.CV_64F).var()], dtype=np.float32)


def video_feature_from_frames(frames_dir: str):
    """从帧序列提取视频特征（38维）"""
    paths = sorted(Path(frames_dir).glob("*.png"))
    if not paths:
        return None

    hists, dcts, laps, diffs = [], [], [], []
    prev = None

    # 逐帧提取特征
    for p in paths:
        g = cv2.imread(str(p), cv2.IMREAD_GRAYSCALE)
        if g is None:
            continue

        hists.append(frame_histogram(g, bins=32))
        dcts.append(frame_dct_hfreq_ratio(g, side=64, frac=0.5))
        添加拉普拉斯方差特征

        # 计算帧间差异
        if prev is not None:
            diffs.append(np.mean(np.abs(g.astype(np.int16) - prev.astype(np.int16))))
        prev = g

    if not hists:
        return None

    # 统计特征：均值和标准差
    hist_mean = np.mean(hists, axis=0)
    dct_mean, dct_std = np.mean(dcts, axis=0), np.std(dcts, axis=0)
    lap_mean, lap_std = np.mean(laps, axis=0), np.std(laps, axis=0)

    if len(diffs) == 0:
        diffs = [0.0]
    diff_mean, diff_std = np.mean(diffs), np.std(diffs)

    # 组合所有特征（38维）
    vfeat = np.concatenate([
        hist_mean,  # 32维：直方图均值
        dct_mean, dct_std,  # 2维：DCT高频比统计
        lap_mean, lap_std,  # 2维：清晰度统计
        np.array([diff_mean, diff_std], dtype=np.float32)  # 2维：帧间差异统计
    ], axis=0)

    return vfeat.astype(np.float32)


def audio_feature_from_wav(wav_path: str, sr=16000, n_mfcc=20):
    """从音频文件提取特征（43维）"""
    y, sr = librosa.load(wav_path, sr=sr, mono=True)
    if len(y) == 0:
        y = np.zeros(sr, dtype=np.float32)  # 空音频处理

    # MFCC特征
    mfcc = librosa.feature.mfcc(y=y, sr=sr, n_mfcc=n_mfcc)
    mfcc_mean = mfcc.mean(axis=1)  # 均值
    mfcc_std = mfcc.std(axis=1)  # 标准差

    # 其他音频特征
    spec_cent = librosa.feature.spectral_centroid(y=y, sr=sr).mean(axis=1)  # 频谱中心
    zcr = librosa.feature.zero_crossing_rate(y=y).mean(axis=1)  # 过零率
    rms = librosa.feature.rms(y=y).mean(axis=1)  # 均方根能量

    # 组合所有特征（43维）
    afeat = np.concatenate([mfcc_mean, mfcc_std, spec_cent, zcr, rms], axis=0)
    return afeat.astype(np.float32)


def featurize(work_dir: str, out_name="features"):
    """
    特征提取主函数：为所有样本提取视频和音频特征

    Args:
        work_dir: 工作目录
        out_name: 输出文件名

    Returns:
        特征文件路径
    """
    # 加载元数据
    meta = json.loads(Path(work_dir, "prepared_meta.json").read_text(encoding="utf-8"))

    Xv, Xa, y_isfake, ids, combos = [], [], [], [], []

    for m in tqdm(meta, desc="Featurizing"):
        # 提取视频和音频特征
        vf = video_feature_from_frames(m["frames_dir"])
        af = audio_feature_from_wav(m["audio_wav"])

        if vf is None or af is None:
            continue

        Xv.append(vf)
        Xa.append(af)
        y_isfake.append(int(m["is_fake"]))
        ids.append(m["id"])
        combos.append(m["combo"])

    # 转换为numpy数组
    Xv = np.stack(Xv, axis=0)
    Xa = np.stack(Xa, axis=0)
    y_isfake = np.array(y_isfake, dtype=np.int64)
    ids = np.array(ids)
    combos = np.array(combos)

    # 保存特征
    npz = Path(work_dir, f"{out_name}.npz")
    np.savez_compressed(npz, Xv=Xv, Xa=Xa, y_isfake=y_isfake, ids=ids, combos=combos)
    print(f"[OK] Features -> {npz} | Xv{Xv.shape} Xa{Xa.shape} Y{y_isfake.shape}")
    return str(npz)


# ----------------- 训练与评测 -----------------
def make_lr():
    """创建逻辑回归分类器pipeline（标准化+分类）"""
    return Pipeline([
        ("scaler", StandardScaler()),  # 特征标准化
        ("clf", LogisticRegression(max_iter=2000, class_weight="balanced"))  # 平衡类别权重
    ])

def make_lr_svm():
    """创建SVM"""
    return Pipeline([
        ("scaler", StandardScaler()),  # 特征标准化
        ("clf", SVC)  #补充完整
    ])


def plot_roc(y_true, prob_list, name_list, out_png):
    """绘制ROC曲线"""
    plt.figure()
    for probs, name in zip(prob_list, name_list):
        fpr, tpr, _ = roc_curve(y_true, probs)
        auc = roc_auc_score(y_true, probs)
        plt.plot(fpr, tpr, label=f"{name} (AUC={auc:.3f})")

    plt.plot([0, 1], [0, 1], linestyle="--")  # 对角线
    plt.xlabel("FPR")
    plt.ylabel("TPR")
    plt.title("ROC (is_fake)")
    plt.legend(loc="lower right")
    plt.tight_layout()
    plt.savefig(out_png, dpi=160)
    plt.close()


def by_combo_report(y_true, y_pred, combos, out_txt):
    """按组合类型统计准确率"""
    lines = ["Per-combo accuracy (Fusion model, test set):"]

    for c in COMBOS:
        idx = (combos == c)
        if idx.sum() == 0:
            continue
        acc = accuracy_score(y_true[idx], y_pred[idx])
        lines.append(f"  {c:>22s}: n={idx.sum():4d}, acc={acc:.4f}")

    Path(out_txt).write_text("\n".join(lines), encoding="utf-8")
    print("\n".join(lines))


def train_eval(work_dir: str, feat_npz: str, test_size=0.2, seed=42):
    """
    训练和评估分类器

    Args:
        work_dir: 工作目录
        feat_npz: 特征文件路径
        test_size: 测试集比例
        seed: 随机种子
    """
    # 加载特征数据
    d = np.load(feat_npz, allow_pickle=True)
    Xv, Xa = d["Xv"], d["Xa"]
    Y, ids, combos = d["y_isfake"], d["ids"], d["combos"]
    Xf = np.concatenate([Xv, Xa], axis=1)  # 早期融合：特征拼接

    # 划分训练测试集
    idx = np.arange(len(Y))
    train_idx, test_idx = # 划分训练测试集

    Xv_tr, Xv_te = Xv[train_idx], Xv[test_idx]
    Xa_tr, Xa_te = Xa[train_idx], Xa[test_idx]
    Xf_tr, Xf_te = Xf[train_idx], Xf[test_idx]
    y_tr, y_te = Y[train_idx], Y[test_idx]
    cmb_te = combos[test_idx]

    # 训练三个模型：视频、音频、融合
    m_v = make_lr();
    m_v.fit(Xv_tr, y_tr)
    m_a = make_lr_svm();  #实现svm训练音频分类
    m_a.fit(Xa_tr, y_tr)
    m_f = make_lr();
    m_f.fit(Xf_tr, y_tr)

    # 预测概率
    pv = m_v.predict_proba(Xv_te)[:, 1]  # 视频模型概率
    pa = m_a.predict_proba(Xa_te)[:, 1]  # 音频模型概率
    pf = m_f.predict_proba(Xf_te)[:, 1]  # 融合模型概率

    # 二分类预测
    ypv = (pv >= 0.5).astype(int)
    ypa = (pa >= 0.5).astype(int)
    ypf = (pf >= 0.5).astype(int)

    # 生成分类报告
    rpt = []
    rpt.append("== Video only ==")
    rpt.append(classification_report(y_te, ypv, digits=4))
    rpt.append(f"AUC: {roc_auc_score(y_te, pv):.4f}\n")

    rpt.append("== Audio only ==")
    rpt.append(classification_report(y_te, ypa, digits=4))
    rpt.append(f"AUC: {roc_auc_score(y_te, pa):.4f}\n")

    rpt.append("== Early Fusion (concat) ==")
    rpt.append(classification_report(y_te, ypf, digits=4))
    rpt.append(f"AUC: {roc_auc_score(y_te, pf):.4f}\n")

    # 保存结果
    out_dir = Path(work_dir, "results")
    ensure_dir(out_dir)
    Path(out_dir, "report.txt").write_text("\n".join(rpt), encoding="utf-8")
    print("\n".join(rpt))

    # 绘制ROC曲线
    plot_roc(y_te, [pv, pa, pf], ["Video", "Audio", "Fusion"], str(Path(out_dir, "roc.png")))

    # 按组合类型分析
    by_combo_report(y_te, ypf, cmb_te, Path(out_dir, "by_combo.txt"))

    # 保存混淆矩阵
    cm = confusion_matrix(y_te, ypf)
    np.save(Path(out_dir, "confusion_matrix.npy"), cm)

    # 保存模型
    joblib.dump(m_v, Path(out_dir, "model_video.joblib"))
    joblib.dump(m_a, Path(out_dir, "model_audio.joblib"))
    joblib.dump(m_f, Path(out_dir, "model_fusion.joblib"))
    print(f"[OK] Results -> {out_dir}")


# ----------------- 一键入口 -----------------
def train():
    """主训练函数：完整的训练流程"""
    set_seed(DEFAULT_SEED)
    print("==== Multimodal Deepfake Detection (Audio+Video) ====")
    print(f"[Default] root_dir={DEFAULT_ROOT_DIR}")
    print(f"[Default] work_dir={DEFAULT_WORK_DIR}")
    print(f"[Default] sample_per_combo={DEFAULT_SAMPLE_PER_COMBO}, num_frames={DEFAULT_NUM_FRAMES}, "
          f"sr={DEFAULT_SR}, test_size={DEFAULT_TEST_SIZE}, seed={DEFAULT_SEED}")

    # 1. 数据采样
    samples = sample_small(DEFAULT_ROOT_DIR, DEFAULT_SAMPLE_PER_COMBO, seed=DEFAULT_SEED)

    # 2. 数据预处理（抽帧+抽音）
    prepare_work(samples, DEFAULT_WORK_DIR, num_frames=DEFAULT_NUM_FRAMES, sr=DEFAULT_SR)

    # 3. 特征提取
    feat_npz = featurize(DEFAULT_WORK_DIR, out_name="features")

    # 4. 训练与评估
    train_eval(DEFAULT_WORK_DIR, feat_npz, test_size=DEFAULT_TEST_SIZE, seed=DEFAULT_SEED)


if __name__ == "__main__":
    train()  # 启动训练

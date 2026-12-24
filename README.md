# OUC CS 课程资料

中国海洋大学计算机相关课程的个人学习记录，按学期整理。包含课堂笔记、实验代码与报告、复习资料和部分往年试题。

## 按学期浏览

学期 | 课程与资料 | 文件数
--- | --- | ---:
[大一上](./大一上) | [C 语言](./大一上/c语言) · [大英三](./大一上/大英三) · [期末复习](./大一上/期末复习) · [计算机导论实验](./大一上/计算机导论实验) | 355
[大一下](./大一下) | [C++](./大一下/c%2B%2B) · [大一下期末复习](./大一下/大一下期末复习) · [大学物理 Ⅲ](./大一下/大物3) · [大学物理实验](./大一下/大物实验) · [大英四](./大一下/大英四) · [高等数学（下）](./大一下/数1下期末) · [离散数学（上）](./大一下/离散上) | 447
[大二上](./大二上) | [信息安全数学基础](./大二上/信息安全数学基础) · [.NET 信息系统开发](./大二上/信息系统开发（.NET）) · [概率统计](./大二上/概率统计) · [离散数学](./大二上/离散数学) · [线性代数](./大二上/线代复习) · [网络攻防先导实践](./大二上/网络攻防先导实践) · [计算机系统基础](./大二上/计算机系统基础) | 705
[大二下](./大二下) | [多媒体分析与数字取证（MMADF）](./大二下/MMADF) · [习概](./大二下/习概) · [人工神经网络和深度学习基础](./大二下/人工神经网络和深度学习基础) · [信息论](./大二下/信息论) · [Git 笔记](./大二下/实习任务) · [数据结构](./大二下/数据结构) · [现代密码学](./大二下/现代密码学) · [跨文化理解与沟通](./大二下/跨文化理解与沟通) | 607
[大二小学期](./大二小学期) | [CSP 认证](./大二小学期/CSP认证) · [BFS](./大二小学期/BFS专题.md) · [DFS](./大二小学期/dfs.md) · [KMP](./大二小学期/KMP匹配.md) · [背包问题](./大二小学期/背包问题.md) | 62
[大三上](./大三上) | [计算机图形学](./大三上/Computer_Graphic) · [计算机网络](./大三上/Computer_Network) · [数据库系统](./大三上/Database_System) · [网络空间安全导论](./大三上/Intro_IS) · [操作系统](./大三上/Operating_System) · [信息内容安全](./大三上/信息内容安全) · [大学物理 Ⅲ（下）](./大三上/大学物理3%20下) · [学术英语读写](./大三上/学术英语读写) · [毛概](./大三上/毛概) | 827
[大三下](./大三下) | [系统安全导论](./大三下/系统安全导论) · [编译原理](./大三下/编译原理) · [植物与文化论文](./大三下/23020007009-陈中浩-植物与文化论文.pdf) | 69

其他资料包括[PPT 模板](./PPT模板)、[CNN-LSTM 论文](./CNN-LSTM.pdf)、[综合实验报告](./23020007009-陈中浩-综合实验.pdf)。

## 实验索引

**多媒体分析与数字取证**　[实验 1](./大二下/MMADF/实验1) · [实验 2](./大二下/MMADF/exp2) · [实验 3](./大二下/MMADF/实验3) · [实验 4](./大二下/MMADF/实验4) · [实验 5](./大二下/MMADF/实验5) · [实验 6](./大二下/MMADF/实验6) · [实验 7](./大二下/MMADF/实验7) · [实验 8](./大二下/MMADF/实验8) · [期末项目](./大二下/MMADF/MMADF_Final)

实验 4 收录课件与示例代码。实验 7 和 8 的原始示例单独放在各自的“原始示例”目录。期末项目的提交版和实验代码分别保留。

**信息内容安全**　[花卉识别](./大三上/信息内容安全/实验1) · [代码图实验报告与图表](./大三上/信息内容安全/code_analysis) · [三维生成](./大三上/信息内容安全/3D-gen) · [OpenLRM](./大三上/信息内容安全/OpenLRM) · [期末复习](./大三上/信息内容安全/期末复习)

第 4 章《主流生成模型与扩展机制》课件分为 [第 1 至 54 页](./大三上/信息内容安全/期末复习/第4章%20主流生成模型与扩展机制%20PPT（第001–054页）.pdf) 和 [第 55 至 107 页](./大三上/信息内容安全/期末复习/第4章%20主流生成模型与扩展机制%20PPT（第055–107页）.pdf)。

## 数据集与实验环境

仓库不提供数据集或训练权重。需要预训练模型的项目，请按项目说明准备权重或自行训练。Git 无法跟踪空目录，数据目录用零字节的 `.gitkeep` 占位。原来与源码混放的数据已移除，保留同目录中的程序和报告。部分实验另设了 `data/` 目录，运行前请根据代码实际读取的路径放置数据或调整配置。

课程 | 需要自行准备的数据 | 目录入口
--- | --- | ---
人工神经网络和深度学习基础 | KDD Cup 99、时间序列样本 | [KDD](./大二下/人工神经网络和深度学习基础/结课论文/data) · [时间序列](./大二下/人工神经网络和深度学习基础/结课论文/vae-anomaly-detection-for-timeseries/data)
人工神经网络和深度学习基础 | Wine Quality、Iris、流量数据 | [Wine Quality](./大二下/人工神经网络和深度学习基础/SOM/wine/wine%2Bquality) · [Iris](./大二下/人工神经网络和深度学习基础/SOM/鸢尾花/iris) · [流量数据](./大二下/人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码%2B数据集%2B模型%2B报告/data)
信息论 | MNIST 及其不同格式 | [MNIST](./大二下/信息论/EIT/experiment/dataset/mnist) · [实验二](./大二下/信息论/EIT/experiment/实验二/data) · [实验五](./大二下/信息论/EIT/experiment5/data) · [MAT 文件](./大二下/信息论/EIT/mat格式的MNIST数据)
信息论 | 脑部影像、CIC、NSL-KDD | [影像](./大二下/信息论/archive) · [CIC](./大二下/信息论/BNN/data) · [NSL-KDD](./大二下/信息论/期末论文/NSL_KDD-master)
多媒体分析与数字取证 | RelGAN、StyleGAN2 与图像实验样本 | [实验一](./大二下/MMADF/实验1/exp1/experiment1) · [实验五](./大二下/MMADF/实验5/data) · [实验六](./大二下/MMADF/实验6/data)
多媒体分析与数字取证 | 音频、视频与模型溯源样本 | [音频](./大二下/MMADF/实验3/audios) · [视频](./大二下/MMADF/实验4/dataset) · [模型版权保护](./大二下/MMADF/实验7/data) · [模型溯源](./大二下/MMADF/实验8/datasets) · [期末项目](./大二下/MMADF/MMADF_Final/data)
信息内容安全 | 花卉识别、代码图与三维重建样本 | [102 Flowers](./大三上/信息内容安全/实验1/102flowers) · [代码图](./大三上/信息内容安全/code_analysis/data) · [三维重建](./大三上/信息内容安全/OpenLRM/assets/sample_input)

<details>
<summary>查看全部 56 个占位目录，含模型、数据导出和备份目录</summary>

**大一上**

- [计算机导论实验/1](./大一上/计算机导论实验/1)
- [计算机导论实验/data](./大一上/计算机导论实验/data)
- [计算机导论实验/three](./大一上/计算机导论实验/three)

**大二上**

- [离散数学/离散实验/实验2/exp2_cpp/data](./大二上/离散数学/离散实验/实验2/exp2_cpp/data)
- [网络攻防先导实践/Misc/流量分析作业/data](./大二上/网络攻防先导实践/Misc/流量分析作业/data)

**大二下**

- [MMADF/MMADF_Final/data](./大二下/MMADF/MMADF_Final/data)
- [MMADF/实验1/exp1/experiment1/CNN/Dataset/RelGAN/fake](./大二下/MMADF/实验1/exp1/experiment1/CNN/Dataset/RelGAN/fake)
- [MMADF/实验1/exp1/experiment1/CNN/Dataset/RelGAN/real](./大二下/MMADF/实验1/exp1/experiment1/CNN/Dataset/RelGAN/real)
- [MMADF/实验1/exp1/experiment1/CNN/Dataset/StyleGAN2/fake](./大二下/MMADF/实验1/exp1/experiment1/CNN/Dataset/StyleGAN2/fake)
- [MMADF/实验1/exp1/experiment1/CNN/Dataset/StyleGAN2/real](./大二下/MMADF/实验1/exp1/experiment1/CNN/Dataset/StyleGAN2/real)
- [MMADF/实验1/exp1/experiment1/RelGAN/fake](./大二下/MMADF/实验1/exp1/experiment1/RelGAN/fake)
- [MMADF/实验1/exp1/experiment1/RelGAN/real](./大二下/MMADF/实验1/exp1/experiment1/RelGAN/real)
- [MMADF/实验1/exp1/experiment1/StyleGAN2/fake](./大二下/MMADF/实验1/exp1/experiment1/StyleGAN2/fake)
- [MMADF/实验1/exp1/experiment1/StyleGAN2/real](./大二下/MMADF/实验1/exp1/experiment1/StyleGAN2/real)
- [MMADF/实验3/audios/fake](./大二下/MMADF/实验3/audios/fake)
- [MMADF/实验3/audios/real](./大二下/MMADF/实验3/audios/real)
- [MMADF/实验4/dataset](./大二下/MMADF/实验4/dataset)
- [MMADF/实验5/data](./大二下/MMADF/实验5/data)
- [MMADF/实验6/data](./大二下/MMADF/实验6/data)
- [MMADF/实验6/实验6/data](./大二下/MMADF/实验6/实验6/data)
- [MMADF/实验6/实验6/output_image](./大二下/MMADF/实验6/实验6/output_image)
- [MMADF/实验6/实验6/output_text](./大二下/MMADF/实验6/实验6/output_text)
- [MMADF/实验7/data](./大二下/MMADF/实验7/data)
- [MMADF/实验8/datasets](./大二下/MMADF/实验8/datasets)
- [人工神经网络和深度学习基础/SOM/wine/wine+quality](./大二下/人工神经网络和深度学习基础/SOM/wine/wine%2Bquality)
- [人工神经网络和深度学习基础/SOM/鸢尾花](./大二下/人工神经网络和深度学习基础/SOM/鸢尾花)
- [人工神经网络和深度学习基础/SOM/鸢尾花/iris](./大二下/人工神经网络和深度学习基础/SOM/鸢尾花/iris)
- [人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码+数据集+模型+报告/data](./大二下/人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码%2B数据集%2B模型%2B报告/data)
- [人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码+数据集+模型+报告/model/1600693479](./大二下/人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码%2B数据集%2B模型%2B报告/model/1600693479)
- [人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码+数据集+模型+报告/params](./大二下/人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码%2B数据集%2B模型%2B报告/params)
- [人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码+数据集+模型+报告/prediction](./大二下/人工神经网络和深度学习基础/基于CNN和LSTM的流量分析识别系统设计与实现源码%2B数据集%2B模型%2B报告/prediction)
- [人工神经网络和深度学习基础/结课论文/data](./大二下/人工神经网络和深度学习基础/结课论文/data)
- [人工神经网络和深度学习基础/结课论文/vae-anomaly-detection-for-timeseries/data](./大二下/人工神经网络和深度学习基础/结课论文/vae-anomaly-detection-for-timeseries/data)
- [信息论/23020007009-陈中浩-实验三/data](./大二下/信息论/23020007009-陈中浩-实验三/data)
- [信息论/23020007009-陈中浩-实验五(二)/23020007009-陈中浩-实验五/data/MNIST/raw](./大二下/信息论/23020007009-陈中浩-实验五%28二%29/23020007009-陈中浩-实验五/data/MNIST/raw)
- [信息论/archive](./大二下/信息论/archive)
- [信息论/archive/Brain Tumor/Brain Tumor](./大二下/信息论/archive/Brain%20Tumor/Brain%20Tumor)
- [信息论/BNN/data](./大二下/信息论/BNN/data)
- [信息论/EIT/experiment/dataset/mnist/MNIST/raw](./大二下/信息论/EIT/experiment/dataset/mnist/MNIST/raw)
- [信息论/EIT/experiment/实验二/data](./大二下/信息论/EIT/experiment/实验二/data)
- [信息论/EIT/experiment/实验二/data/MNIST/raw](./大二下/信息论/EIT/experiment/实验二/data/MNIST/raw)
- [信息论/EIT/experiment/实验二/mnist](./大二下/信息论/EIT/experiment/实验二/mnist)
- [信息论/EIT/experiment5/data](./大二下/信息论/EIT/experiment5/data)
- [信息论/EIT/experiment5/data/MNIST/raw](./大二下/信息论/EIT/experiment5/data/MNIST/raw)
- [信息论/EIT/mat格式的MNIST数据](./大二下/信息论/EIT/mat格式的MNIST数据)
- [信息论/期末论文/NSL_KDD-master](./大二下/信息论/期末论文/NSL_KDD-master)
- [信息论/期末论文/NSL_KDD-master/Original NSL KDD Zip](./大二下/信息论/期末论文/NSL_KDD-master/Original%20NSL%20KDD%20Zip)

**大三上**

- [Computer_Network/实验/exp/TCP_code/data](./大三上/Computer_Network/实验/exp/TCP_code/data)
- [Computer_Network/实验/TCP_code/data](./大三上/Computer_Network/实验/TCP_code/data)
- [Database_System/experiment/exp2/23020007009-陈中浩-实验二/数据库导出内容](./大三上/Database_System/experiment/exp2/23020007009-陈中浩-实验二/数据库导出内容)
- [Database_System/experiment/exp2/数据库导出内容](./大三上/Database_System/experiment/exp2/数据库导出内容)
- [Database_System/experiment/exp8/23020007009-陈中浩-实验8/backup](./大三上/Database_System/experiment/exp8/23020007009-陈中浩-实验8/backup)
- [Database_System/experiment/exp8/backup](./大三上/Database_System/experiment/exp8/backup)
- [信息内容安全/code_analysis/data](./大三上/信息内容安全/code_analysis/data)
- [信息内容安全/OpenLRM/assets/sample_input](./大三上/信息内容安全/OpenLRM/assets/sample_input)
- [信息内容安全/实验1/102flowers](./大三上/信息内容安全/实验1/102flowers)

</details>

实验依赖、数据库和本地路径需要自行配置。部分数据库连接字符串使用 `REPLACE_LOCALLY` 占位。实验代码保留课程期间的写法，未逐个验证当前环境的兼容性。

## 使用说明

- 课件、试题和参考资料的权利归原作者或相关权利人所有。请遵守课程要求和学术诚信规范，独立完成作业。
- 本仓库为个人整理，课程安排、考试范围与提交要求以当学期教学通知为准。
- 已省略整本教材、个人证明、原始数据集、虚拟环境与大部分编译缓存。如发现需更正或移除的内容，请通过 [Issues](https://github.com/Pocon041/OUC_CS/issues) 提供文件路径，避免在公开留言中粘贴个人信息。

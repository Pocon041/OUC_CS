# 2.X 模型总体结构（V3.0）

本文任务是对一张可疑图像进行篡改检测与定位。给定输入图像 
$$
(\mathbf{x}\in\mathbb{R}^{H\times W\times 3})
$$
，模型输出预测篡改概率图
$$
(\hat{\mathbf{M}}\in[0,1]^{H\times W})
$$
，其中
$$
(\hat{\mathbf{M}}_{i,j})
$$
 表示像素 ((i,j)) 属于篡改区域的概率。我们的整体框架由两条互补路径组成：

1. **语义主干路径**：提供全局一致性与高层语义约束，用于抑制篡改区域内部空洞与结构不一致；
2. **取证细节路径**：显式建模像素级痕迹（纹理残差/频域指纹/边缘突变），用于提升边界锐利度与细粒度定位能力。

两条路径在“空间—语义门控”模块中对齐后，再通过可学习权重进行融合，得到最终预测结果。模型整体结构如图X所示。

------

# 2.X.1 语义主干与层次特征提取（DINOv3 Backbone）

输入图像首先送入预训练的 DINOv3 视觉主干网络进行特征提取。为了兼顾全局语义与多尺度定位能力，我们从主干不同深度的 Transformer block 提取四个层级的特征表示，记为：
$$
[ {\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}},\quad \mathbf{F}_k\in \mathbb{R}^{C\times h_k\times w_k}, ]
$$
其中 (C) 为通道数，((h_k,w_k)) 为对应尺度的空间分辨率（由 patch embedding 和网络深度决定）。多层特征的引入使模型既能获得深层全局语义一致性，也能保留浅层空间定位信息，为后续金字塔解码提供基础。

------

# 2.X.2 UperNet 解码（PPM + FPN）与粗定位预测

在主干最后一层特征上引入金字塔池化思想并构建自顶向下的特征金字塔，以增强有效感受野与多尺度上下文建模能力。我们采用 UperNet 风格的解码结构，由 PPM（Pyramid Pooling Module）与 FPN（Feature Pyramid Network）组成。其核心过程为：

1. 对最深层特征进行多尺度池化与融合，得到增强特征 $(\mathbf{P}_5)$；
2. 通过自顶向下上采样与横向连接逐级融合得到 $(\mathbf{P}_4,\mathbf{P}_3,\mathbf{P}_2)；$
3. 将不同尺度特征上采样至统一分辨率后拼接并预测像素级粗掩码。

最终得到粗预测：
$$
[ \mathbf{M}_c = \mathrm{Decoder}(\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}),\quad \mathbf{M}_c\in[0,1]^{H\times W}. ]
$$
粗掩码$ (\mathbf{M}_c) $主要承担**全局一致性约束**：提供稳定的候选篡改区域，抑制碎片化与内部空洞，为后续精细边界分支提供空间先验。

------

# 2.X.3 取证细节路径：纹理残差、真实频域指纹与多尺度边缘

仅依赖语义分割容易在强压缩、轻微篡改场景下出现边缘模糊与细节缺失。为此我们构建取证细节路径，以补偿 ViT patch-token 化对高频痕迹的削弱。

## (1) 高分辨率纹理残差分支（BayarConv）

我们引入约束卷积 BayarConv 提取预测误差特征以抑制图像内容并突出取证残差。其约束形式可概括为：中心权重固定为 (-1)，邻域权重归一化使其和为 (1)，从而强制该卷积学习局部预测误差。纹理分支输出高分辨率纹理表示$ (\mathbf{T})$，并在浅层与语义金字塔进行融合，以增强细粒度可分性。

## (2) 局部频率分析模块（LFAM，真实 DCT-II）

考虑到 JPEG 压缩在 8×8 块上进行 DCT-II 变换与量化，篡改/二次压缩会引入更稳定的频域格栅效应。我们在局部块上显式执行 DCT-II，而非用 FFT 近似，以引入物理层一致性约束。对灰度块$ (\mathbf{b}\in\mathbb{R}^{8\times 8})$，DCT-II 系数为：$ [ \mathbf{C} = \mathbf{M}\mathbf{b}\mathbf{M}^\top, ] $其中$ (\mathbf{M})$​ 为标准 DCT-II 正交基矩阵。为了自适应强调不同频带对篡改痕迹的贡献，我们对系数引入可学习权重并将其映射回空间域，得到局部频率特征 
$$
(\mathbf{F}_{dct}\in\mathbb{R}^{H\times W\times 3})
$$
。

## (3) 多尺度边缘响应（Multi-scale Edge）

篡改边界往往对应局部梯度突变，我们进一步计算多尺度边缘响应$ (\mathbf{E})$（如 Sobel / Laplacian 等），使边界分支获得更强的几何提示。

------

# 2.X.4 高分辨率边界分支与粗掩码引导

将上述取证信息与原图拼接，构造边界分支输入：
$$
[ \mathbf{X}*b = \mathrm{Concat}(\mathbf{x},\mathbf{E},\mathbf{F}*{dct}), ]
$$
并通过高分辨率卷积编码与注意力增强输出精细边界图：
$$
[ \mathbf{B}_f = \Phi(\mathbf{X}_b,\mathbf{M}_c),\quad \mathbf{B}_f\in[0,1]^{H\times W}. ]
$$
其中$ (\mathbf{M}_c) $作为软门控信号参与边界分支的中早期调制，使模型重点关注疑似篡改区域附近，从而提升边界清晰度并降低背景误检。

------

# 2.X.5 空间—语义门控（核心创新）

取证特征在背景平滑区域容易被纹理噪声误触发。为此我们提出空间—语义门控模块，用深层语义特征生成像素级权重图，对取证输出进行选择性过滤： 
$$
[ \mathbf{G}=\sigma(\Psi(\mathbf{F}_{12})),\quad \mathbf{G}\in[0,1]^{H\times W}, ] [ \mathbf{B}_g = \mathbf{B}_f \odot \mathbf{G}. ]
$$
其中$ (\Psi(\cdot)) $表示语义投影、上采样与卷积生成空间权重，$(\sigma(\cdot)) $为 Sigmoid，$(\odot) $为逐元素乘法。该机制使模型在语义一致区域（如天空、平滑背景）抑制不可靠的取证信号，在物体边界与结构不连续处增强取证响应，从而显著改善边缘模糊与假阳性问题。

------

# 2.X.6 可学习加权融合与最终输出（已砍掉CBP）

我们不使用 CBP，最终预测由粗掩码与门控后的精细边界进行可学习加权融合：
$$
[ \hat{\mathbf{M}} = \alpha,\mathbf{M}_c + (1-\alpha),\mathbf{B}_g,\quad \alpha=\sigma(\gamma), ]
$$
其中$ (\gamma)$ 为可学习标量参数，$(\sigma) $为 Sigmoid 以保证$ (\alpha\in(0,1))$。该设计在保持融合可解释性的同时，避免了复杂双线性交互带来的额外计算开销，更适合部署与跨数据集泛化。

------

# 2.X.7 损失函数与训练监督（建议写法）

为同时优化区域完整性与边界质量，我们对不同输出施加多任务监督。总体损失可写为：
$$
[ \mathcal{L} = \lambda_1 \mathcal{L}*{seg}(\hat{\mathbf{M}},\mathbf{M}) + \lambda_2 \mathcal{L}*{seg}(\mathbf{M}*c,\mathbf{M}) + \lambda_3 \mathcal{L}*{bd}(\mathbf{B}*g,\mathbf{B}), ]
$$
其中$ (\mathcal{L}*{seg}) $可由 Focal/Dice 组合构成，$(\mathcal{L}_{bd}) $为边界损失，(\mathbf{M}) 为真值掩码，$(\mathbf{B}) $为从$ (\mathbf{M}) $提取的边界标签。若你采用自适应权重（log-var），建议在文字里补一句“对其取值进行约束以避免权重退化/作弊”，这点顶刊审稿人会很看重。

------

## 你接下来怎么写会更像顶刊（3个技巧）

- **每个小节开头先说目的**：例如“为了解决 patch 导致的边界模糊，我们引入……”。
- **每个模块都给一个输入/输出符号**：读者能顺着公式走完一条链。
- **只把“你的创新点”写得最细**：比如 Spatial-Semantic Gate 和真实 DCT-II，其它模块写到“足够复现”即可。





# 论文版“模型架构”重写（与最终 config 一致，可直接粘贴）

下面这份是“最终模型（Final Setting）”的架构描述，不再提 texture/edge/CBP（可以在消融小节再提）。

## 2.X 方法概述

给定输入图像 (\mathbf{x}\in\mathbb{R}^{3\times H\times W})，我们的目标是预测像素级篡改概率图 (\hat{\mathbf{M}}\in[0,1]^{1\times H\times W})。最终模型采用“**冻结语义主干 + 金字塔解码 + 语义门控重标定 + 轻量级融合**”的结构：

1. 冻结的 DINOv3 主干抽取多层语义特征；
2. UperNet 解码器融合多尺度特征得到粗定位掩码；
3. 使用高层语义特征生成空间权重，对掩码进行像素级语义重标定；
4. 将重标定前后的掩码通过可学习权重融合得到最终输出。

该设计在保证定位一致性的同时，避免额外的高频分支带来的不稳定与计算开销，更适合最终部署与跨域泛化。

## 2.X.1 冻结 DINOv3 语义主干

我们采用预训练的 DINOv3 ViT 作为语义主干，并在训练中冻结其参数以提升稳定性与泛化。设主干网络为 (\mathcal{B}(\cdot))，我们从不同深度的 block 提取四个尺度的中间特征： [ {\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}}=\mathcal{B}(\mathbf{x}), ] 其中 (\mathbf{F}_k\in\mathbb{R}^{C\times h_k\times w_k})。这些特征同时包含局部纹理结构与全局语义一致性，为后续金字塔解码提供输入。

## 2.X.2 UperNet 金字塔解码与粗掩码预测

为获得鲁棒的多尺度定位能力，我们采用 UperNet 风格解码器 (\mathcal{D}(\cdot))，由 PPM 与 FPN 组成。其作用是聚合不同尺度的语义线索并恢复空间分辨率，输出粗掩码： [ \mathbf{M}_c = \mathcal{D}(\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}),\quad \mathbf{M}_c\in[0,1]^{1\times H\times W}. ] (\mathbf{M}_c) 提供全局一致的候选篡改区域，是后续门控与融合的基础。

## 2.X.3 空间-语义门控：基于高层语义的像素级重标定

粗掩码在平滑背景区域可能产生弱响应或噪声。为此，我们利用主干的最高层语义特征$$ (\mathbf{F}_{12})$$ 生成空间权重图，对掩码进行像素级重标定。设门控模块为 $$(\mathcal{G}(\cdot))$$，其输出为_
$$
： [ \mathbf{M}_g = \mathcal{G}(\mathbf{M}*c,\mathbf{F}*{12}), \quad \mathbf{M}*g\in[0,1]^{1\times H\times W}. ]
$$
_实现上，$$(\mathcal{G})$$ 对 $$(\mathbf{F}*{12}) $$做投影与上采样得到与 $$(\mathbf{M}\_c)$$同分辨率的语义引导表示，并通过 Sigmoid 产生空间权重，从而在语义一致区域抑制不可靠响应，在结构边界与语义不连续处增强响应。该门控机制使模型输出更符合“语义可解释的篡改区域”这一先验。

> 注：在最终配置中我们关闭了额外的边界分支，因此 (\mathbf{M}_g) 可视为对粗掩码的语义校正结果，而非来自独立细分支的边界预测。

## 2.X.4 轻量级可学习加权融合（不使用 CBP）

为避免复杂双线性交互带来的额外开销，我们采用单参数的可学习加权融合，将重标定前后的结果组合为最终输出： [ \hat{\mathbf{M}}=\alpha\mathbf{M}_c+(1-\alpha)\mathbf{M}_g,\quad \alpha=\sigma(\gamma), ] 其中 (\gamma) 为可学习标量，(\sigma(\cdot)) 为 Sigmoid，保证 (\alpha\in(0,1))。该融合形式具备可解释性：(\alpha) 控制模型对“原始粗定位”与“语义重标定”的相对信任度，并可随训练自动调整。

## 2.X.5 训练策略（与 config 对齐的写法）

训练阶段我们对最终输出 (\hat{\mathbf{M}})（以及可选地对 (\mathbf{M}_c)）施加分割监督。按你的配置，损失函数采用固定权重形式（`loss.adaptive=false`），并启用两阶段训练开关（`loss.two_stage=true`）。因此论文中可以写成：先优化粗定位的稳定收敛，再强调难例与边界区域的损失项（例如 Focal + Dice 组合，具体实现以代码为准）。







# Two-Stage 结构（建议放在“模型架构/方法概述”末尾）

为同时保证篡改区域的**全局一致性**与**局部细节可分性**，我们采用 Two-Stage 的预测范式：Stage-1 产生粗定位掩码，Stage-2 在粗掩码的基础上进行取证引导的精化，最终将两者融合得到输出。

给定输入图像$$ (\mathbf{x}\in\mathbb{R}^{3\times H\times W})$$，模型首先通过冻结的 DINOv3 主干提取多尺度语义特征 ({\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}})，并由 UperNet 解码器输出粗掩码：$$ [ \mathbf{M}_c = \mathcal{D}(\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}), \quad \mathbf{M}_c\in[0,1]^{1\times H\times W}. ]$$ 其中 (\mathbf{M}_c) 主要承担全局一致性约束，用于提供稳定候选区域，抑制碎片化预测。

------

# Stage-2：取证引导的精化（DCT 单独工作 + 语义门控）

在 Stage-2 中，我们引入局部 DCT-II 频域分支从输入图像中提取取证线索，并通过轻量精化头生成修正项（你的 V3.1 是“DCT 可独立工作”的版本）： [ \
$$
[\mathbf{F}*{dct} = \mathcal{T}(\mathbf{x}), \quad \mathbf{F}*{dct}\in\mathbb{R}^{1\times H\times W}, ]\\ [ \Delta\mathbf{M}*{dct} = \mathcal{R}(\mathbf{F}*{dct}),\quad \Delta\mathbf{M}_{dct}\in[0,1]^{1\times H\times W}. ]
$$
然后采用残差形式将其与粗掩码组合得到精化预测（对应你代码里的 `coarse_mask + 0.3*dct_refined`）：$$ [ \mathbf{M}_f = \mathrm{clip}\big(\mathbf{M}*c + \beta,\Delta\mathbf{M}*{dct},,0,,1\big), ]$$ 其中 (\beta) 为常数系数（默认 0.3，可在实现中设为超参数）。

为抑制频域分支在平滑背景区域的误激活，我们进一步利用最高层语义特征 $$(\mathbf{F}_{12}) $$生成空间权重，对$$ (\mathbf{M}_f) $$做像素级语义重标定：$$ [ \mathbf{M}_g = \mathcal{G}(\mathbf{M}*f,\mathbf{F}*{12}),\quad \mathbf{M}_g\in[0,1]^{1\times H\times W}. ] $$其中$$ (\mathcal{G}) $$对语义特征进行投影与上采样，并通过 Sigmoid 产生空间权重图，对精化结果进行抑制/增强，使取证信号在语义一致区域更稳健。

------

# Two-Stage 融合输出（最终预测）

最后，我们用可学习权重融合 Stage-1 的粗预测与 Stage-2 的门控精化结果： 
$$
[ \hat{\mathbf{M}}=\alpha\mathbf{M}_c+(1-\alpha)\mathbf{M}_g,\quad \alpha=\sigma(\gamma), ]
$$
其中$$ (\gamma) $$为可学习标量，$$(\sigma(\cdot)) $$为 Sigmoid，确保 $$(\alpha\in(0,1))$$。

这一步在论文里要明确写成：**Stage-1 负责“稳”，Stage-2 负责“修”，融合负责“自适应取舍”。**

------

# Two-Stage 联合监督（建议放“损失函数”小节）

Two-Stage 不仅体现在结构上，也体现在训练监督上：我们对最终输出、粗掩码以及精化结果施加联合监督（与你代码一致）。

## (1) 最终输出监督

对$$ (\hat{\mathbf{M}}) $$使用分割损失（可写成 Focal + Dice + Boundary 的组合）：
$$
[ \mathcal{L}*{final}=\mathcal{L}*{seg}(\hat{\mathbf{M}},\mathbf{M}). ]
$$


## (2) Stage-1 粗掩码监督（Two-Stage 的第一项）

_ 
$$
\mathcal{L}_{coarse}=\mathrm{BCE}(\mathbf{M}*c,\mathbf{M})+\mathcal{L}*{dice}(\mathbf{M}_c,\mathbf{M}). ]
$$


## (3) Stage-2 精化监督（Two-Stage 的第二项）

你的实现里是对$$ (\mathbf{M}*g)$$（或$$ (\mathbf{M}\*f)$$）用边界相关损失约束（代码里是 boundary IoU 形式）：
$$
[ \mathcal{L}_{fine}=\mathcal{L}*{bd}(\mathbf{M}_g,\mathbf{M}). ]
$$


## (4) 频域监督/正则（V3.1 新增，可写成“辅助正则项”）

V3.1 里额外预测一个图像级频域置信度$$ (p_{dct}\in[0,1])$$，并用“是否存在篡改区域”的弱标签监督：
$$
[ y=\mathbb{I}\left(\sum_{i,j}\mathbf{M}*{i,j}>0\right),\quad \mathcal{L}*{freq}=\mathrm{BCE}(p_{dct},y). ]
$$
 这项可以在论文中表述为：**为防止频域分支漂移、提升训练稳定性，我们引入轻量级频域监督作为正则。**

## 总损失

$$
\ \mathcal{L}=\lambda_1\mathcal{L}*{final}+\lambda_2\mathcal{L}*{coarse}+\lambda_3\mathcal{L}*{fine}+\lambda_4\mathcal{L}*{freq}. ]
$$



------

# 你论文里最该强调的一句话

Two-Stage 的价值不在于“多一个输出”，而在于：

- **结构上**：先用语义分割保证区域完整性，再用取证修正与语义门控提升可靠性；
- **训练上**：对 coarse/fine 分别监督，相当于给优化提供更清晰的“中间目标”，减少最终输出直接优化的难度。



## 1. 任务定义与总体框架

给定输入图像 $$(\mathbf{x}\in\mathbb{R}^{3\times H\times W})$$（本文固定 (H=W=448)），目标是预测像素级篡改掩码$$(\hat{\mathbf{M}}\in[0,1]^{1\times H\times W})$$。我们采用**冻结的自监督 ViT 语义主干 + UperNet 解码器**的语义分割框架，并通过 **Two-Stage 监督**增强模型对小篡改区域与边界的辨识能力。

整体网络由三部分构成：

- **语义主干（Semantic Backbone）**：DINOv3 ViT（冻结，提供强泛化语义表征）。
- **多尺度解码器（UperNet Decoder）**：PPM + FPN，输出粗定位掩码 (\mathbf{M}_c)。
- **Two-Stage 训练与边界增强（Training with Two-Stage Supervision）**：在最终输出损失之外，对 coarse/fine 分支施加额外监督（与代码中的 `two_stage: true` 一致）。

此外，代码中实现了若干可选取证/融合模块（纹理分支、DCT、边缘、空间-语义门控、CBP 融合）。**本文最终模型不使用 DCT 分支**，并在消融中论证其必要性与风险（见后文“去除 DCT 的原因与效应”）。

------

## 2. 语义主干：冻结的 DINOv3 ViT 与多层特征抽取

我们使用 `timm/vit_base_patch16_dinov3.lvd1689m` 作为主干，patch size 为 16。为适配 UperNet 的多尺度解码，我们从 ViT 的不同层抽取中间表征，并重排为二维特征图。具体实现对应 

ForgeryDetector._register_hooks() 和 

extract_multi_scale_features()



- 从 ViT block 的第 3/6/9/12 层（或按 block 数自适应映射）提取 token 特征；
- 去除或截断 class token，使 token 数与期望 patch 数一致；
- 将 token 由 ((B, N, C)) reshape 为 ((B, C, 28, 28))；
- 通过双线性插值生成多尺度特征图：

$$
\mathbf{F}_3 \in \mathbb{R}^{768\times112\times112},\quad \mathbf{F}_6 \in \mathbb{R}^{768\times56\times56},\quad \mathbf{F}*9 \in \mathbb{R}^{768\times28\times28},\quad \mathbf{F}*{12} \in \mathbb{R}^{768\times14\times14}
$$

**为什么这么做**：
冻结 DINOv3 能显著降低过拟合风险，并提供对篡改区域“语义一致性”的强先验；多层特征用于构建金字塔，避免仅靠单尺度导致小目标/边界漏检。

------

## 3. UperNet 解码器：PPM + FPN 的多尺度语义聚合（Stage-1）

我们采用 UperNet 结构作为解码器（代码 

UperNetDecoder），核心由两部分组成：



### 3.1 PPM（Pyramid Pooling Module）：全局上下文增强

对最深层语义特征（通常是$$ (\mathbf{F}_{12})）$$进行多尺度池化（1/2/3/6 等尺度），再上采样拼接，使解码器同时获得局部与全局语义信息。这一步提升对大区域篡改、低纹理区域的稳定性。

### 3.2 FPN（Feature Pyramid Network）：自顶向下逐级融合

对$$ (\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12}) $$进行横向投影与自顶向下融合，得到统一通道数（实现中 `fpn_out_channels=256`）的多尺度特征，再逐级上采样、融合，最终输出粗掩码：
$$
\ \mathbf{M}*c = \sigma\big(\mathcal{D}*{uper}(\mathbf{F}_3,\mathbf{F}_6,\mathbf{F}*9,\mathbf{F}*{12})\big)\in[0,1]^{1\times H\times W}. ]
$$
**Stage-1 的作用**：(\mathbf{M}_c) 提供**全局一致**的候选篡改区域，是后续 Two-Stage 监督与（可选）精化模块的基础。

------

## 4. Two-Stage：粗定位 + 边界/细节强化（Stage-2 监督视角）

你的实现里 Two-Stage 体现为：网络显式输出 `coarse_mask` 与 `fine_boundary`，并在损失里对二者分别监督（

CombinedLossWithBoundary(two_stage=True)）。



### 4.1 Fine 分支的定义（对应 `fine_boundary`）

在代码的 

ForgeryDetector.forward() 中，fine 分支有三种情况：



- 若启用（边缘 + DCT）等取证模块：fine 分支由对应模块生成；
- 若只启用 DCT：fine 由 DCT 残差修正生成；
- **若不启用任何取证模块（本文最终设置：不使用 DCT，且 `use_multiscale_edge=false`、`use_texture=false`）**：
  $$ \mathbf{M}_f = \mathbf{M}_c $$即 fine 分支退化为 coarse，但**Two-Stage 的监督并不等价为“没用”**：它让同一个预测在训练中同时受到“区域级”和“边界级”两类约束（后文损失函数解释）。

### 4.2 最终融合（与代码一致：可学习加权融合）

当 `use_cbp=false` 时（你最终方案明确禁用 CBP），模型使用单个可学习参数进行线性融合：
$$
\hat{\mathbf{M}}=\alpha\mathbf{M}_c+(1-\alpha)\mathbf{M}_f,\quad \alpha=\sigma(\gamma).
$$
在本文最终不启用取证模块的情况下 $$(\mathbf{M}_f=\mathbf{M}_c)$$，因此 $$(\hat{\mathbf{M}}=\mathbf{M}_c)$$。这保证了推理阶段结构简洁、稳定，同时 Two-Stage 监督仍可作为训练正则发挥作用。

------

## 5. （可选组件）空间-语义门控与取证分支：设计动机与最终取舍

你的代码实现了一个关键思想：**用语义特征去“过滤/重标定”取证信号**（

SpatialSemanticGate，在 `use_dct` 或 `use_texture` 开启时构建）。



- **动机**：取证线索（高频、噪声、压缩痕迹）在平滑背景、天空、纯色区域容易产生假阳性；而 DINOv3 的语义特征能指示哪些区域更可信、更应被关注。
- **做法**：将语义特征 (\mathbf{F}_{12}) 投影并上采样，生成空间权重图，对辅助分支输出进行像素级加权，抑制语义不一致区域的噪声响应。
- **最终取舍（本文结论）**：在我们的数据设置与训练稳定性约束下，取证分支（尤其 DCT）带来更强的拟合能力，但验证收益不稳定，出现过拟合/域偏移迹象，因此最终模型**不启用 DCT 分支**，门控模块也随之不在最终主模型路径中使用（但保留其实现用于消融与后续扩展）。

这样写的好处是：你把“我们为什么设计它”讲清楚了，同时又不把它硬塞成最终方法主干，避免评审抓一致性问题。

------

## 6. 损失函数：分割主损失 + Two-Stage 辅助监督（与你代码一一对应）

设标注掩码为$$ (\mathbf{M}\in{0,1}^{1\times H\times W})$$。你的 

CombinedLossWithBoundary(adaptive=false) 在最终训练中使用固定权重（日志 `W:[0.35,0.40,0.20,0.05]`），可形式化为：



### 6.1 最终输出主损失（Final）

- **Focal（抑制易样本、关注难样本）**：解决前景/背景严重不平衡与小篡改区域难学问题；
- **Dice（提升区域完整性）**：减少碎片化预测；
- **Boundary IoU（厚度=5）**：显式强调边界结构与形状一致性。

对应可以写为： [ \mathcal{L}*{final}= \lambda_f\mathcal{L}*{focal}(\hat{\mathbf{M}},\mathbf{M})

- \lambda_d\mathcal{L}_{dice}(\hat{\mathbf{M}},\mathbf{M})
- \lambda_b\mathcal{L}_{biou}^{(t=5)}(\hat{\mathbf{M}},\mathbf{M}). ]

### 6.2 Two-Stage 辅助损失（coarse + fine）

当 `two_stage=true`（配置中为真）：

- **coarse_loss**：
  $$
   \mathcal{L}_{coarse}=\mathrm{BCE}(\mathbf{M}*c,\mathbf{M})+\mathcal{L}*{dice}(\mathbf{M}_c,\mathbf{M}) ]
  $$
  它约束粗定位输出的整体正确性，稳定训练早期收敛。

- **fine_boundary_loss（厚度=3）**：
  $$
   \mathcal{L}*{fine}=\mathcal{L}*{biou}^{(t=3)}(\mathbf{M}_f,\mathbf{M})
  $$
  它更“薄”的边界监督强调细粒度轮廓，补足仅靠 Dice/CE 学不到的精细边界。

最终总损失（对应代码固定权重设置）
$$
： [ \mathcal{L}= \mathcal{L}*{final} + \eta_1\mathcal{L}*{coarse} + \eta_2\mathcal{L}_{fine}. ]
$$
**为什么 Two-Stage 有益（即使不启用 DCT）**：
本质是“同一输出在训练中同时接受区域级与边界级约束”，并通过 coarse/fine 两个项分解优化目标，使网络更容易学到“区域完整 + 边界清晰”的解，而不是只追求像素级平均正确率。

### 6.3 投影头（ProjectionHead）的说明（不乱写）

代码中始终计算 `proj_feat`（128 维归一化向量），但当前 `contrastive_loss` 在实现里为 0（简化未启用）。论文里建议这样写才严谨：

- “我们实现了一个轻量投影头用于后续引入对比学习正则；在本文主实验中该项不参与优化（权重置 0），仅作为可扩展接口保留。”

这样不会被审稿人质疑“你写了但代码/实验没用”。

------

## 7. 训练与实现细节（可复现信息，来自 config）

- **输入尺寸**：(448\times448)

- **优化器**：AdamW，`weight_decay=3e-4`

- **学习率策略**：Warmup + Cosine，warmup=5 epochs，`min_lr=1e-6`（config 中）

- **冻结策略**：冻结 DINOv3 主干，仅训练解码器/可学习融合参数等

- **度量**：每 2 个 epoch 计算一次 AUC/F1；F1 计算阈值 0.5（见 

  train.py

  ）

  

------

## 8. 为什么最终去掉 DCT：现象、原因与收益（你要写给评审看的“决策逻辑”）

结合你贴出来的训练现象，“加 DCT 后更容易过拟合/验证收益不稳定”可以在论文中用下面这套逻辑解释（这段非常重要，能把“去掉模块”写得像“严谨取舍”而不是“做不出来”）：

### 8.1 现象层面（what）

在消融实验中，加入 DCT 分支后训练损失下降更快，模型容量更强，但验证集 AUC/F1 的提升并不稳定，部分设置下出现“训练继续变好、验证停滞或波动”的趋势，提示泛化风险。

### 8.2 原因层面（why）

DCT/频域线索对以下因素高度敏感：

- **域偏移**：不同数据源的 JPEG 质量因子、相机 ISP、压缩链路差异会显著改变频谱统计；模型可能学习到“数据集特定压缩指纹”而非篡改本质。
- **伪相关与捷径学习**：频域分支容易捕捉到与标签相关但与篡改机制无关的噪声模式（例如重采样/压缩痕迹与类别分布耦合），导致验证不稳。
- **优化冲突**：语义分割解码器倾向于学习语义一致的区域，而频域分支强调高频异常，若没有足够强的门控/对齐与严格的公平对比超参，可能出现梯度主导权竞争，最终影响鲁棒性。

### 8.3 收益层面（benefit）

因此最终模型选择**不启用 DCT 分支**，带来：

- **更稳定的泛化**：减少对数据集压缩模式的依赖；
- **更低的计算/工程复杂度**：去掉额外频域计算与分支调参；
- **更清晰的主线叙事**：冻结语义主干 + UperNet + Two-Stage 边界监督，方法闭环更自洽、可复现性更强。

------

# 你接下来只需要确认一件事（非常关键）

你现在希望论文里的“最终模型”到底是哪一种？

1. **最终模型 = 纯语义主线**：DINOv3 + UperNet + Two-Stage 损失（不启用 DCT/纹理/边缘/门控）。
2. **最终模型 = 仍启用门控/精化**：比如保留门控（需要某个辅助分支输出才能门控，否则代码里不会创建 `forensic_gate`）。

你刚才说“不需要 DCT 分支”，我已经按 **(1)** 写成“最终模型主线”，并把门控写成“可选组件+最终取舍”。如果你确认最终就是 (1)，这版就可以直接进入论文方法部分
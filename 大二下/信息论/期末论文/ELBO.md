# 变分自编码器中的核心：ELBO的理论与应用

# 探索VAE中的ELBO：从理论到实现

# 变分推断的纽带：ELBO在VAE与扩散模型中的核心作用





## 摘要

变分自编码器（VAE）与变分扩散模型（VDM），尽管在形式差异显著，其核心优化目标均基于证据下界（ELBO）。本文推导ELBO的数学形式，揭示VAE与VDM在隐变量建模与扩散过程优化的内在一致性。基于变分推断与马尔科夫链的视角，提出一种统一的ELBO分解框架，将两类模型的关键设计映射为对ELBO不同项的具体优化策略。



## Introduction

Variational Autoencoders（VAEs）【1】 被广泛的应用于机器学习中，其能以训练所输入数据的变体形式生成新数据。在训练过程中p(x)代表我们的数据集（Data Distribution），例如图像。但问题是，我们不知道p(x)的确切形状或特性，我们只能访问一些采样。于是我们定义一个隐变量p(z)（Latent Distribution）【】，目的是为了更好认识p(x)。由于这两种分布存在于不同的空间，我们需要映射来连接它们。

![image-20250526132811203](../AppData/Roaming/Typora/typora-user-images/image-20250526132811203.png)

​							【图1】



第一个映射称为后验分布，告诉我们由特点图像生成的隐变量。

第二个映射是似然分布，给出了一个隐变量z，告诉我们从它重建图像x的概率。

我们想从后验分布中对隐变量进行采样，并重建这些隐变量返回到图像中。但问题是我们既不知道p(z)的确切形式，也不知道真正的后验分布。为了解决这个问题，我们假设隐变量实际上是标准正态分布【】，并使用高斯分布来近似后验分布。这保证了隐空间的平滑性：相近的隐空间点就能生成类似的结果。

通过上图我们可以认为，VAE的具体目标是逼近编码器p(z|x)和解码器p(x|z)这两个概率分布。考虑到两个概率分布的距离，我们首先想到KL散度【】。

但问题在于，p(x)是个常量，并且我们无法观测或计算。于是我们尝试重构p(x)，p(x)在此时也被称做证据（evidence）

我们可以将隐变量和我们观察到的数据想象为联合分布p(x,z)。我们利用生成建模的一种被称为“likelihood-based”方法【】——学习一个模型以最大化所有观察到的x的似然p(x)。有两种方法可以通过这种联合分布来重构我们观察到的数据p(x)

我们可以显式地边缘化隐变量z
$$
p(x) =\int p(x,z)dz  \tag{1}
$$
或者我们也可以使用概率链规则
$$
p(x) = \frac{p(x,z)}{p(z|x)} \tag{2}
$$
但直接计算和最大化似然p(x)是很困难地，因为我们无法观测z的分布。

所以通过上述表达式，我们推导出一个称为证据下界(ELBO)的术语作为优化目标。

## Theoretical Analysis

通过公式（1）推导
$$
\begin{eqnarray}
\log_{}{p(x)} & = & log\int p(x,z) dz\tag{3}	
\\ & = & log \int \frac{p(x,z)q_\phi (z|x)}{q_\phi(z|x)}dz\tag{4}
\\& &(期望的定义)
\\ & = & \log {\mathbb{E}_{q\phi(z|x)}[\frac{p(x,z)}{q_\phi(z|x)} ]}\tag{5}
\\&&(Jeson不等式)
\\ & \ge  & {\mathbb{E}_{q\phi(z|x)}} [\log{\frac{p(x,z)}{q_\phi(z|x)}}]\tag{6}
\end{eqnarray}
$$


这里我们可以知道证据具有一个下界。但我们不知道具体差异在哪里。这时我们可以使用公式（2）推导
$$
\begin{equation}
\begin{aligned}
\log p(\boldsymbol{x}) & =\log p(\boldsymbol{x}) \int q_\phi(\boldsymbol{z} \mid \boldsymbol{x}) d z  \\
& =\int q_\phi(\boldsymbol{z} \mid \boldsymbol{x})(\log p(\boldsymbol{x})) d z \\

& =\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}[\log p(\boldsymbol{x})] \\

& =\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z})}{p(\boldsymbol{z} \mid \boldsymbol{x})}\right] \\

& =\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z}) q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}{p(\boldsymbol{z} \mid \boldsymbol{x}) q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\right] \\

& =\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z})}{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\right]+\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}{p(\boldsymbol{z} \mid \boldsymbol{x})}\right] \\

& =\mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z})}{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\right]+D_{\mathrm{KL}}\left(q_\phi(\boldsymbol{z} \mid \boldsymbol{x}) \| p(\boldsymbol{z} \mid \boldsymbol{x})\right) \\

& \geq \mathbb{E}_{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z})}{q_\phi(\boldsymbol{z} \mid \boldsymbol{x})}\right]
\end{aligned}
\end{equation}
$$
所以我们现在知道为什么ELBO为一个下界：证据和ELBO之间的差异是严格非负的KL项，因此ELBO的值永远不会超过证据。

我们想要优化我们的变分后验qΦ(z|x)的参数以逼近真实的后验分布p(z|x)。logp(x)为常数因而ELBO和KL散度的总和为常数，使ELBO项变大等于使KL散度变小，ELBO可以作为近似学习后验分布的代理任务。

## ELBO in VAE

我们需要优化一些由Φ参数化的后验分布qΦ(z|x)，它被称为自编码器【】。为了说清楚这种联系，我们进一步剖析ELBO

#### ELBO的两个组成成分的直观解释

在这种情况下，我们学习了一个可以被视为编码器的中间瓶颈分布qΦ(z|x)。它将输入转换可能的隐变量的分布。同时，我们学习了一个确定性函数pθ(x|z)将给定的隐变量z转化为观测值x，可以将其当作解码器
$$
\begin{array}{rlr}
\mathbb{E}_{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{x}, \boldsymbol{z})}{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\right] & =\mathbb{E}_{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p_{\boldsymbol{\theta}}(\boldsymbol{x} \mid \boldsymbol{z}) p(\boldsymbol{z})}{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\right]  \\
& =\mathbb{E}_{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log p_{\boldsymbol{\theta}}(\boldsymbol{x} \mid \boldsymbol{z})\right]+\mathbb{E}_{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log \frac{p(\boldsymbol{z})}{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\right] & \\
& =\underbrace{\mathbb{E}_{q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log p_{\boldsymbol{\theta}}(\boldsymbol{x} \mid \boldsymbol{z})\right]}_{\text {reconstruction term }}-\underbrace{D_{\mathrm{KL}}\left(q_{\phi}(\boldsymbol{z} \mid \boldsymbol{x}) \| p(\boldsymbol{z})\right)}_{\text {prior matching term }} 
\end{array}
$$
我们可以得到ELBO由两项组成，每项都有明确的直观含义，并且与编码器和解码器的功能密切相关。

第一个项称为重构项，衡量解码器从我们的变分分布中重构的概率。最大化此项鼓励解码器生成与输入数据尽可能相似的重构结果，反映了VAE的自编码特性：通过潜在空间的瓶颈重现输入数据。

第二项称为先验匹配项，衡量学到的变分分布于隐变量的先验分布的相似程度。最小化第二项可以鼓励编码器真正学习一个高斯分布，而不是崩溃成一个狄拉克δ函数【】，并保持隐空间的结构化特性。

#### VAE中的分布选择与优化

VAE的一个定义特征是如何在参数Φ和θ上联合优化ELBO【】。

VAE的编码器通常选择具有对焦协方差的多元高斯进行建模【】。
$$
\begin{equation}
\begin{aligned}
q_\phi(\boldsymbol{z} \mid \boldsymbol{x}) & =\mathcal{N}\left(\boldsymbol{z} ; \boldsymbol{\mu}_\phi(\boldsymbol{x}), \boldsymbol{\sigma}_\phi^2(\boldsymbol{x}) \mathbf{I}\right) \\

\end{aligned}
\end{equation}
$$
其中，均值μ(x)和方差σ^2Φ(x)由编码器的神经网络输出。这种选择简化了计算，并允许隐变量具有连续性和概率解释。

通常先验被选择为标准的多元高斯分布，
$$
p(\boldsymbol{z})  =\mathcal{N}(\boldsymbol{z} ; \mathbf{0}, \mathbf{I})
$$
这一选择便于计算kL散度，还为隐空间提供了一个简单地、正则化的基准。

然后，ELBO的KL散度可以用解析计算，而重建项可以用蒙特卡洛【】来近似。然后，我们的目标可以改写为：
$$
\begin{equation}
\underset{\boldsymbol{\phi}, \boldsymbol{\theta}}{\arg \max } \mathbb{E}_{q_{\boldsymbol{\phi}}(\boldsymbol{z} \mid \boldsymbol{x})}\left[\log p_{\boldsymbol{\theta}}(\boldsymbol{x} \mid \boldsymbol{z})\right]-D_{\mathrm{KL}}\left(q_{\boldsymbol{\phi}}(\boldsymbol{z} \mid \boldsymbol{x}) \| p(\boldsymbol{z})\right) \approx \underset{\boldsymbol{\phi}, \boldsymbol{\theta}}{\arg \max } \sum_{l=1}^L \log p_{\boldsymbol{\theta}}\left(\boldsymbol{x} \mid \boldsymbol{z}^{(l)}\right)-D_{\mathrm{KL}}\left(q_{\boldsymbol{\phi}}(\boldsymbol{z} \mid \boldsymbol{x}) \| p(\boldsymbol{z})\right)
\end{equation}
$$

#### 重参数化技巧与训练

我们已知先验通常被选择为标准的多元高斯分布。从这个高斯分布中，我们随机采样点，并通过解码器后返回输入空间。我们可以据此计算ELBO损失并通过网络反向传播

![image-20250526135741450](../AppData/Roaming/Typora/typora-user-images/image-20250526135741450.png)

但我们无法反向传播采样操作，且该优化过程不可微。故我们使用重参数化（Reparameterization Trick）。

![image-20250526135958909](../AppData/Roaming/Typora/typora-user-images/image-20250526135958909.png)

我们引入一个通常称为ε的随机变量，它从标准正态分布采样，用于处理网络之外的随机性。![image-20250526140113532](../AppData/Roaming/Typora/typora-user-images/image-20250526140113532.png)表示逐元素相乘。这样z称为μ和σ的函数，梯度可以顺利传播到编码器参数Φ和解码器参数θ



​							【图】

​								

首先我们从标准正态分布中采样一个随机点，这是我们的变量ε。然后用近似后验分布的方差进行缩放，并按照其平均值移动它。这就好像我们直接从后验分布中抽样一样。这个过程对均值和方差是可微的，故这个技巧允许我们在整个网络中反向传播，使我们能够使用标准地基于梯度地优化技术（如Adam）端到端地训练VAE

## ELBO in HVAE

分层变分自编码器(HVAE)是VAE的推广，它扩展到隐变量上的多个层次结构。在这个公式下，隐变量本身被解释为从其他更高级别、更抽象的隐变量中生成的。

而在具有T个层次级别的HVAE中，允许每个隐变量以所有先前的隐变量为条件，在这项工作中，我们专注于一种特殊情况，我们称之为马尔可夫HVAE（MHAVE），在MHAVE，生成过程为马尔可夫链。直接和视觉上，这可以看作是简单地将VAE堆叠在一起

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250521144608139.png" alt="image-20250521144608139" style="zoom:50%;" />
$$
\begin{equation}
\begin{aligned}
& p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right)=p\left(\boldsymbol{z}_T\right) p_{\boldsymbol{\theta}}\left(\boldsymbol{x} \mid \boldsymbol{z}_1\right) \prod_{t=2}^T p_{\boldsymbol{\theta}}\left(\boldsymbol{z}_{t-1} \mid \boldsymbol{z}_t\right) \\
& q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)=q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_1 \mid \boldsymbol{x}\right) \prod_{t-2}^T q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_t \mid \boldsymbol{z}_{t-1}\right)
\end{aligned}
\end{equation}
$$
然后，我们可以把ELBO扩展为
$$
\begin{equation}
\begin{aligned}
\log p(\boldsymbol{x}) & =\log \int p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right) d \boldsymbol{z}_{1: T} & & \text { (Apply Equation 1) } \\
& =\log \int_{\boldsymbol{0}} \frac{p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right) q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}{q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)} d \boldsymbol{z}_{1: T} & & \text { (Multiply by } \left.1=\frac{q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}{q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\right) \\
& =\log \mathbb{E}_{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\left[\frac{p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right)}{q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\right] & & \text { (Definition of Expectation) } \\
& \geq \mathbb{E}_{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\left[\log \frac{p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right)}{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\right] & & \text { (Apply Jensen's Inequality) }
\end{aligned}
\end{equation}
$$
然后我们可以将我们的联合分布(23式)和后验(24式)代入等式28以产生另一种形式
$$
\begin{equation}
\mathbb{E}_{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\left[\log \frac{p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right)}{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\right]=\mathbb{E}_{q_\phi\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)}\left[\log \frac{p\left(\boldsymbol{z}_T\right) p_{\boldsymbol{\theta}}\left(\boldsymbol{x} \mid \boldsymbol{z}_1\right) \prod_{t=2}^T p_{\boldsymbol{\theta}}\left(\boldsymbol{z}_{t-1} \mid \boldsymbol{z}_t\right)}{q_\phi\left(\boldsymbol{z}_1 \mid \boldsymbol{x}\right) \prod_{t=2}^T q_\phi\left(\boldsymbol{z}_t \mid \boldsymbol{z}_{t-1}\right)}\right]
\end{equation}
$$

## ELBO in VDM

变分扩散模型的最简单方法是将其作为 具有三个关键限制的马尔可夫分层变分自编码器：

- 隐变量维度与数据维度完全相等
- 每个时间步的隐变量编码器的结构不是通过学习获得。它被定义为线性高斯模型。换句话说，它是以前一个时间步的输出为中心的高斯分布。
- 隐变量编码器的高斯参数随时间t变化，在最终时间步长T的隐变量分布是一个标准的高斯分布

![image-20250521145757374](../AppData/Roaming/Typora/typora-user-images/image-20250521145757374.png)

此外，我们保持了来自标准马尔可夫分层变分自编码的分层转换的马尔可夫性。也就是说，xt之和x(t-1)有关

让我们扩展前面假设的含义。从第一个限制开始，我们现在将真实数据样本和隐变量表示为xt，其中t=0表示真实数据样本, t属于[1,T]表示相应的隐变量，其层次结构由t索引。VDM后验和MHVAE后验相同，但现在可以重写为：

（因为我们不用去建模，每次加的是固定的高斯噪声。换任何一张图片我们都是这样去加）
$$
\begin{equation}
\begin{gathered}
q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_{1: T} \mid \boldsymbol{x}\right)=q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_1 \mid \boldsymbol{x}\right) \prod_{t=2}^T q_{\boldsymbol{\phi}}\left(\boldsymbol{z}_t \mid \boldsymbol{z}_{t-1}\right) \\
q\left(\boldsymbol{x}_{1: T} \mid \boldsymbol{x}_0\right)=\prod_{t=1}^T q\left(\boldsymbol{x}_t \mid \boldsymbol{x}_{t-1}\right)
\end{gathered}
\end{equation}
$$
其中 **I** 是单位向量。相当于从服从上述分布的高斯模型中采样

从第三个假设中，我们知道αt根据一个固定的或可学习的随时间变化的函数决定的，这样最终的隐变量p(xT)的分布是标准高斯分布。然后我们可以根据方程23的联合分布，将VDM的联合分布写为：
$$
\begin{equation}
\begin{aligned}
&\begin{aligned}
& p\left(\boldsymbol{x}, \boldsymbol{z}_{1: T}\right)=p\left(\boldsymbol{z}_T\right) p_{\boldsymbol{\theta}}\left(\boldsymbol{x} \mid \boldsymbol{z}_1\right) \prod_{t=2} p_{\boldsymbol{\theta}}\left(\boldsymbol{z}_{t-1} \mid \boldsymbol{z}_t\right) \\
& p\left(\boldsymbol{x}_{0: T}\right)=p\left(\boldsymbol{x}_T\right) \prod_{t=1}^T p_{\boldsymbol{\theta}}\left(\boldsymbol{x}_{t-1} \mid \boldsymbol{x}_t\right)
\end{aligned}\\
&\text { where, }\\
&p\left(\boldsymbol{x}_T\right)=\mathcal{N}\left(\boldsymbol{x}_T ; \mathbf{0}, \mathbf{I}\right)
\end{aligned}
\end{equation}
$$
也就是说，正向过去不需要学习，但从噪声到图像需要学习。

## Improvement

近来，一种新的ELBO形式被提出。【】其认为传统的ELBO没有明确说明数据和潜变量之间共享的信息量，并且不利于模型的灵活性和可解释性。

传统ELBO如下
$$
L(\theta; \phi) = \mathbb{E}_{q_\phi(z|x)}[\log p_\theta(x|z)] - KL(q_\phi(z|x) \| p(z))
$$
我们引入边缘分布
$$
q_\phi(z) = \frac{1}{N} \sum_{n=1}^N q_\phi(z|x_n)
$$
即数据集上所有样本的平均后验

并将KL项展开
$$
KL(q_\phi(z|x) \| p(z)) \\可以通过边缘化和互信息分解为：\\

\frac{1}{N} \sum_{n=1}^N KL(q_\phi(z|x_n) \| p(z)) = KL(q_\phi(z) \| p(z)) + I_q(x, z)
$$
再将互信息分解
$$
I_q(x, z) = \log N - \mathbb{E}_{q_\phi(z)}[H[q_\phi(n|z)]]
\\
其中  H[q_\phi(n|z)]  是条件熵。
$$
把互信息的分解带入公式（1） 得到
$$
L(\theta; \phi) = \mathbb{E}_{q_\phi(z|x)}[\log p_\theta(x|z)] - \log N + \mathbb{E}_{q_\phi(z)}[H[q_\phi(n|z)]] - KL(q_\phi(z) \| p(z))
$$
可以简写成
$$
L(\theta; \phi) = \mathbb{E}_{q_\phi(z|x)}[\log p_\theta(x|z)] - I_q(x, z) - KL(q_\phi(z) \| p(z))
$$


## info-VAE





## 引用

【1】 D. P. Kingma and M. Welling, “Auto-encoding variational bayes,” CoRR, vol. abs/1312.6114, 2014.







## 附录


























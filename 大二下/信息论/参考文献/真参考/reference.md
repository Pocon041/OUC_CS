#### Bowman S R, Vilnis L, Vinyals O, et al. Generating sentences from a continuous space[J]. arXiv preprint arXiv: 2015. 1511.06349.

变分自编码器（vae，Kingma 和 Welling，2015；Rezende 等，2014）是一种生成模型，基于标准自编码器的正则化版本。该模型对隐藏编码 z 强加了先验分布，从而强制编码具有规则几何形状，并使得可以通过祖先采样从模型中绘制适当的样本。vae 修改了自编码器架构，通过用学习后的后验识别模型 q(z|x) 替换确定性函数 enc。该模型通过基于 x 的神经网络对 z 上的近似后验分布（通常是对角高斯分布）进行参数化。直观地说，vae 学习编码不是作为单个点，而是作为潜在空间中的软椭圆区域，强制编码填充空间，而不是将训练数据作为孤立的编码进行记忆。如果 vae 通过标准自编码器的重构目标进行训练，它将学习通过使 q(z|x) 中的方差趋于零来确定性地编码其输入（Raiko 等，2015）。相反，vae 使用一个目标，该目标鼓励模型将其后验分布保持在先验 p(z) 附近，通常是标准高斯分布（均值为 0，方差为 1）。此外，这一目标是数据真实对数似然的有效下界，使得 vae 成为一种生成模型。该目标具有以下形式：

![image-20250604190824866](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604190824866.png)

这迫使模型能够从潜在空间中每一个具有合理概率的点解码出可信的句子。在下面的实验中，我们使用变分自编码器（vae）模型，使用对角高斯分布作为先验和后验分布p(z)和q(z|x)，并使用Kingma和Welling（2015）的高斯重参数化技巧。我们使用随机梯度下降训练模型，在每一步梯度更新时，我们使用来自q(z|x)的单个样本来估计重建成本，但以封闭形式计算成本函数的KL散度项，再次遵循Kingma和Welling（2015）。







#### Chérief-Abdellatif B E. Consistency of ELBO maximization for model selection[C]//Symposium on advances in approximate Bayesian inference. PMLR, 2019: 11-31.

近似贝叶斯推断是现代贝叶斯统计和机器学习的核心。尽管精确的贝叶斯推断通常难以处理，变分推断在处理大数据集和复杂概率模型时已被证明提供了一种高效的解决方案。变分贝叶斯（VB）旨在最大化一个称为边际似然下界的数值量（ELBO），从而利用优化技术比蒙特卡洛抽样方法收敛得更快。Blei等（2017）提供了关于变分推断的全面调查。尽管VB主要因其实际效率而被使用，但近年来对其理论性质关注较少。虽然Alquier等（2016）研究了用于有界损失函数的机器学习中吉布斯分布的变分近似的性质，但Alquier和Ridgway（2017）；Zhang和Gao（2017）；Wang和Blei（2018）；Bhattacharya等（2018）；Cherief-Abdellatif和Alquier（2018）将结果扩展到更一般的统计模型。







#### Verbeek J J, Vlassis N, Kröse B. Efficient greedy learning of Gaussian mixture models[J]. Neural computation, 2003, 15(2): 469-485.











#### Hoffman M D, Johnson M J. Elbo surgery: yet another way to carve up the variational evidence lower bound[C]//Workshop in advances in approximate Bayesian inference, NIPS. 2016, 1(2).

[HoffmanJohnson2016.pdf](https://www.cs.columbia.edu/~blei/fogm/2022F/readings/HoffmanJohnson2016.pdf)

我们重新编写了变分自编码器的变分证据下界目标（ELBO），以突出编码数据分布的作用。这种观点表明，为了改善我们的变分界限，我们应该改善我们的先验，而不仅仅是编码器和解码器。

我们对变分期望最大化（EM）在以下形式模型中的应用感兴趣

![image-20250604192711385](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604192711385.png)

1. 证据减去后验KL。L( )的一种形式强调，随着变分分布更好地逼近后验分布，下界变得更紧密：
   因此，我们可以通过改善模型的对数证据 logp(x)、先验 p(z) 或似然 p(x|z)，或者通过改善变分后验近似 q(z|x) 来提高 ELBO。
2. 平均逐项重建减去先验的KL。
   ![image-20250604193354331](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604193354331.png)对于每个观察索引 n，该版本具有第 n 次观察的重构项和每个编码分布到先验的 KL 散度。我们可以将这个 KL 散度项解释为一个正则化项，当 q (zn xn) = p(zn) 对于所有 z 时被最小化；这种观点已被用来解释变分 EM 在 z 中 "修剪" 许多潜在维度的倾向 

3. 



这种对ELBO的新分解提供了关于先验和编码数据分布作用的一些新视角。特别地，我们将（7）中的平均KL项分解为一个索引编码互信息项和一个来自编码数据分布到先验的边际KL项，如（17）所示。单独评估这些项时，我们发现对于非平凡的潜在维度大小，边际KL项虽然理论上可以变得非常小，但对ELBO有很大的负面影响。此外，我们发现互信息项似乎被最大化，这与直觉是一致的，并且表明为了提高ELBO值，我们应该专注于改善边际KL项。这种新的ELBO分解还提供了一个计算诊断，用于评估何时由于编码器和解码器无法匹配的严格先验而导致欠拟合。在未来的工作中，探讨能够与编码器和解码器网络“中间接触”的替代多模态先验可能会取得丰硕成果。







#### Cr-vae: Contrastive regularization on variational autoencoders for preventing posterior collapse

[2309.02968](https://arxiv.org/pdf/2309.02968)

第三页左下





---



# 原来没有的文献在下面



#### Deep Unsupervised Learning using Nonequilibrium Thermodynamics

[Deep Unsupervised Learning using Nonequilibrium Thermodynamics](https://arxiv.org/pdf/1503.03585)

我们的方法使用马尔可夫链逐步将一种分布转换为另一种分布，这个想法被应用于非平衡统计物理（Jarzynski，1997）和序贯蒙特卡洛（Neal，2001）。我们构建了一个生成马尔可夫链，该链使用扩散过程将一种简单已知的分布（例如，高斯分布）转换为目标（数据）分布。我们并不是通过该马尔可夫链近似评估其他已定义的模型，而是明确将概率模型定义为马尔可夫链的终点。由于扩散链中的每一步具有可解析评估的概率，因此整个链也可以被解析评估。

本文讲了这么一件事儿：基于[马尔可夫链](https://zhida.zhihu.com/search?content_id=230638357&content_type=Article&match_order=1&q=马尔可夫链&zd_token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJ6aGlkYV9zZXJ2ZXIiLCJleHAiOjE3NDkyMTIyMjEsInEiOiLpqazlsJTlj6_lpKvpk74iLCJ6aGlkYV9zb3VyY2UiOiJlbnRpdHkiLCJjb250ZW50X2lkIjoyMzA2MzgzNTcsImNvbnRlbnRfdHlwZSI6IkFydGljbGUiLCJtYXRjaF9vcmRlciI6MSwiemRfdG9rZW4iOm51bGx9.69N80j4PYF9CaAXNDVbhvg3OPtZ-kAbXc1x0D2wvsAg&zhida_source=entity)将一个分布变成另外一个分布，从而可以从一个已知的分布（[高斯分布](https://zhida.zhihu.com/search?content_id=230638357&content_type=Article&match_order=1&q=高斯分布&zd_token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJ6aGlkYV9zZXJ2ZXIiLCJleHAiOjE3NDkyMTIyMjEsInEiOiLpq5jmlq_liIbluIMiLCJ6aGlkYV9zb3VyY2UiOiJlbnRpdHkiLCJjb250ZW50X2lkIjoyMzA2MzgzNTcsImNvbnRlbnRfdHlwZSI6IkFydGljbGUiLCJtYXRjaF9vcmRlciI6MSwiemRfdG9rZW4iOm51bGx9.gy9B_0rmwBeKTpfBsLqb47NB2uueFX-qOoZzDra3nEI&zhida_source=entity)，基于此分布可以得到噪声的图片）得到一个目标分布（基于此分布可以得到目标图像）。达到这一个目标，需要一个前向过程，对图片不断的加噪声，最终得到噪声图片（对应的分布，高斯分布），这一个过程也是训练模型对分布进行估计的过程；后项过程，不断对噪声进行估计，从而从初始结果中减去噪声，从而得到干净的图片

#### AVariational Perspective on Diffusion-Based Generative Models and Score Matching

[2106.02808](https://arxiv.org/pdf/2106.02808)

生成建模可以被视为反转推理过程。如果推理过程是可逆的，那么可以专注于将数据转换为可处理的分布（ Dinh, L., Sohl-Dickstein, J., and Bengio, S. Density estimation using real nvp. In International Conference on Learning Representations, 2016.）。如果推理过程是确定性的但不可逆的，则可以学习以随机方式反转它（ Dinh, L., Sohl-Dickstein, J., Larochelle, H., and Pascanu, R. A rad approach to deep mixture models. arXiv preprint arXiv:1903.07714, 2019）。一般来说，推理和生成都可以是随机的。这被称为变分自编码器。在变分框架下，有很多选择生成和推理模型的灵活性。基于扩散的建模的最新研究可以被视为去掉一个自由度，通过冻结推理路径。推理模型是一个固定的离散时间马尔可夫链，它缓慢地将数据转化为可处理的先验，比如标准正态分布。生成模型是另一个马尔可夫链，它经过训练以迭代地逆转这一过程。基于扩散的模型在图像合成上表现出色（ Dhariwal, P. and Nichol, A. Diffusion models beat gans on image synthesis. arXiv preprint arXiv:2105.05233, 2021），与最先进的生成对抗网络（Brock等，2018年）的表现相媲美。Song等（2021年）通过查看与推理过程相关的随机微分方程（SDE），将基于扩散的模型与分数匹配（Hyvärinen & Dayan，2005年）联系起来。他们意识到，如果可以访问扰动数据的分数函数，则推理过程的动态可以被反转，通过求解另一种时间逆向的SDE。然后他们提出学习推理过程的分数函数，并将近似的分数代入逆SDE的公式中以获得生成模型。我们称得出的生成模型为插入反向SDE。





#### Denoising Diffusion Probabilistic Models

[2006.11239v2](https://arxiv.org/pdf/2006.11239v2)

扩散概率模型（为了简便，我们将其称为“扩散模型”）是一个经过参数化的马尔可夫链，使用变分推理进行训练，以生成与数据匹配的样本，经过有限时间后实现。该链的转移由学习反向扩散过程来获得，扩散过程是一种马尔可夫链，随着时间的推移逐渐向数据中添加噪声，直到信号被破坏。当扩散仅包含少量高斯噪声时，只需将采样链的转移设置为条件高斯分布，这样可以实现特别简单的神经网络参数化。

扩散模型 [53] 是一种潜变量模型，形式为 p (x0) := p (x0:T)dx1:T，其中 x1 到 xT 是与数据 x0 同维度的潜变量 q(x0)。联合分布 p (x0:T) 被称为逆过程，它被定义为一个以 p(xT) = N(xT;0I) 开始的马尔可夫链，具有学习到的高斯转移。

扩散模型与其他类型的潜变量模型的区别在于，近似后验 q(x1:Tx0)，称为正向过程或扩散过程，它固定为一个马尔可夫链，该链根据方差调度逐渐向数据添加高斯噪声。

![image-20250604202353000](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604202353000.png)



因此，公式（5）中的所有KL散度都是高斯分布之间的比较，因此它们可以用Rao-Blackwell化的方式计算，并且有封闭形式的表达式，而不是高方差的蒙特卡洛估计。





#### How to train your VAE

[2309.13160](https://arxiv.org/pdf/2309.13160)

KL散度在变分自编码器（VAE）中起着关键作用，它强制潜变量的分布与先验分布对齐，先验分布通常假设为均值为零、协方差为单位的正态分布。这个散度项促进了结构化潜在表示的产生，这是有效生成模型的基石。然而，我们的研究深入探讨了潜在空间结构。我们注意到，KL散度并没有对与数据相关的潜变量的个体分布（个体后验）施加任何约束；这对VAE中潜向量行为的多样性有重要影响。鉴于这些发现，我们的提案重新制定了KL散度的角色，对潜在空间建模有重要影响。我们的提案解决了VAE中一个众所周知的挑战：后验崩溃现象，这可能导致生成数据的独特性丧失。具体而言，我们演示了我们的方法在生成逼真的面部图像方面的成功应用，同时保持了发型和特定面部特征等关键变异。

变分自编码器（VAE）是传统自编码器（AE）概念的扩展。VAE的关键突破在于其对潜在变量分布的创新塑造方式，促使这些变量遵循简化的参数分布。这种简化使得潜在变量的生成变得更加容易。因此，它也促进了复杂数据实例的创建，正如我们所使用的面部实例—一个用于说明我们命题的例子。

潜变量的分布 p(z)（先验）可以被假设。然后，必须估计条件分布 p(x|z)（似然）。问题在于只有数据点 D 是可观测的，而潜变量 Z 保持隐藏。也就是说，人们并不知道成对的 (x(i),z(i))。为了确定与 x(i) 对应的 z(i)，有必要估计条件分布 p(z|x)。使用贝叶斯法则，可以写出后验 a

![image-20250604202955244](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604202955244.png)

然而，计算证据p(x)是一个难以处理的问题。因此，计算真实的后验p(z|x)时，代之以计算一个近似值q(z|x)。变分自编码器（VAE）是一个自编码器，其中：qϕ(z|x)是一个神经网络，将数据x(i)编码成潜在变量z(i)，而pθ(x|z)则将潜在变量z(i)解码回x(i)；其中，ϕ和θ分别是编码器和解码器的参数。这个随机采样过程可以表示为![image-20250604203126519](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604203126519.png)

其中 ˆ x(i) 是与 x(i) 类似的生成数据。编码器是随机的，这意味着如果我们对输入 x(i) 进行 K 次编码，我们将获得 K 个不同的潜变量值：Z(i) = {z(i,k)}K k=1。然后，通过最小化称为 ELBO（证据下界）的成本函数来进行 VAE 的训练。

![image-20250604203232930](../../../../AppData/Roaming/Typora/typora-user-images/image-20250604203232930.png)

其中参数 β1 和 β2 权衡每个项对总成本的相对贡献。标准的 VAE 公式使用 β1 = β2 = 1， 而 β-VAE 则建议使用 β1 > 1 和 β2 = 1 以改善可解释的分解潜变量表示；即学习解耦潜变量 [9]。第二项 (4) 是负对数概率，迫使生成的数据 ˆ x(i) 很可能属于训练数据集。第一项 (3) 是 Kullback-Leibler 散度，迫使近似后验 qϕ 与选定的先验 pλ 相似；即 z ∼ pλ(z) 而 λ 是先验的参数。最常见的方法是假设先验分布 pλ(z) 为均值为零且协方差矩阵为单位矩阵的多元高斯分布。



由于神经网络是确定性的，为了定义 qϕ(z|x)，可以使用重参数化技巧来实现随机行为:







## beta-VAE: Learning Basic Visual Concepts with a Constrained Variational Framework

学习没有监督的独立数据生成因素的可解释因子化表示是人工智能发展的一个重要前提，使其能够像人类一样学习和推理。我们介绍了-VAE，这是一种新的最先进框架，用于从原始图像数据中以完全无监督的方式自动发现可解释的因子化潜在表示。我们的方法是对变分自编码器（VAE）框架的修改。我们引入了一个可调超参数，以平衡潜在通道容量和独立性约束与重建精度。我们表明，经过适当调整的-VAE（> 1）在定性上优于VAE（= 1），以及最先进的无监督（InfoGAN）和半监督（DC-IGN）的方法，在多种数据集（celebA、面孔和椅子）中进行解耦因子学习。此外，我们制定了一个协议，以定量比较不同模型学习的解耦程度，并显示我们的方法在定量上也显著优于所有基线。与InfoGAN不同，-VAE的训练是稳定的，对数据的假设很少，并依赖于调整一个单一的超参数，该参数可以通过弱标记数据的超参数搜索或通过对纯无监督数据的启发式视觉检查直接优化。





#### Isolating Sources of Disentanglement in VAEs

于是作者对变分下界中的KL散度进行了分解。首先对每个训练样本指定了唯一的索引，并且定义一个在1..N上的均匀的随机变量与训练样本相关联。这个n就代表了索引信息。q(z)就被称为聚合后验，它表示了潜变量的聚合构成。 经过作者的分解，变分下届中的KL散度就被分解成了三个子KL散度。中间的变换过程就不看了。直接看下这三个子KL散度的含义。

![img](https://pic3.zhimg.com/v2-1d77556aefa0b0b3a22cd9502027962e_1440w.jpg)



1. 第一项是索引编码互信息，它与数据变量和潜变量之间的互信息相关。更高的MI表示更好的解纠缠效果。有些研究认为越高的互信息值代表着越好的解纠缠效果，所以可以完全放弃对该项的惩罚。但是有些研究认为对该项惩罚也可以鼓励更好的解纠缠效果。
2. 第二项是全相关。这是信息论里的概念，它代表着潜变量空间中变量之间的相互依赖程度，是一种冗余度的测量。这里的zj代表潜变量的第j维。全相关作为惩罚使得模型在分布中去找统计独立性因子，对TC更重的惩罚，代表 vk 着后验概率分布中语义的统计独立性更强，加强解纠缠的能力。当 q(zj) 都独立时，此项为0，可以理解为最理想的解纠缠效果。
3. 第三项维度KL散度，代表每个潜变量的维度与先验潜变量的维度不能偏离太大。

通过分解ELBO，作者认为betaVAE成功的原因就在于TC项的作用。它鼓励更低的TC值，同时惩罚了index-code MI，更低的TC是βVAE表现优异的核心所在。 作者认为在解纠缠的目的中，最重要的就是对TC项进行惩罚，在后续的实验中作者会证实，只惩罚TC项，就可以得到很好的解纠缠效果。























































1. 引入变分自编码器（VAE）与ELBO

- 介绍 VAE 作为一种重要的生成模型框架，它结合了生成模型和推理模型。

- 重点介绍 VAE 中的核心概念：变分推断和证据下界（ELBO）。解释 ELBO 的作用是最大化数据的对数似然的下界，从而同时优化生成模型和推理模型。

- 可以简要写一下 ELBO 的基本数学形式（对数似然的分解）。

1. ELBO在变体模型中的演变：HVAE与VDM

- 在介绍了 VAE 和 ELBO 的基础后，自然地引出后续的变体模型，例如分层变分自编码器 (HVAE)。

- 解释 HVAE 如何扩展 VAE，引入多层的潜在变量，并说明这如何影响 ELBO 的形式和优化过程。

- 然后，引入去噪扩散概率模型（VDM），说明 VDM 是一种不同于 VAE 的生成模型范式。

- 重点阐述 VDM 如何利用扩散和去噪过程进行生成，并解释尽管其生成机制不同，但 VDM 的训练目标仍然可以与 VAE 中的 ELBO 联系起来（例如，可以提及 VDM 的目标函数与 ELBO 的等价性或相似性）。这里可以强调 ELBO 或其变体在不同生成模型框架下的普适性或联系。

1. 论文结构与贡献

- 最后，简要概述本文的结构安排，例如：“本文首先回顾了生成模型和推理模型的基础知识，接着详细介绍了 VAE 及其 ELBO。然后，我们将探讨 HVAE 和 VDM 模型，并分析 ELBO 在这些模型中的具体形式和作用。最后，我们将讨论 ELBO 在这些模型发展中的演变和意义。”

- 可以提及本文的主要贡献，例如对 ELBO 在不同模型中的演变进行了系统梳理和分析。






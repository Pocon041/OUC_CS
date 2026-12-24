# 基于抽象代码图与 RAMP-v2 的漏洞检测实验报告

_结果汇总日期：2026-06-07。本文基于当前 `outputs/` 下已经完成的实验产物，覆盖 AST、CFG、PDG 三类抽象图 baseline，增强 CPG 模型，RAMP E0-E4 消融实验，以及调大模型容量后的 `ramp-E4-v2A-fast-strict` 最终评估。_

---

## 摘要

本实验研究的是函数级代码漏洞检测问题。这个问题的难点不只在于把代码样本分成“有漏洞”和“无漏洞”，更在于漏洞往往由语法结构、控制路径、数据依赖和函数语义共同决定，单一文本特征或单一图结构很难稳定捕获全部风险信号。实验过程中，我们先发现基础 AST、CFG、PDG 模型虽然能取得约 0.64 到 0.65 的 F1，但很多模型依赖极高召回和大量正类预测获得分数，误报控制不足。随后，旧版 RAMP-E4 通过 hard-negative replay 和 pair ranking 改善了排序质量与误报控制，但轻量图编码器吸收复杂训练信号的能力不足，导致 F1 不高。针对这个问题，我们将解决路线设计为三步：先用三类抽象图建立结构表示 baseline，再用增强 CPG 和 RAMP 构造难负样本学习，最后把 RAMP-E4 扩展为更大容量的 residual RGCN 模型 RAMP-v2A。最终，RAMP-v2A 在 final test 的 validation-F1 阈值下取得 F1 0.6501、PR-AUC 0.6118、Recall 0.9318，相比旧 `ramp-E4-strict` 的 F1 0.5053 有明显提升，也接近旧主线 `enhanced-slice-fusion-strict` 的 F1 0.6558；但它的 positive rate 为 0.8833，说明模型仍偏向高召回。因此，本实验的结论不是“某个模型全面最优”，而是：更大容量的 RAMP-v2A 能提升排序质量和高召回场景下的检测效果，但最终应用仍需要结合阈值策略控制误报。

**关键词：** 抽象语法树，控制流图，程序依赖图，代码属性图，RGCN，hard negative，RAMP，漏洞检测

---

## 问题背景与难点

代码漏洞检测的目标是在大量函数中自动识别潜在不安全代码。与普通文本分类不同，漏洞并不总是由某一个关键词或 API 调用直接决定。一个内存拷贝、数组访问或指针更新语句是否危险，往往取决于它所在的控制分支、数据来源、边界检查、循环条件和调用上下文。因此，本实验没有把源代码简单当作一段文本处理，而是按照课程要求从抽象代码图入手，将代码转化为 AST、CFG、PDG 以及更完整的 CPG 表示。AST 强调语法组成，CFG 强调执行路径，PDG 强调控制依赖和数据依赖，CPG 则尝试把多种程序关系统一到一个图结构中。

本实验遇到的第一个难点是表示选择问题。不同抽象图关注的程序信息不同，AST 更容易保留语法模式，CFG 更容易体现分支和循环，PDG 更接近变量流与依赖关系。理论上这些结构都可能帮助漏洞检测，但实际数据集规模有限，图中还存在大量与漏洞无关的节点和边。如果直接加复杂图结构，模型可能学到噪声；如果只用简单图结构，又可能漏掉关键上下文。因此，我们先做 AST、CFG、PDG baseline，再做 enhanced CPG 和 RAMP-v2，而不是一开始就堆叠最复杂模型。

第二个难点是误报与召回之间的冲突。实验早期结果显示，许多模型可以通过“尽量预测为漏洞”获得较高 F1，尤其在 validation-F1 阈值较低时，Recall 会非常高，但 Precision、specificity 和 MCC 不稳定。这种结果在课程报告中看起来分数不错，但实际检测意义有限，因为它会给出大量误报。为解决这个问题，我们在指标上不只报告 F1，还额外报告 PR-AUC、ROC-AUC、MCC、positive rate 和 confusion matrix，并加入 validation-F1、validation-MCC、fixed 0.5 三种阈值口径，专门观察模型是否存在近似全判正的问题。

第三个难点是模型容量与训练信号复杂度不匹配。RAMP-E4 引入了 hard-negative replay 和 pair ranking loss，本意是让模型区分“看起来像漏洞的良性函数”和真正漏洞函数。但是旧模型的图编码器较浅、hidden dimension 较小，面对多关系 CPG、CodeBERT 语义和 pair-level ranking 约束时，容易出现训练信号吸收不足的问题。旧 `ramp-E4-strict` 的 PR-AUC 较好，但 F1 明显落后，说明它学到了一定排序能力，却没有转化为更好的阈值分类效果。因此，我们最终选择调大模型，设计 `ramp-v2-rgcn`，用 residual RGCN、hidden dimension 256 和 multi-pool readout 提升图结构建模能力。

---

## 实验目的

本实验的目标是评估不同抽象代码图和训练策略对函数级漏洞检测任务的影响。按照课程要求，实验首先比较 AST、CFG 和 PDG 三种抽象图在同一数据集上的分类效果，然后进一步考察增强 CPG 表示、语义融合、hard-negative replay 和调大后的 RAMP-v2 模型能否改善核心指标，包括 Accuracy、Precision、Recall、F1、ROC-AUC 和 PR-AUC。由于本项目检测目标是“漏洞函数/非漏洞函数”的二分类任务，报告中的 Precision、Recall 和 F1 均按漏洞正类解释，而不是按代码克隆任务中的“克隆对”解释。

第二个目标是形成可解释的实验结论，而不是只报告单一最高分。当前数据集存在明显的高 recall、低 specificity 倾向，许多模型通过大量预测正类获得较高 F1。因此，本文同时报告 validation-F1、validation-MCC 和 fixed 0.5 阈值下的结果，并分析 positive rate、混淆矩阵和 pair audit，以判断模型是否真正学到更稳定的漏洞风险排序。

---

## 实验内容

本次实验覆盖四组内容。第一组是基础抽象图实验，将代码转换为 AST、CFG 和 PDG 三种结构表示，并分别使用 CodeBERT 与 Word2Vec 特征训练 baseline GNN。第二组是增强 CPG 实验，比较 selective fusion、slice fusion、dataflow-only 和 no-semantics 等输入增强策略。第三组是 RAMP 消融实验，使用 warmup checkpoint、静态 hard-negative bank、replay cross entropy 和 pair ranking loss 逐步构建 E0-E4 对照。第四组是 RAMP-v2A fast-proof 实验，将模型扩展为更大容量的 residual RGCN，并仅在 validation 指标上选择 checkpoint，最后用 `evaluate-ramp` 对已选 checkpoint 进行一次 final test。

整体流程如下图所示。数据首先被转换为不同抽象图和 CPG 拓扑缓存，再结合 CodeBERT/Word2Vec 特征进入 baseline 或增强模型；RAMP 分支额外构建 train-only hard-negative bank，并用 replay/ranking 训练风险排序；最终通过 summary、final test metrics、pair audit 和 attention artifact 生成实验报告。

```mermaid
flowchart LR
    accTitle: Experiment Workflow
    accDescr: Workflow from graph construction through feature extraction, model training, evaluation, and report generation for the vulnerability detection experiment.

    source["Source code samples"] --> graphs["AST / CFG / PDG / CPG graphs"]
    graphs --> features["CodeBERT and Word2Vec features"]
    features --> baseline["Baseline graph models"]
    features --> enhanced["Enhanced CPG fusion models"]
    features --> warmup["RAMP warmup checkpoint"]
    warmup --> bank["Train-only hard-negative bank"]
    bank --> ramp["RAMP E0-E4 and RAMP-v2A"]
    baseline --> summary["Summary metrics"]
    enhanced --> summary
    ramp --> summary
    ramp --> attention["Attention and final-test artifacts"]
    summary --> report["Course experiment report"]
    attention --> report

    classDef data fill:#dbeafe,stroke:#2563eb,stroke-width:2px,color:#1e3a5f
    classDef model fill:#dcfce7,stroke:#16a34a,stroke-width:2px,color:#14532d
    classDef output fill:#fef9c3,stroke:#ca8a04,stroke-width:2px,color:#713f12
    class source,graphs,features,bank data
    class baseline,enhanced,warmup,ramp model
    class summary,attention,report output
```

---

## 问题诊断与解决路线

本实验不是一次性得到最终模型，而是经过了逐步诊断和修正。最开始的问题是，我们需要满足课程中“三种抽象代码图对比”的要求，因此先建立 AST、CFG、PDG 三组 baseline。baseline 的结果说明结构图确实有效，但也暴露出一个问题：很多模型的 recall 很高，precision 偏低，说明模型更倾向于把样本预测为漏洞。这种情况下，如果只看 F1，会误以为模型已经很好；但从实际漏洞检测角度看，大量误报会降低系统可用性。

为了解决误报问题，我们引入 RAMP 思路。RAMP 的核心不是简单增加模型层数，而是把模型容易混淆的良性函数显式找出来，构造 hard-negative pair，让模型学习“真正漏洞”和“结构相似但无漏洞”之间的差异。这个做法对应课程中对比学习的正负样本思想：正样本是有漏洞函数，负样本不是随机选择，而是和漏洞样本在 motif、结构规模和历史 false-positive probability 上相似的良性函数。我们没有直接使用 InfoNCE，是因为当前任务已经有明确二分类标签和风险 logit，使用 replay CE 与 ranking loss 可以更直接地服务于漏洞检测和风险排序。

RAMP-E4 的结果又暴露出第二个问题：hard-negative 与 ranking 确实改变了模型行为，但旧模型容量不够，F1 没有同步提升。这个现象说明训练目标变复杂后，原来的轻量 RGCN 编码器可能不能充分表达多关系 CPG 中的风险传播路径。于是我们把解决方案推进到 RAMP-v2A：保留 RAMP 的 hard-negative 机制，但调大图编码器，使用 residual RGCN、hidden dimension 256 和 multi-pool readout。这样做的原因是，RGCN 能显式利用不同边类型，residual 结构有助于稳定深层传播，multi-pool readout 可以减少单一 attention pooling 对局部 shortcut 的依赖。

下表概括了实验中遇到的主要问题、原因判断、解决方法和验证方式。

| 问题 | 原因判断 | 解决方法 | 验证方式 |
| --- | --- | --- | --- |
| 不知道哪类抽象图更适合漏洞检测 | AST、CFG、PDG 捕获的信息不同，不能只凭直觉选择 | 分别训练 AST/CFG/PDG baseline，并比较 CodeBERT 与 Word2Vec 特征 | 比较 strict/course split 上 Accuracy、Precision、Recall、F1、PR-AUC、ROC-AUC |
| F1 较高但模型可能近似全判正 | 数据集和阈值选择导致高 recall 容易抬高 F1 | 增加 positive rate、MCC、confusion matrix，并同时报告 fixed 0.5、val-F1、val-MCC 阈值 | 观察 `val_positive_rate_at_val_f1` 和 final-test confusion matrix |
| 随机负样本太容易，不能有效降低误报 | 漏洞样本和部分良性样本在结构上很相似 | 构建 train-only hard-negative bank，按 motif、structure、scale 和 false-positive probability 匹配负样本 | 使用 `pair_audit_strict_E3.json` 检查 pair score 和 similarity 分布 |
| 旧 RAMP-E4 排序质量较好但 F1 低 | replay/ranking 训练信号复杂，轻量图编码器吸收能力不足 | 将模型升级为 residual RGCN，hidden dimension 提升到 256，加入 multi-pool readout | 比较 `ramp-E4-strict` 与 `ramp-E4-v2A-fast-strict` 的 PR-AUC、F1 和阈值行为 |
| final test 容易被反复调参污染 | 如果开发阶段多次读取 test，结果会不可信 | 训练阶段使用 `--defer-test`，只看 validation；最后用 `evaluate-ramp` 对选定 checkpoint 评估一次 | `metrics.json` 为 validation-only，`final_test_metrics.json` 单独保存最终评估 |

```mermaid
flowchart TB
    accTitle: Problem Solving Path
    accDescr: Diagnostic path from graph baseline comparison through false-positive analysis, hard-negative learning, model-capacity upgrade, and final checkpoint evaluation.

    baseline["AST / CFG / PDG baseline"] --> issue_one{"High F1 from high recall?"}
    issue_one --> metrics["Add MCC, positive rate, threshold matrix"]
    metrics --> issue_two{"False positives still hard?"}
    issue_two --> hard_negative["Build motif-matched hard-negative bank"]
    hard_negative --> ramp_e4["Train RAMP E0-E4 with replay and ranking"]
    ramp_e4 --> issue_three{"Ranking improves but F1 low?"}
    issue_three --> ramp_v2["Increase capacity: residual RGCN and multi-pool readout"]
    ramp_v2 --> final_eval["Freeze checkpoint and run one final evaluation"]
    final_eval --> report["Report F1, PR-AUC, thresholds, and confusion matrices"]

    classDef process fill:#dbeafe,stroke:#2563eb,stroke-width:2px,color:#1e3a5f
    classDef decision fill:#fef9c3,stroke:#ca8a04,stroke-width:2px,color:#713f12
    classDef output fill:#dcfce7,stroke:#16a34a,stroke-width:2px,color:#14532d
    class baseline,metrics,hard_negative,ramp_e4,ramp_v2,final_eval process
    class issue_one,issue_two,issue_three decision
    class report output
```

---

## 实验方法

### 数据表示与三类抽象图

AST 用于刻画语法结构，CFG 用于刻画函数内部执行路径，PDG 用于刻画数据依赖和控制依赖。我们先分别训练这三类图的 baseline，是因为它们对应三种不同的漏洞证据来源：AST 可以发现危险语法模式，CFG 可以发现缺少分支保护或异常路径，PDG 可以发现未检查数据如何流向危险操作。三种表示均来自 Joern 派生拓扑缓存，并在 strict 与 course split 上训练 baseline 模型。节点文本特征分别使用 CodeBERT 和 Word2Vec，其中 Word2Vec 表征维度为 128，CodeBERT 表征维度为 768。

这样设计的原因是，课程要求需要比较三类抽象图，而从研究角度看，我们也需要先判断“问题主要来自表示不足，还是来自训练策略不足”。如果 AST/CFG/PDG baseline 已经很强，说明数据中存在明显浅层结构信号；如果增强 CPG 明显强于 baseline，说明多关系图和语义融合有必要。后续增强模型继续使用 CodeBERT 节点特征和函数级语义特征，并在 CPG 结构中加入 node type 和 edge relation type，是为了同时利用代码文本语义和图结构关系。

### RAMP 与 hard-negative 学习

课程要求中提到的对比学习核心思想是通过正负样本构造，让编码器拉近同类或同语义样本、推远不同类或高风险混淆样本。本项目没有直接实现 InfoNCE，而是实现了与对比学习目标相近、但更适合二分类漏洞检测的 RAMP 训练机制。RAMP 首先在训练集内构建静态 hard-negative bank，将漏洞样本与结构、motif、scale 和 false-positive probability 上相近的良性样本配对。这样做的动机是，随机良性样本通常太容易区分，不能有效训练模型处理误报；而 hard negative 更接近真实部署中最容易误判的样本。

训练时，主任务仍然使用二分类交叉熵，保证模型保留原始漏洞分类能力。Replay 分支额外把 hard-negative pair 放回训练过程，让模型反复看到“漏洞样本”和“相似良性样本”的差异。E4 进一步加入基于风险 logit 的 softplus ranking loss，使漏洞样本的风险分数高于匹配负样本。这个设计保留了对比学习“利用正负样本学习判别边界”的核心思想，但比完整 InfoNCE 更贴合当前任务，因为我们最终需要的是一个漏洞概率和风险排序，而不是一个通用无监督表征空间。

### RAMP-v2A 模型设计

`ramp-E4-v2A-fast-strict` 是本次新增的调大模型。我们调大模型不是为了盲目增加参数，而是因为旧 RAMP-E4 暴露出一个明确症状：PR-AUC 较好，说明排序信号存在；但 F1 较低，说明轻量编码器没有把 replay/ranking 信号稳定转化为阈值分类能力。原始 selective fusion 模型使用较轻的图编码器和 hidden dimension 128，而 v2A 使用 `RampV2CPG`，其核心是 residual RGCN encoder、三层关系卷积、hidden dimension 256、node type embedding 32、dropout 0.2、jump projection、attention/mean/max multi-pool readout 和函数级语义融合。

每个结构改动都对应一个具体问题。Residual RGCN 用于增强多关系 CPG 上的信息传播能力；hidden dimension 256 用于提高 CodeBERT 语义和图结构混合后的表达容量；jump projection 用于整合不同层的局部与高阶结构信息；multi-pool readout 同时使用 attention、mean 和 max pooling，避免模型只依赖少数高 attention 节点形成 shortcut；函数级语义融合则保留了源代码整体语义，弥补纯节点图表示可能丢失的上下文。训练命令使用 `--model ramp-v2-rgcn`、`--checkpoint-metric pr_auc`、`--threshold-strategy val_f1` 和 `--defer-test`，因此 development 阶段只读取 validation 指标。final test 由 `evaluate-ramp` 加载同一个 `best.pt` checkpoint 完成，没有重新训练。

### 实验环境与评估指标

实验运行在 conda 环境 `EIT` 中，Python 版本为 3.13.2，PyTorch 为 2.7.0+cu126，PyTorch Geometric 为 2.7.0，scikit-learn 为 1.6.1，pandas 为 2.2.3，matplotlib 为 3.10.1，CUDA 12.6 可用。strict split 的弱基线统计显示原始样本数为 train 5201、validation 650、test 652；GNN 训练和评估会跳过超过 `max_nodes=8000` 或 `max_edges=60000` 的超大图，因此 v2A 的 validation 有效样本数为 648，final test 有效样本数为 651。

评估指标包括 Accuracy、Precision、Recall、F1、ROC-AUC、PR-AUC、MCC、positive rate 和 confusion matrix。由于类别分布和阈值策略会显著影响 F1，本报告将 PR-AUC 和 ROC-AUC 视为排序质量指标，将 F1/Precision/Recall 视为特定阈值下的分类行为指标，将 positive rate 和 confusion matrix 用于判断模型是否过度预测正类。

---

## 实验结果与分析

### 最终效果总览

从最终结果看，本实验解决了两个问题，也保留了一个尚未完全解决的问题。第一个解决的问题是结构表示有效性：AST、CFG、PDG 三类抽象图都能训练出可用 baseline，说明结构化代码图比单纯文本直觉更适合作为漏洞检测输入。第二个解决的问题是旧 RAMP-E4 F1 偏低：调大后的 RAMP-v2A 将旧 `ramp-E4-strict` 的 test F1 从 0.5053 提升到 0.6501，并将 PR-AUC 从 0.6041 提升到 0.6118，说明更大容量 residual RGCN 确实更能吸收 hard-negative replay 和 pair ranking 信号。

尚未完全解决的问题是误报控制。RAMP-v2A 在 validation-F1 阈值下 Recall 达到 0.9318，但 positive rate 也达到 0.8833，这意味着模型为了抓住更多漏洞，把大量样本预测为正类。换句话说，v2A 证明了“调大模型可以提升高召回 F1 和排序质量”，但还不能证明“模型在所有阈值下都更均衡”。因此，本文后续分析不仅报告最高 F1，还专门比较 fixed 0.5、validation-F1 和 validation-MCC 三种阈值下的结果。

### 三种抽象代码图 baseline

在 strict split 上，Word2Vec baseline 整体优于 CodeBERT baseline。AST+Word2Vec 的 F1 为 0.6505，是三类基础抽象图中最高的 strict F1；CFG+Word2Vec 和 PDG+Word2Vec 分别取得 0.6454 和 0.6457。CodeBERT baseline 在 CFG/PDG 上 recall 极高但 precision 较低，说明模型倾向于大量预测漏洞正类。这个结果表明，浅层词向量在当前小规模函数级数据上并不弱，结构图本身也已经提供了相当强的归纳偏置。

| Graph | Feature | Acc | P | R | F1 | PR-AUC | ROC-AUC |
| --- | --- | --- | --- | --- | --- | --- | --- |
| AST | codebert | 0.4847 | 0.4773 | 0.9191 | 0.6283 | 0.4805 | 0.5098 |
| AST | word2vec | 0.5138 | 0.4933 | 0.9547 | 0.6505 | 0.5292 | 0.5680 |
| CFG | codebert | 0.4739 | 0.4735 | 0.9838 | 0.6393 | 0.4736 | 0.4704 |
| CFG | word2vec | 0.5046 | 0.4884 | 0.9515 | 0.6454 | 0.5770 | 0.5910 |
| PDG | codebert | 0.4739 | 0.4734 | 0.9806 | 0.6386 | 0.4592 | 0.4733 |
| PDG | word2vec | 0.5153 | 0.4940 | 0.9320 | 0.6457 | 0.5333 | 0.5702 |

![AST/CFG/PDG strict F1 comparison](../../outputs/reports/ramp_v2_course_report/abstract_graph_f1_strict.png)

在 course split 上，CFG+Word2Vec 和 PDG+Word2Vec 均取得 F1 0.6489，AST+CodeBERT、CFG+CodeBERT、PDG+CodeBERT 的 recall 接近或达到 1.0，但 precision 只有 0.47 到 0.48 左右。这进一步说明该数据集上的高 F1 很容易由高 recall 驱动，因此报告中不能只看 F1，还要结合 precision、positive rate 和 MCC。

| Graph | Feature | Acc | P | R | F1 | PR-AUC | ROC-AUC |
| --- | --- | --- | --- | --- | --- | --- | --- |
| AST | codebert | 0.4731 | 0.4731 | 1.0000 | 0.6423 | 0.5254 | 0.5633 |
| AST | word2vec | 0.4946 | 0.4827 | 0.9513 | 0.6404 | 0.5852 | 0.5946 |
| CFG | codebert | 0.4869 | 0.4790 | 0.9643 | 0.6401 | 0.4699 | 0.5054 |
| CFG | word2vec | 0.5146 | 0.4932 | 0.9481 | 0.6489 | 0.6072 | 0.6000 |
| PDG | codebert | 0.4793 | 0.4759 | 0.9935 | 0.6435 | 0.5248 | 0.5579 |
| PDG | word2vec | 0.5131 | 0.4924 | 0.9513 | 0.6489 | 0.5570 | 0.5912 |

### 增强 CPG 与主线模型

增强模型的主要结论是 slice fusion 在旧主线 strict split 上最稳，`enhanced-slice-fusion-strict` 的 F1 为 0.6558，PR-AUC 为 0.5897，ROC-AUC 为 0.6111。`enhanced-selective-fusion-strict` 的 F1 为 0.6495，和 slice fusion 接近，但 accuracy 与 ROC-AUC 略低。旧版 `ramp-E4-strict` 并没有在 F1 上超过 enhanced fusion；它的优势更多体现在 PR-AUC 0.6041 和更保守的 positive rate 上。

本次新增的 `ramp-E4-v2A-fast-strict` 在 final test 的 validation-F1 阈值下取得 F1 0.6501，与 enhanced selective fusion 接近，略低于 enhanced slice fusion，但 PR-AUC 提升到 0.6118。这个结果说明调大模型后排序质量确实提高，然而高 F1 阈值下的 recall-heavy 行为仍然明显。

| Run | Mode | Acc | P | R | F1 | PR-AUC | Val F1 | Test F1 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| enhanced-selective-fusion-strict | final_test | 0.4992 | 0.4855 | 0.9805 | 0.6495 | 0.5874 | 0.6536 | 0.6495 |
| enhanced-slice-fusion-strict | final_test | 0.5131 | 0.4927 | 0.9805 | 0.6558 | 0.5897 | 0.6536 | 0.6558 |
| ramp-E4-strict | final_test | 0.5699 | 0.5543 | 0.4643 | 0.5053 | 0.6041 | 0.5482 | 0.5053 |
| ramp-E4-v2A-fast-strict | validation_only + final_eval | 0.5253 | 0.4991 | 0.9318 | 0.6501 | 0.6118 | 0.6590 | 0.6501 |

### RAMP 消融实验

RAMP E0-E4 消融显示，不同 replay/ranking 配置会强烈改变 precision-recall 权衡。E0 和 E1 都保留较高 recall，F1 分别为 0.5986 和 0.6083；E2 和 E3 则过度保守，precision 提升但 recall 大幅下降，尤其 E3 的 recall 只有 0.0487。E4 在旧模型上恢复了一部分 recall，并取得 PR-AUC 0.6041。v2A 在 E4 框架下将 F1 提升到 0.6501，PR-AUC 提升到 0.6118，但 positive rate 达到 0.8833，说明该模型更偏向召回漏洞样本。

| Run | Mode | Acc | P | R | F1 | PR-AUC | Test F1 | Test PR-AUC | Test positive rate |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ramp-E0-strict | final_test | 0.5469 | 0.5152 | 0.7143 | 0.5986 | 0.6134 | 0.5986 | 0.6134 | 0.6559 |
| ramp-E1-strict | final_test | 0.5054 | 0.4864 | 0.8117 | 0.6083 | 0.5811 | 0.6083 | 0.5811 | 0.7896 |
| ramp-E2-strict | final_test | 0.5591 | 0.6364 | 0.1591 | 0.2545 | 0.5319 | 0.2545 | 0.5319 | 0.1183 |
| ramp-E3-strict | final_test | 0.5438 | 0.7895 | 0.0487 | 0.0917 | 0.5775 | 0.0917 | 0.5775 | 0.0292 |
| ramp-E4-strict | final_test | 0.5699 | 0.5543 | 0.4643 | 0.5053 | 0.6041 | 0.5053 | 0.6041 | 0.3963 |
| ramp-E4-v2A-fast-strict | validation_only + final_eval | 0.5253 | 0.4991 | 0.9318 | 0.6501 | 0.6118 | 0.6501 | 0.6118 | 0.8833 |

![RAMP E0-E4 and v2A metric comparison](../../outputs/reports/ramp_v2_course_report/ramp_e0_e4_v2_metrics.png)

### 阈值敏感性分析

由于 `ramp-E4-v2A-fast-strict` 使用 validation-F1 选择阈值，final test 的主结果很偏召回。`val-F1` 阈值下 F1 达到 0.6501，Recall 达到 0.9318，但 Precision 只有 0.4991，positive rate 高达 0.8833。fixed 0.5 阈值下 F1 为 0.6228，Precision 提升到 0.5392，positive rate 降到 0.6467。validation-MCC 阈值下 Precision 进一步提高到 0.5654，positive rate 降到 0.4347，但 Recall 和 F1 明显下降。这个阈值敏感性结果可以作为课程要求中的 hyperparameter sensitivity analysis，但需要明确它是阈值策略敏感性，而不是完整的模型超参数网格搜索。

| Threshold | P | R | F1 | MCC | PR-AUC | Positive rate | Confusion matrix |
| --- | --- | --- | --- | --- | --- | --- | --- |
| fixed 0.5 | 0.5392 | 0.7370 | 0.6228 | 0.1790 | 0.6118 | 0.6467 | [[149, 194], [81, 227]] |
| val-F1 | 0.4991 | 0.9318 | 0.6501 | 0.1433 | 0.6118 | 0.8833 | [[55, 288], [21, 287]] |
| val-MCC | 0.5654 | 0.5195 | 0.5415 | 0.1620 | 0.6118 | 0.4347 | [[220, 123], [148, 160]] |

![RAMP-v2A threshold trade-off](../../outputs/reports/ramp_v2_course_report/v2_threshold_tradeoff.png)

![RAMP-v2A confusion matrices](../../outputs/reports/ramp_v2_course_report/v2_confusion_matrices.png)

### 弱基线与 pair audit

弱基线只使用 API、motif、scale 或 relation 等检索特征训练线性模型。motif 弱基线的 test PR-AUC 为 0.5535，scale 为 0.5377，relation 为 0.5298，API 为 0.5048。这说明浅层 motif 和结构统计本身已经包含一定漏洞信号，深度模型的价值在于综合语义与结构，而不是从完全无信息的数据中学习。

| Feature | Val ROC-AUC | Val PR-AUC | Test ROC-AUC | Test PR-AUC |
| --- | --- | --- | --- | --- |
| api | 0.5034 | 0.4857 | 0.5354 | 0.5048 |
| motif | 0.5378 | 0.5243 | 0.5512 | 0.5535 |
| scale | 0.5311 | 0.5148 | 0.5510 | 0.5377 |
| relation | 0.5090 | 0.4980 | 0.5491 | 0.5298 |

E4/v2A 使用 motif-matched static hard-negative bank，bank 中共有 7374 个 positive-negative pair。对 `pair_audit_strict_E3.json` 抽样 100 个 pair 后，pair score 均值为 0.7618，motif similarity 中位数为 0.8165，structure similarity 中位数为 0.9990。这说明 hard negatives 不是随机负样本，而是结构上非常接近漏洞样本的良性函数，符合 replay/ranking 的设计目标。

| Field | Mean | Median | Min | Max |
| --- | --- | --- | --- | --- |
| pair_score | 0.7618 | 0.7827 | 0.4642 | 0.8814 |
| false_positive_probability | 0.4660 | 0.4691 | 0.3855 | 0.5097 |
| motif_similarity | 0.7458 | 0.8165 | 0.0000 | 1.0000 |
| structure_similarity | 0.9871 | 0.9990 | 0.8331 | 1.0000 |
| scale_similarity | 0.6499 | 0.6703 | 0.2793 | 0.9190 |

### 响应时间与特征维度

从训练耗时看，基础 Word2Vec baseline 最快，strict split 下约 137 到 187 秒。增强 selective fusion 约 866 秒，slice fusion 约 1270 秒。RAMP-v2A 的训练时间约 1769 秒，明显高于原模型，主要原因是 hidden dimension 和 RGCN 层数增加，同时还要执行 RAMP pair replay/ranking。这个结果说明调大模型带来了性能收益，但代价是训练时间显著增加。

| Run | Feature dim | Elapsed seconds |
| --- | --- | --- |
| baseline-ast-word2vec-strict | 128 | 142.9453 |
| baseline-cfg-word2vec-strict | 128 | 186.6362 |
| baseline-pdg-word2vec-strict | 128 | 137.1763 |
| enhanced-selective-fusion-strict | 768 | 865.9286 |
| enhanced-slice-fusion-strict | 768 | 1270.4402 |
| ramp-E4-strict |  | 582.6518 |
| ramp-E4-v2A-fast-strict | 768 | 1768.6444 |

---

## 可视化策略

本报告已经生成四类可视化。第一类是 AST、CFG、PDG strict split F1 柱状图，用于满足三种抽象代码图结果比较要求。第二类是 RAMP E0-E4 与 v2A 的折线对比图，用于展示 Precision、Recall、F1 和 PR-AUC 的整体变化。第三类是 RAMP-v2A final test 阈值权衡柱状图，用于展示 fixed 0.5、validation-F1 和 validation-MCC 阈值下的性能差异。第四类是 RAMP-v2A final test 混淆矩阵热力图，用于直接展示不同阈值下 FP/FN 的变化。

当前没有为 v2A final test 绘制 ROC 曲线，因为 final evaluator 产物中没有保存 per-sample probability CSV。报告中保留 ROC-AUC 和 PR-AUC 指标，不伪造曲线。若后续需要 ROC 曲线，可以在 `evaluate-ramp` 中额外导出 final-test predictions，再用同一 checkpoint 生成 ROC/PR 曲线。

---

## 结论

本实验从一个具体问题出发：函数级漏洞检测不能只依赖代码文本，因为漏洞通常由语法结构、控制路径、数据依赖和上下文语义共同决定。围绕这个背景，我们先比较 AST、CFG 和 PDG 三类抽象图，确认结构化表示确实有效；再引入 enhanced CPG 和语义融合，验证更完整的代码属性图能提升主线模型；随后用 RAMP 的 hard-negative replay 和 pair ranking 处理误报与风险排序问题；最后针对旧 RAMP-E4 容量不足的问题，将模型升级为 residual RGCN 版本的 RAMP-v2A。

最终结果说明，这条解决路线是有效但仍有边界的。AST、CFG 和 PDG 的 Word2Vec baseline 在 strict split 上 F1 约为 0.645 到 0.651，证明三类抽象图都有可用的结构信号。`enhanced-slice-fusion-strict` 取得 F1 0.6558，是旧主线中最强的 F1 结果。旧 `ramp-E4-strict` 的 F1 只有 0.5053，但 PR-AUC 达到 0.6041，说明 RAMP 具备排序价值但分类阈值效果不足。调大后的 `ramp-E4-v2A-fast-strict` 将 final-test F1 提升到 0.6501，PR-AUC 提升到 0.6118，接近 enhanced slice fusion 的 F1，并超过旧 RAMP-E4 的排序质量。这说明模型容量升级确实缓解了旧 RAMP-E4 难以吸收复杂训练信号的问题。

但是，本实验不能把 RAMP-v2A 写成无条件最优。它在 validation-F1 阈值下 positive rate 达到 0.8833，说明当前高 F1 仍然明显依赖高召回和大量正类预测。fixed 0.5 阈值下，v2A 的 F1 为 0.6228、Precision 为 0.5392、Recall 为 0.7370，表现更均衡；validation-MCC 阈值下，Precision 提升到 0.5654，但 Recall 降到 0.5195。基于这些结果，更准确的结论是：RAMP-v2A 证明了更大容量关系图编码器可以增强 hard-negative 学习的效果，提高排序质量和高召回场景下的 F1；但实际使用时仍需要阈值选择、误报控制和多 seed 验证。

本次实验的亮点在于把课程要求中的结构化代码表示、正负样本构建、类对比学习思想、消融实验、阈值敏感性分析和可视化展示整合到同一套 pipeline 中。后续如果继续改进，优先方向不是再次读取 final test 调参，而是在新的 development iteration 中尝试更稳的阈值选择、轻量 loss setting、多 seed 重复实验，以及导出 final-test prediction CSV 以补充 ROC/PR 曲线。

---

## 结果来源

本文中的数值来自当前工作区中的以下实验产物：`outputs/reports/summary.csv`、`outputs/runs/ramp-E4-v2A-fast-strict/metrics.json`、`outputs/runs/ramp-E4-v2A-fast-strict/final_test_metrics.json`、`outputs/reports/weak_baselines_strict_core-cpg.json`、`outputs/reports/pair_audit_strict_E3.json` 和 `outputs/runs/ramp-E4-v2A-fast-strict/ramp_strategy.json`。报告图表由 `outputs/reports/ramp_v2_course_report/generate_assets.py` 从这些文件生成。

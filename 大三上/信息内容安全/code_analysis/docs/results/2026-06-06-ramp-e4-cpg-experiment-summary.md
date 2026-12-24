# RAMP-E4 与 CPG 漏洞检测实验结果总结

_结果汇总日期：2026-06-06。本文基于当前 `outputs/` 下已完成的实验产物，聚焦 strict split 上的主线结果、RAMP E0-E4 对照、弱基线审计和 RAMP-E4 attention 可视化。_

---

## 实验主线

本轮实验的目标不是单纯比较一个模型分数，而是验证三条路径是否能改善当前 CPG 漏洞检测系统：

- **输入增强路径**：比较 AST/CFG/PDG baseline、selective fusion、slice fusion、dataflow-only 等 CPG 视图和语义融合方案
- **RAMP 路径**：通过 warmup、hard-negative bank、replay CE 和 E4 的 pair ranking loss，观察是否能改善误报控制和排序质量
- **可解释性路径**：导出 RAMP-E4 的 node attention，并映射回源码行，分析模型实际关注的危险代码模式

主评估口径是 `strict` split。`course` split 只作为参考，不作为主要结论依据。

```mermaid
flowchart LR
    data["F&Q graph/source data"] --> topo["Topology cache: core/slice/dataflow CPG"]
    topo --> feat["CodeBERT / Word2Vec features"]
    feat --> base["Baseline and enhanced GNN runs"]
    feat --> warmup["RAMP warmup checkpoint"]
    warmup --> bank["Static hard-negative bank"]
    bank --> ramp["RAMP E0-E4 training"]
    ramp --> attn["E4 attention export"]
    base --> report["Summary report"]
    ramp --> report
    attn --> report
```

> **说明：** 本文只做描述性比较。当前实验不是多 seed 重复试验，因此不做显著性检验。

## 核心结论

### 主结果仍然是 `enhanced-slice-fusion-strict`

`enhanced-slice-fusion-strict` 是当前最稳的主结果。它在 strict split 上同时拿到最高的 F1、ROC-AUC 和 MCC：

| run | accuracy | precision | recall | specificity | f1 | mcc | balanced_accuracy | roc_auc | pr_auc |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| enhanced-slice-fusion-strict | 0.5131 | 0.4927 | 0.9805 | 0.0933 | 0.6558 | 0.1572 | 0.5369 | 0.6111 | 0.5897 |
| baseline-ast-word2vec-strict | 0.5138 | 0.4933 | 0.9547 | 0.1166 | 0.6505 | 0.1292 | 0.5357 | 0.5680 | 0.5292 |
| enhanced-selective-fusion-strict | 0.4992 | 0.4855 | 0.9805 | 0.0671 | 0.6495 | 0.1151 | 0.5238 | 0.5951 | 0.5874 |
| baseline-pdg-word2vec-strict | 0.5153 | 0.4940 | 0.9320 | 0.1399 | 0.6457 | 0.1168 | 0.5360 | 0.5702 | 0.5333 |
| baseline-cfg-word2vec-strict | 0.5046 | 0.4884 | 0.9515 | 0.1020 | 0.6454 | 0.1004 | 0.5267 | 0.5910 | 0.5770 |
| baseline-cfg-codebert-strict | 0.4739 | 0.4735 | 0.9838 | 0.0146 | 0.6393 | -0.0065 | 0.4992 | 0.4704 | 0.4736 |
| baseline-pdg-codebert-strict | 0.4739 | 0.4734 | 0.9806 | 0.0175 | 0.6386 | -0.0072 | 0.4990 | 0.4733 | 0.4592 |
| baseline-ast-codebert-strict | 0.4847 | 0.4773 | 0.9191 | 0.0933 | 0.6283 | 0.0219 | 0.5062 | 0.5098 | 0.4805 |

这个结果说明，当前收益最明确的仍然是 **CPG 结构视图增强与语义融合**。slice fusion 在 F1、ROC-AUC、MCC 上都优于常规 baseline，但它仍然有明显的高 recall、低 specificity 倾向。

### RAMP 没有成为 F1 主胜者，但改善了误报控制和排序行为

RAMP 组实验的核心不是 F1 单点胜出，而是观察 replay/ranking 是否能改变模型的风险排序和误报行为。

| run | accuracy | precision | recall | specificity | f1 | mcc | balanced_accuracy | roc_auc | pr_auc | threshold | best_epoch |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ramp-E0-strict | 0.5469 | 0.5152 | 0.7143 | 0.3965 | 0.5986 | 0.1164 | 0.5554 | 0.6037 | 0.6134 | 0.4914 | 19 |
| ramp-E1-strict | 0.5054 | 0.4864 | 0.8117 | 0.2303 | 0.6083 | 0.0515 | 0.5210 | 0.5760 | 0.5811 | 0.2672 | 23 |
| ramp-E2-strict | 0.5591 | 0.6364 | 0.1591 | 0.9184 | 0.2545 | 0.1198 | 0.5387 | 0.5097 | 0.5319 | 0.5785 | 8 |
| ramp-E3-strict | 0.5438 | 0.7895 | 0.0487 | 0.9883 | 0.0917 | 0.1099 | 0.5185 | 0.5840 | 0.5775 | 0.5873 | 5 |
| ramp-E4-strict | 0.5699 | 0.5543 | 0.4643 | 0.6647 | 0.5053 | 0.1317 | 0.5645 | 0.5989 | 0.6041 | 0.5278 | 19 |
| ramp-warmup-strict | 0.5741 | 0.5529 | 0.5277 | 0.6158 | 0.5400 | 0.1440 | 0.5718 | 0.5738 | 0.5563 | 0.4692 | 1 |

RAMP 的主要观察如下：

- `ramp-E0-strict` 的 PR-AUC 最高，达到 0.6134，说明 CE-only RAMP setting 已经能改善正类排序
- `ramp-E4-strict` 在 accuracy、specificity、balanced accuracy、PR-AUC 上表现较好，但 recall 降到 0.4643，导致 F1 低于主结果
- `ramp-E3-strict` 极端保守，precision 达到 0.7895，但 recall 只有 0.0487，说明 motif-matched replay 在当前阈值策略下会强烈压低正类召回
- `ramp-warmup-strict` 的 balanced accuracy 最高，但 ROC-AUC 和 PR-AUC 不强，说明它更像是阈值行为较均衡，而不是排序质量最强

因此，RAMP 目前不能写成“全面优于 fusion”。更准确的结论是：**RAMP 已经能改变误报/召回折中，并对 PR-AUC、specificity、balanced accuracy 有帮助，但还没有转化为端到端 F1 的主胜者。**

### 弱基线说明浅层结构信号已经很强

弱基线只使用 API、motif、scale、relation 等检索特征，但 test ROC-AUC 已经在 0.535 到 0.551 之间：

| group | test_roc_auc | test_pr_auc | val_roc_auc | val_pr_auc |
| --- | --- | --- | --- | --- |
| api | 0.5354 | 0.5048 | 0.5034 | 0.4857 |
| motif | 0.5512 | 0.5535 | 0.5378 | 0.5243 |
| scale | 0.5510 | 0.5377 | 0.5311 | 0.5148 |
| relation | 0.5491 | 0.5298 | 0.5090 | 0.4980 |

这说明数据里存在明显的浅层结构/模式先验。深度模型超过弱基线的幅度不是碾压式的，因此后续写作中应避免过强表述。更稳妥的说法是：**增强模型在 strict split 上能综合利用结构和语义信号，但数据本身的可分性仍然有限。**

## RAMP-E4 专项分析

### E4 的输入和训练设置

`ramp-E4-strict` 使用的是当前最完整的 RAMP 输入组合：

- 数据划分：`strict`
- 图视图：`core-cpg`
- 模型：`SelectiveFusionCPG(use_semantics=True)`
- 节点语义：CodeBERT node embeddings
- 函数语义：CodeBERT function features
- 结构输入：node type、edge relation type
- warmup：共享 `ramp-warmup-strict` checkpoint
- hard-negative bank：7374 对 positive-negative pairs
- mining strategy：`motif_matched`
- mining weights：motif 0.4、structure 0.3、scale 0.15、false-positive probability 0.15
- replay loss：`lambda_replay=0.5`
- ranking loss：`lambda_rank=0.25`
- checkpoint metric：MCC
- threshold strategy：validation MCC

需要注意，E4 复用了 E3 的 static bank。也就是说，E3 和 E4 的核心差异不是 hard negatives 换了，而是 E4 打开了 pair ranking loss。

### E4 hard-negative bank 的审计结果

当前 `pair_audit_strict_E3.json` 抽样 100 对 pair。由于 E4 复用 E3 bank，该审计也可以作为 E4 bank 的代表性检查：

| field | count | mean | median | min | max |
| --- | --- | --- | --- | --- | --- |
| pair_score | 100 | 0.7618 | 0.7827 | 0.4642 | 0.8814 |
| false_positive_probability | 100 | 0.4660 | 0.4691 | 0.3855 | 0.5097 |
| motif_similarity | 100 | 0.7458 | 0.8165 | 0.0000 | 1.0000 |
| structure_similarity | 100 | 0.9871 | 0.9990 | 0.8331 | 1.0000 |
| scale_similarity | 100 | 0.6499 | 0.6703 | 0.2793 | 0.9190 |

bank 的结构相似度非常高，motif 相似度也偏高。这符合 E3/E4 的设计目标：构造“看起来很像漏洞”的负样本，用于 replay 和 ranking。

### E4 attention 可视化发现

已生成 RAMP-E4 attention dashboard：

- [Attention dashboard](../../outputs/reports/attention/ramp-E4-strict/index.html)
- [Attention overview](../../outputs/reports/attention/ramp-E4-strict/attention_overview.png)
- [Line-level attention CSV](../../outputs/reports/attention/ramp-E4-strict/line_attention_top.csv)

E4 的 attention 映射到源码行后，最常被关注的危险模式包括：

- buffer/array 写入：`dst[2*i] = ...`、`buf[i] = '\0'`
- 指针和 stride 更新：`buf += ...`、`ptr += stride`
- 内存拷贝：`memcpy(...)`
- 队列和状态更新：`QUEUE_INCR(...)`、`hs->n--`
- bitmask 状态机：`hs->kbd.modifiers |= ...`、`hs->kbd.modifiers ^= ...`
- 解析器状态推进：`sscanf(...)`、`strlen(...)`、`*map = next`
- 等待循环/状态轮询：`qtest_memread(...)`、`usleep(...)`、`while (...)`

高风险 predicted-positive 样本的 top attention 行示例：

| sample | label | probability | attention | source_line | source_text |
| --- | --- | --- | --- | --- | --- |
| 3468_1 | 1 | 0.940 | 0.697 | 7 | `slot = hs->head & QUEUE_MASK; QUEUE_INCR(hs->head); hs->n--;` |
| 2939_1 | 1 | 0.911 | 0.682 | 132 | `s->rl_table_index = decode012(&s->gb);` |
| 780_1 | 1 | 0.905 | 0.680 | 242 | `for (x = 0; x < avctx->height; x++) {` |
| 4349_1 | 1 | 0.904 | 0.636 | 74 | `} else {` |
| 3142_1 | 1 | 0.849 | 0.580 | 27 | `dst[2*i] = (b&0x1F) \| ((g&0x3F)<<5) \| ((r&0x1F)<<11);` |
| 621_1 | 1 | 0.846 | 0.459 | 27 | `buf[i] = '\0';` |
| 5858_1 | 1 | 0.846 | 0.587 | 27 | `dst[2*i] = (b&0x1F) \| ((g&0x1F)<<5) \| ((r&0x1F)<<10);` |
| 6269_1 | 1 | 0.842 | 0.346 | 1 | `static inline void RENAME(rgb24to15)(const uint8_t *src, uint8_t *dst, unsigned src_size)` |
| 1760_0 | 0 | 0.827 | 0.556 | 209 | `usleep(10 * 1000);` |
| 4865_1 | 1 | 0.827 | 0.361 | 1 | `static inline void RENAME(yuv2packed2)(SwsContext *c, uint16_t *buf0, uint16_t *buf1, uint` |

`1760_0` 是一个高置信误报。它的 attention 集中在 `qtest_memread`、`usleep` 和 `while (dest_byte_a == dest_byte_b)` 这类状态轮询代码上。这说明 E4 容易把“内存读取 + 等待循环 + 状态变化检测”识别为危险模式，即使该样本标签为 normal。

## 模型设计层面的判断

当前 `SelectiveFusionCPG` 已经输入了较完整的工程侧信息，包括 CPG 图结构、CodeBERT 节点语义、函数语义、node type、edge relation type，以及 RAMP 的 hard-negative pairs。也就是说，**在当前简化 GNN 框架下，继续简单堆同类输入的空间已经不大。**

但这不等于模型设计已经接近 SOTA。当前模型仍然比较简单：

- 2 层 `RGCNConv`
- hidden size 128
- attention-weighted graph pooling
- frozen CodeBERT embeddings
- graph-level 二分类
- 没有 line/statement-level auxiliary supervision
- 没有 Graph Transformer/HGT/RGAT 级别的复杂关系建模
- 没有端到端 Code LM fine-tuning 或 adapter fusion

因此，后续提升更可能来自以下方向：

- 做 `hidden_dim=256` 的容量 sweep，验证当前模型是否 underfit
- 将 RGCN 升级为 HGT/RGAT/TransformerConv，增强关系类型建模
- 加入 line/statement-level auxiliary loss，让 attention 不只是后验解释
- 将 GNN 作为 candidate ranker，再接规则/检索/LLM verifier 做二阶段重排
- 对 RAMP 的 threshold calibration 做单独实验，避免 E3/E4 过度保守

## 当前产物索引

主要结果文件：

- [summary.csv](../../outputs/reports/summary.csv)
- [weak_baselines_strict_core-cpg.json](../../outputs/reports/weak_baselines_strict_core-cpg.json)
- [pair_audit_strict_E3.json](../../outputs/reports/pair_audit_strict_E3.json)
- [ramp-E4 metrics](../../outputs/runs/ramp-E4-strict/metrics.json)
- [ramp-E4 strategy](../../outputs/runs/ramp-E4-strict/ramp_strategy.json)
- [ramp-E4 attention dashboard](../../outputs/reports/attention/ramp-E4-strict/index.html)
- [ramp-E4 line attention CSV](../../outputs/reports/attention/ramp-E4-strict/line_attention_top.csv)

可复现命令：

```powershell
conda run -n EIT python -m cpg_vuln summarize
conda run -n EIT python -m cpg_vuln visualize-attention --run ramp-E4-strict --top-samples 24 --top-lines 10 --context 3
```

## 最终表述建议

论文或汇报中建议采用以下结论边界：

> 当前最强主结果是 `enhanced-slice-fusion-strict`，说明 CPG 结构增强和语义融合仍然是最可靠收益来源。RAMP-E4 没有在 F1 上超过主模型，但它改善了 specificity、balanced accuracy、PR-AUC 和误报控制，说明 hard-negative replay 与 ranking loss 能改变模型的风险排序行为。E4 attention 显示模型主要关注 buffer/index/state 相关代码行，包括数组写入、指针更新、内存拷贝、bitmask 状态机和解析器状态推进。后续工作应从模型架构、监督粒度和阈值校准入手，而不是继续简单堆输入特征。

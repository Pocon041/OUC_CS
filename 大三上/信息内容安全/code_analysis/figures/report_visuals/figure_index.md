# Report visualization index

All figures are exported as PNG, SVG, and PDF. Markdown uses PNG; paper drafts should prefer PDF or SVG.

- `01_method_evolution_paths.png` / `.svg` / `.pdf`: 方法路线图：图方法从 CPG+CodeBERT 逐步扩展到关系建模、分支诊断、门控更新和 Slice-MIL；RawCode-MIL 则作为不构造中间表示的端到端对照。
- `02_metric_f1_mcc_ppr_tradeoff.png` / `.svg` / `.pdf`: F1-MCC-PPR 权衡图：点越大表示 PPR 越高；RAMP-v2A 同时保持最高 F1 与最高 MCC，因此比仅追求 Recall 的方案更稳健。
- `03_precision_recall_balance.png` / `.svg` / `.pdf`: Precision-Recall 平衡图：Gated 的 Recall 最高，但 Precision 下降，说明高召回并不等价于更可靠的漏洞判别。
- `04_ppr_against_test_prevalence.png` / `.svg` / `.pdf`: PPR 与测试集真实正类比例对比：所有方法都偏向预测正类，Gated 偏差最大，这是固定 0.5 阈值下必须报告 PPR 的原因。
- `05_confusion_matrix_ramp_v2a.png` / `.svg` / `.pdf`: RAMP-v2A 测试集混淆矩阵：在固定 0.5 阈值下，模型仍有较多 FP，但相对其他方法保持了更好的 F1/MCC 综合平衡。
- `06_threshold_choice_pathology.png` / `.svg` / `.pdf`: 阈值选择诊断图：验证集最优 F1 阈值会把测试集 PPR 推到 0.95 左右，因此本报告坚持固定 0.5 阈值评价。
- `07_score_distribution_ramp_v2a.png` / `.svg` / `.pdf`: RAMP-v2A 概率分布图：正负样本分数重叠明显，解释了为什么固定阈值下 Precision、MCC 和 PPR 都需要同时观察。
- `08_training_loss_normalized.png` / `.svg` / `.pdf`: 归一化训练损失曲线：多数图方法的 loss 下降幅度有限，说明当前表示的可分性不足，而不是简单多训几个 epoch 就能解决。
- `09_checkpoint_ppr_guardrail.png` / `.svg` / `.pdf`: checkpoint 保护带诊断：当验证集 PPR 过高或过低时，即使 F1 看起来更高，也会被排除，避免选择全正类倾向的模型。
- `10_gated_internal_statistics.png` / `.svg` / `.pdf`: Gated RGCN 内部门控统计：图消息没有完全关闭，但该门控发生在关系聚合之后，因此无法解释为关系级噪声抑制。
- `11_slice_mil_fusion_weights.png` / `.svg` / `.pdf`: Slice-MIL 融合权重图：slice 分支权重约 0.029，说明当前局部证据分支尚未真正主导最终决策。
- `12_slice_candidate_funnel.png` / `.svg` / `.pdf`: Slice-MIL 候选漏斗图：测试样本平均约 130 个候选节点只保留 top-3，策略非常激进，解释了局部证据学习不稳定的风险。
- `13_rawcode_chunk_attention.png` / `.svg` / `.pdf`: RawCode-MIL chunk 证据图：两个窗口权重几乎相等，说明端到端模型能给出函数级信号，但局部定位粒度明显弱于 CPG 行级证据。
- `14_attention_tp_780_1_memory_copy.png` / `.svg` / `.pdf`: TP 局部证据图：模型在 780_1 中关注循环、memcpy、指针推进和 stride，符合典型内存访问风险模式。
- `15_attention_fp_1760_0_runtime_wait.png` / `.svg` / `.pdf`: FP 局部证据图：安全样本中的等待、内存读取和资源释放语句被赋予高权重，说明模型会把工程性同步/释放逻辑误判为风险证据。
- `16_attention_fn_247_1_state_copy.png` / `.svg` / `.pdf`: FN 局部证据图：模型确实关注结构体字段复制和 memcpy，但概率未越过判别边界，说明局部证据强度与函数级标签之间仍存在弱监督落差。
- `17_attention_tn_6260_0_range_check.png` / `.svg` / `.pdf`: TN 局部证据图：低风险样本主要关注函数签名和边界检查返回语句，模型给出低概率，有助于解释安全样本的判别模式。
- `18_attention_keyword_mix.png` / `.svg` / `.pdf`: Top-3 attention 行的语义类别分布：模型大量关注 buffer/index 和 copy/API 相关代码，这支持图方法确实在捕获局部程序操作信号。
- `19_attention_outcome_category_mix.png` / `.svg` / `.pdf`: 不同预测结果的 attention 类别组成：FP 中 runtime/wait 与资源释放类语句占比较高，可解释部分误报来自安全工程代码的风险形态相似性。

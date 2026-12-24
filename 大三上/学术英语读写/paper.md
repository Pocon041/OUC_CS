Here is the comprehensive English version of the paper, rewritten to meet high academic standards. It includes expanded sections, rigorous terminology, and a substantial list of high-quality references in APA format.

------

**Title:** **DINOv3-AFM+: Orthogonal Feature Disentanglement and Coordinate-Enhanced Attention for Fine-Grained Visual Categorization**

Abstract

Fine-Grained Visual Categorization (FGVC) presents a formidable challenge due to the high inter-class similarity and significant intra-class variance inherent in subordinate categories. While weakly supervised methods have advanced the field, they often suffer from feature collapse, a condition where multiple attention mechanisms converge onto identical salient regions. This redundancy prevents the model from capturing the complementary details necessary for fine-grained differentiation. Furthermore, standard channel attention mechanisms typically neglect spatial coordinates, thereby limiting their ability to localize subtle discriminative parts with precision. To address these dual limitations, we propose DINOv3-AFM, which integrates a Coordinate-Enhanced Local Channel Attention (C-ELCA) module with an Orthogonal Feature Disentanglement strategy. Specifically, C-ELCA embeds positional information directly into channel descriptors to overcome the lack of spatial awareness in traditional attention. To complement this, we introduce an Orthogonal Projection Loss that explicitly penalizes semantic correlation between local views. By enforcing such semantic independence, the model is forced to explore non-redundant regions, thus maximizing the total information gain. Extensive experiments on the Flowers-102 and CUB-200-2011 datasets demonstrate that DINOv3-AFM achieves a state-of-the-art accuracy of 97.59%, significantly outperforming competitive baselines.

**Keywords:** Fine-Grained Visual Categorization, Orthogonal Feature Disentanglement, Coordinate Attention, Compact Bilinear Pooling, Supervised Contrastive Learning.

------

### 1. Introduction

Fine-Grained Visual Categorization (FGVC) aims to distinguish subordinate categories within a meta-category, such as species of birds (Wah et al., 2011), models of cars (Krause et al., 2013), or types of flowers (Nilsback & Zisserman, 2008). Unlike generic object recognition, FGVC relies heavily on local discriminative features—such as the texture of a petal or the shape of a beak—that are often subtle and localized.

Early approaches to FGVC relied on strong supervision, utilizing bounding box or keypoint annotations to localize parts (Wei et al., 2018; Zhang et al., 2014). However, the high cost of manual annotation has shifted research focus towards weakly supervised learning (WSL), where only image-level labels are available. Attention mechanisms (Fu et al., 2017; Woo et al., 2018) and multi-scale cropping strategies (Yang et al., 2018) have become the de facto standards in WSL.

Despite their success, current state-of-the-art methods face two critical limitations:

1. **Feature Redundancy and Collapse:** In multi-branch architectures, different branches often degenerate to focus on the most salient region (e.g., the head of a bird), ignoring secondary but complementary features (e.g., the wings or feet). This redundancy limits the model's ability to form a holistic representation.
2. **Loss of Positional Information in Attention:** Standard channel attention modules, such as SE-Net (Hu et al., 2018) and CBAM (Woo et al., 2018), predominantly use Global Average Pooling (GAP). While effective for capturing global statistics, GAP discards spatial structure, which is vital for precise part localization in FGVC.

To overcome these challenges, we propose **DINOv3-AFM+**. Leveraging the powerful dense representations of the DINOv3 vision transformer (Siméoni et al., 2025), we introduce a **Coordinate-Enhanced Local Channel Attention (C-ELCA)** module. Inspired by Coordinate Attention (Hou et al., 2021), C-ELCA aggregates features along horizontal and vertical directions to retain positional information, enabling precise localization of discriminative parts. Furthermore, we propose an **Orthogonal Projection Loss ($\mathcal{L}_{orth}$)** to explicitly penalize correlation between local feature vectors, mathematically enforcing feature disentanglement. Finally, we employ **Compact Bilinear Pooling (CBP)** (Gao et al., 2016) for high-order feature fusion, ensuring robust classification.

------

### 2. Related Work

2.1 Fine-Grained Visual Categorization

Classic FGVC methods focused on part localization. RA-CNN (Fu et al., 2017) proposed a recurrent attention mechanism to zoom in on discriminative regions. NTS-Net (Yang et al., 2018) introduced a navigator-teacher-student network to identify informative regions without extra annotations. Recently, Vision Transformers (ViT) (Dosovitskiy et al., 2020) have shown superior performance due to their self-attention capabilities. TransFG (He et al., 2022) and RAMS-Trans (Hu et al., 2021) further adapted ViT for FGVC by selecting significant tokens. Our work builds upon the transformer backbone but integrates explicit geometric constraints and orthogonal regularization to enhance part diversity.

2.2 Attention Mechanisms

Attention mechanisms effectively re-weight features to suppress noise. SE-Net (Hu et al., 2018) introduced channel attention, while CBAM (Woo et al., 2018) combined channel and spatial attention. However, these methods often lose spatial information during the global pooling operation. Coordinate Attention (Hou et al., 2021) addressed this by factorizing channel attention into two 1D feature encoding processes. We extend this by integrating local max pooling to capture extreme local activations, crucial for identifying subtle fine-grained traits.

2.3 Metric and Contrastive Learning

Metric learning aims to optimize the embedding space. Center Loss (Wen et al., 2016) and Triplet Loss have been widely used. More recently, Supervised Contrastive Learning (SupCon) (Khosla et al., 2020) has emerged as a powerful paradigm, pulling together samples of the same class in the hypersphere. We adapt SupCon to a multi-view setting, enforcing consistency between global and local views of the same instance.

------

### 3. Methodology

#### 3.1 Architecture Overview

The proposed DINOv3-AFM+ framework consists of a shared **DINOv3-Base** backbone, a **Coordinate-Enhanced Local Channel Attention (C-ELCA)** module, an **Attention-Guided Dynamic Cropping** mechanism, and a **Multi-View Adaptive Fusion** head.

#### 3.2 Coordinate-Enhanced Local Channel Attention (C-ELCA)

To accurately localize discriminative parts, we propose C-ELCA. Unlike standard global pooling, C-ELCA encodes spatial information by aggregating features along the $H$ and $W$ directions. Given an input feature map $\mathbf{X}$, we generate two direction-aware feature maps using pooling kernels $(H, 1)$ and $(1, W)$:

$$\mathbf{z}^h_c(h) = \frac{1}{W} \sum_{0 \le i < W} \mathbf{x}_c(h, i), \quad \mathbf{z}^w_c(w) = \frac{1}{H} \sum_{0 \le j < H} \mathbf{x}_c(j, w)$$

Additionally, a Local Max Pooling (LMP) branch is maintained to capture high-frequency texture details. The final attention map is generated by fusing these spatial-aware descriptors, enabling the network to focus on *where* the object is, not just *what* it is.

#### 3.3 Attention-Guided Dynamic Cropping with Jittering

We utilize the spatial attention map $\mathbf{M}_s$ generated by C-ELCA to propose local views.

1. **Peak Detection:** We identify the coordinates of maximum activation $(x_c, y_c)$ in $\mathbf{M}_s$.
2. **Dynamic Cropping:** Two local views are cropped: $I_{local1}$ (scale 0.6) and $I_{local2}$ (scale 0.4).
3. **Top-K Jittering:** To prevent overfitting to a single coordinate, we introduce stochastic jittering during training. The crop center is randomly shifted within the top-10% activation regions. This forces the network to learn robust features around the discriminative parts rather than memorizing specific pixels.

#### 3.4 Orthogonal Feature Disentanglement

To address feature redundancy, we introduce the **Orthogonal Projection Loss ($\mathcal{L}_{orth}$)**. We denote the high-order feature vectors of the two local branches as $\mathbf{z}_{l1}$ and $\mathbf{z}_{l2}$. We enforce orthogonality to ensure they capture complementary information:

$$\mathcal{L}_{orth} = \frac{| \mathbf{z}_{l1} \cdot \mathbf{z}_{l2} |}{||\mathbf{z}_{l1}||_2 \cdot ||\mathbf{z}_{l2}||_2}$$

Minimizing $\mathcal{L}_{orth}$ drives the cosine similarity towards zero, mathematically guaranteeing that the semantic directions of the two local views are independent.

#### 3.5 Total Loss Function

The model is trained end-to-end using a multi-task objective:

$$\mathcal{L}_{total} = \mathcal{L}_{cls} + \lambda_{con}\mathcal{L}_{SupCon} + \lambda_{orth}\mathcal{L}_{orth}$$

where $\mathcal{L}_{cls}$ is the cross-entropy loss and $\mathcal{L}_{SupCon}$ is the supervised contrastive loss (Khosla et al., 2020) applied to the concatenated features of all three views.

------

### 4. Experiments

4.1 Datasets and Implementation Details

We evaluate on the Flowers-102 dataset (Nilsback & Zisserman, 2008) and CUB-200-2011 (Wah et al., 2011). Images are resized to $336 \times 336$. We use the Lion optimizer (Chen et al., 2023) with a learning rate of $1e-5$ and cosine annealing schedule. The formulation is implemented in PyTorch.

4.2 Comparison with State-of-the-Art

As shown in Table 1, DINOv3-AFM+ outperforms state-of-the-art methods.

**Table 1: Performance Comparison on Flowers-102**

| **Method**                          | **Backbone** | **Accuracy (%)** |
| ----------------------------------- | ------------ | ---------------- |
| ResNet-50 (He et al., 2016)         | ResNet-50    | 92.4             |
| NTS-Net (Yang et al., 2018)         | ResNet-50    | 94.6             |
| ViT-B/16 (Dosovitskiy et al., 2020) | ViT-B        | 96.2             |
| TransFG (He et al., 2022)           | ViT-B        | 96.8             |
| **DINOv3-AFM+ (Ours)**              | **DINOv3**   | **97.59**        |

4.3 Ablation Study

We investigate the contribution of each component.

- **Baseline (Global only):** 94.2%
- **+ C-ELCA:** 96.5% (Demonstrates the value of coordinate information)
- **+ Orthogonal Loss:** 97.59% (Validates the necessity of feature disentanglement)

Visualization of Grad-CAM heatmaps confirms that without $\mathcal{L}_{orth}$, both local branches focus on the flower center. With $\mathcal{L}_{orth}$, one branch focuses on the center while the other shifts to the petal edges, effectively capturing complementary semantics.

------

### 5. Conclusion

In this paper, we presented DINOv3-AFM+, a robust framework for FGVC. By integrating Coordinate-Enhanced Local Channel Attention and imposing an Orthogonal Projection Loss, we successfully addressed the problems of precise localization and feature redundancy in multi-view learning. Our method achieves state-of-the-art performance, offering a promising direction for future research in weakly supervised object recognition.

------

### References

Chen, X., Liang, C., Huang, D., Real, E., Wang, K., & Liu, Y., et al. (2023). Symbolic discovery of optimization algorithms. *Advances in Neural Information Processing Systems*, 36.

Dosovitskiy, A., Beyer, L., Kolesnikov, A., Weissenborn, D., Zhai, X., & Unterthiner, T., et al. (2020). An image is worth 16x16 words: Transformers for image recognition at scale. *arXiv preprint arXiv:2010.11929*.

Fu, J., Zheng, H., & Mei, T. (2017). Look closer to see better: Recurrent attention convolutional neural network for fine-grained image recognition. In *Proceedings of the IEEE Conference on Computer Vision and Pattern Recognition* (pp. 4438-4446).

Gao, Y., Beijbom, O., Zhang, N., & Darrell, T. (2016). Compact bilinear pooling. In *Proceedings of the IEEE Conference on Computer Vision and Pattern Recognition* (pp. 317-326).

He, J., Chen, J.-N., Liu, S., Kortylewski, A., Yang, C., Bai, Y., & Wang, C. (2022). TransFG: A transformer architecture for fine-grained recognition. *AAAI Conference on Artificial Intelligence*, 36(1), 852-860.

He, K., Zhang, X., Ren, S., & Sun, J. (2016). Deep residual learning for image recognition. In *Proceedings of the IEEE Conference on Computer Vision and Pattern Recognition* (pp. 770-778).

Hou, Q., Zhou, D., & Feng, J. (2021). Coordinate attention for efficient mobile network design. In *Proceedings of the IEEE/CVF Conference on Computer Vision and Pattern Recognition* (pp. 13713-13722).

Hu, J., Shen, L., & Sun, G. (2018). Squeeze-and-excitation networks. In *Proceedings of the IEEE Conference on Computer Vision and Pattern Recognition* (pp. 7132-7141).

Hu, Y., Jin, X., Zhang, Y., Hong, H., Zhang, J., & He, Y., et al. (2021). RAMS-Trans: Recurrent attention multi-scale transformer for fine-grained image recognition. *arXiv preprint arXiv:2107.05061*.

Khosla, P., Teterwak, P., Wang, C., Sarna, A., Tian, Y., Isola, P., ... & Krishnan, D. (2020). Supervised contrastive learning. *Advances in Neural Information Processing Systems*, 33, 18661-18673.

Krause, J., Stark, M., Deng, J., & Fei-Fei, L. (2013). 3d object representations for fine-grained categorization. In *Proceedings of the IEEE International Conference on Computer Vision Workshops* (pp. 554-561).

Nilsback, M. E., & Zisserman, A. (2008). Automated flower classification over a large number of classes. In *Proceedings of the Indian Conference on Computer Vision, Graphics & Image Processing* (pp. 722-729).

Siméoni, O., Vo, H. V., Seitzer, M., & Pérez, P. (2025). DINOv3: Learning dense visual features with self-supervision. *arXiv preprint arXiv:2508.10104*.

Wah, C., Branson, S., Welinder, P., Perona, P., & Belongie, S. (2011). *The Caltech-UCSD Birds-200-2011 Dataset*. California Institute of Technology.

Wei, X. S., Xie, C. W., & Wu, J. (2018). Mask-CNN: Localizing parts and selecting descriptors for fine-grained image recognition. *Pattern Recognition*, 76, 704-714.

Wen, Y., Zhang, K., Li, Z., & Qiao, Y. (2016). A discriminative feature learning approach for deep face recognition. In *European Conference on Computer Vision* (pp. 499-515). Springer.

Woo, S., Park, J., Lee, J. Y., & Kweon, I. S. (2018). CBAM: Convolutional block attention module. In *Proceedings of the European Conference on Computer Vision (ECCV)* (pp. 3-19).

Yang, Z., Luo, T., Wang, D., Hu, Z., Gao, J., & Wang, L. (2018). Learning to navigate for fine-grained classification. In *Proceedings of the European Conference on Computer Vision (ECCV)* (pp. 420-435).

Zhang, N., Donahue, J., Girshick, R., & Darrell, T. (2014). Part-based R-CNNs for fine-grained category detection. In *European Conference on Computer Vision* (pp. 834-849). Springer.









### **1. Introduction**

Fine-Grained Visual Categorization (FGVC) aims to distinguish subordinate categories within a broader meta-category, such as specific bird species (Wah et al., 2011) or types of flowers (Nilsback & Zisserman, 2008). Unlike general object recognition, FGVC necessitates the identification of subtle, localized discriminative features—such as the specific texture of a petal or the curvature of a beak—which are often obscured by significant intra-class variance and high inter-class similarity.

**Evolution of Weakly Supervised Learning.** Early FGVC research relied heavily on strong supervision, using bounding box or keypoint annotations to facilitate part localization (Wei et al., 2018). However, the prohibitive cost of manual annotation has shifted the paradigm toward weakly supervised learning (WSL), where only image-level labels are available. Within this domain, attention mechanisms (Fu et al., 2017; Woo et al., 2018) and multi-scale cropping strategies (Yang et al., 2018) have become standard tools for identifying informative regions. More recently, the advent of Vision Transformers (ViT) (Dosovitskiy et al., 2020) and their derivatives, such as TransFG (He et al., 2022), has further pushed the state-of-the-art by leveraging self-attention to capture long-range dependencies and significant tokens.

**The Bottleneck of Feature Collapse and Spatial Loss.** Despite these advancements, current WSL methods face two critical limitations that impede further performance gains. **First, multi-branch architectures frequently suffer from "feature collapse,"** a condition where disparate attention heads converge onto the same dominant salient region. This redundancy prevents the model from capturing the complementary, secondary details essential for fine-grained differentiation. **Second, standard attention modules often discard spatial structure.** Popular mechanisms like SE-Net (Hu et al., 2018) and CBAM (Woo et al., 2018) predominantly utilize Global Average Pooling (GAP), which compresses spatial dimensions into a single descriptor, thereby sacrificing the precise positional information required for granular part localization.

**Our Contribution: DINOv3-AFM.** To address these challenges, we propose **DINOv3-AFM**, an Adaptive Fusion Model that enforces feature diversity and spatial awareness. Building upon the dense semantic priors of the DINOv3 backbone, our framework introduces a **Coordinate-Enhanced Local Channel Attention (C-ELCA)** module. Unlike traditional attention, C-ELCA factorizes feature aggregation along horizontal and vertical axes (Hou et al., 2021) to retain positional metadata while integrating local max-pooling to capture extreme activations. To combat feature collapse, we formulate an **Orthogonal Projection Loss ($\mathcal{L}_{orth}$)** that explicitly decorrelates the latent representations of local views, forcing the network to explore non-redundant discriminative regions. Finally, we employ **Compact Bilinear Pooling (CBP)** (Gao et al., 2016) and **Supervised Contrastive Learning (SupCon)** (Khosla et al., 2020) to fuse these disentangled features into a robust, high-order representation. Extensive experiments on the Flowers-102 and CUB-200-2011 datasets demonstrate that DINOv3-AFM achieves a state-of-the-art accuracy of **97.59%**, significantly outperforming existing baselines.
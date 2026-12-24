LBP（普通）+DCT(低频)



![image-20260113183927180](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260113183927180.png)

74维度

19s

=== SVM 每类准确率 ===
Deepfakes (0): 0.4650
Face2Face (1): 0.1750
FaceAPP (2): 1.0000
FaceSwap (3): 0.3500
NeuralTextures (4): 0.1950

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.4370

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.2375
Face2Face (1): 0.0400
FaceAPP (2): 0.9975
FaceSwap (3): 0.1400
NeuralTextures (4): 0.0625

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.2955

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.5350
Face2Face (1): 0.3025
FaceAPP (2): 0.9950
FaceSwap (3): 0.3950
NeuralTextures (4): 0.3950

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.5245





LBP（多尺度） + DCT（低频）

![image-20260113184155110](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260113184155110.png)

128d

43s

=== SVM 每类准确率 ===
Deepfakes (0): 0.4450
Face2Face (1): 0.2325
FaceAPP (2): 1.0000
FaceSwap (3): 0.3500
NeuralTextures (4): 0.2550

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.4565

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.2525
Face2Face (1): 0.0750
FaceAPP (2): 0.9975
FaceSwap (3): 0.1425
NeuralTextures (4): 0.1100

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.3155

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.5425
Face2Face (1): 0.3200
FaceAPP (2): 1.0000
FaceSwap (3): 0.4400
NeuralTextures (4): 0.4175

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.5440







LBP（块级多尺度） + DCT（低频）

![image-20260113203056244](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260113203056244.png)

100%|██████████████████████████████████████████████████████████| 10000/10000 [01:51<00:00, 89.73it/s]
 加载完成: 10000 张图像, 每个样本 512 维特征
 训练 SVM 中...
 评估 SVM ...

=== SVM 每类准确率 ===
Deepfakes (0): 0.6575
Face2Face (1): 0.5250
FaceAPP (2): 1.0000
FaceSwap (3): 0.6150
NeuralTextures (4): 0.5025

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.6600

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.5800
Face2Face (1): 0.2925
FaceAPP (2): 0.9950
FaceSwap (3): 0.6250
NeuralTextures (4): 0.3825

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.5750

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.6725
Face2Face (1): 0.5375
FaceAPP (2): 1.0000
FaceSwap (3): 0.6900
NeuralTextures (4): 0.5100

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.6820





LBP(普通) + DCT(高频)

![image-20260114085402737](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260114085402737.png)



=== SVM 每类准确率 ===
Deepfakes (0): 0.5175
Face2Face (1): 0.3950
FaceAPP (2): 0.9975
FaceSwap (3): 0.4075
NeuralTextures (4): 0.3350

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.5305

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.2625
Face2Face (1): 0.0275
FaceAPP (2): 1.0000
FaceSwap (3): 0.0925
NeuralTextures (4): 0.0450

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.2855

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.5325
Face2Face (1): 0.3750
FaceAPP (2): 0.9975
FaceSwap (3): 0.4075
NeuralTextures (4): 0.3675

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.5360



LBP（多尺度） +  DCT（高频）

604维特征

![image-20260114091739179](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260114091739179.png)

=== SVM 每类准确率 ===
Deepfakes (0): 0.5250
Face2Face (1): 0.3975
FaceAPP (2): 1.0000
FaceSwap (3): 0.3600
NeuralTextures (4): 0.3325

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.5230

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.2575
Face2Face (1): 0.0225
FaceAPP (2): 1.0000
FaceSwap (3): 0.1050
NeuralTextures (4): 0.0350

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.2840

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.5350
Face2Face (1): 0.3950
FaceAPP (2): 1.0000
FaceSwap (3): 0.4125
NeuralTextures (4): 0.3650

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.5415





LBP（块级多尺度） + DCT（高频） 

1024维特征

![image-20260114092242363](C:/Users/czh/AppData/Roaming/Typora/typora-user-images/image-20260114092242363.png)

=== SVM 每类准确率 ===
Deepfakes (0): 0.6325
Face2Face (1): 0.4975
FaceAPP (2): 1.0000
FaceSwap (3): 0.5450
NeuralTextures (4): 0.4225

=== SVM 平均准确率 ===
SVM Mean Accuracy: 0.6195

 训练 随机森林 中...
 评估 随机森林 ...

=== 随机森林 每类准确率 ===
Deepfakes (0): 0.5750
Face2Face (1): 0.2000
FaceAPP (2): 1.0000
FaceSwap (3): 0.5675
NeuralTextures (4): 0.3250

=== 随机森林 平均准确率 ===
RandomForest Mean Accuracy: 0.5335

 训练 逻辑回归 中...
 评估 逻辑回归 ...

=== 逻辑回归 每类准确率 ===
Deepfakes (0): 0.6450
Face2Face (1): 0.5100
FaceAPP (2): 0.9975
FaceSwap (3): 0.6350
NeuralTextures (4): 0.5050

=== 逻辑回归 平均准确率 ===
LogReg Mean Accuracy: 0.6585
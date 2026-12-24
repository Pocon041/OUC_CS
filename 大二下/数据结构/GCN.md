## GNN的流程

聚合 -> 更新 -> 循环

![image-20250605210235155](../AppData/Roaming/Typora/typora-user-images/image-20250605210235155.png)

节点右边代表有关系，节点的值代表特征

### 聚合

光靠单独的节点的特征，我们无法判断该节点的类别。我们可以通过有关系的节点，比如B、C、D来帮忙确认A的类别。

在图中，经过一次聚合，聚合得到的邻居信息N是
$$
\mathrm{N}=\,\,\mathrm{a}*(2,2,2,2,2)   +\,\,\mathrm{b}*(3,3,3,3,3)  +\,\, \mathrm{c}*(4,4,4,4,4)
$$
这个a,b,c（权重）可以通过模型训练来决定，也可以自己手动设置。这个权重代表节点之间的亲密程度。

总而言之，聚合过程就是让邻居的信息作为自己信息的补足。

### 更新

通过邻居信息的补足，我们更新A的信息
$$
A的信息=\sigma (\mathrm{W(}1,1,1,1)+\,\,\mathrm{\alpha}^*\mathrm{N))}
$$
其中σ是激活函数

W是模型需要训练的参数

α可以用attention，或者自定义一个常数

### 多层

A中有BCD的信息

B中有AC的信息

C中有ABDE的信息

D中有AC的信息

E中有C的信息

此时A聚合C的时候，C中有上一层聚合到的E的信息，所以这时A获得了二阶邻居E的特征

### 结果

通过聚合更新，到最后，我们能够得到每个结点的表达，也就是特征feature，此时可以直接拿去分类。这个时候我们可以计算loss，优化前面提到的W。

关联预测就最简单的方法两个结点的特征一拼，拿去做分类，一样的算loss，优化。

归根结底，GNN就是个提取特征的方法



## GCN在聚合的时候与GNN不同

我们上述提到，在聚合的时候，我们不好设定边的权重

GCN解决了这个问题

### 平均法

我们考虑：你的朋友的工资平均值是你的工资

<img src="../AppData/Roaming/Typora/typora-user-images/image-20250605212049663.png" alt="image-20250605212049663" style="zoom:50%;" />
$$
\begin{aligned}
	\mathrm{aggregate}\bigl( \boldsymbol{X}_{\boldsymbol{i}} \bigr) &=\mathbf{\Sigma }_{\mathrm{j}\in \mathrm{neighbor(i)}}\boldsymbol{A}_{\boldsymbol{ij}}\boldsymbol{X}_{\boldsymbol{j}}\\
	\mathrm{aggregate}\bigl( \boldsymbol{X}_{\boldsymbol{i}} \bigr) &=\boldsymbol{AX}\\
\end{aligned}
$$
但是这存在有添加闭环的问题。我们也要考虑自身的特征。对此我们添加一个自环，即 A 中加上一个对角线矩阵（单位矩阵）
$$
\begin{aligned}
	\mathrm{aggregate(X)}&=(\mathrm{A}+\mathrm{I)}X\\
	&=\mathrm{AX}+\mathrm{X}\\
	\mathrm{aggregate(X}_{\mathrm{i}})&=\sum_{j\in N}{\mathrm{A}_{ij}\mathrm{X}_j}+\mathrm{X}_i\\
\end{aligned}
$$
求平均过程如下：
$$
\begin{aligned}
	\boldsymbol{aggregate(X)}&=\hat{\boldsymbol{D}}^{-\boldsymbol{1}}\hat{\boldsymbol{A}}\boldsymbol{X}\\
	\boldsymbol{aggregate(X}_{\boldsymbol{i}}\boldsymbol{)}&=\mathbf{\Sigma }_{\boldsymbol{k}=\boldsymbol{1}}^{\boldsymbol{N}}\hat{\boldsymbol{D}}_{\boldsymbol{ik}}^{-\boldsymbol{1}}\mathbf{\Sigma }_{\boldsymbol{j}=\boldsymbol{1}}^{\boldsymbol{N}}\hat{\boldsymbol{A}}_{\boldsymbol{ij}}\boldsymbol{X}_{\boldsymbol{j}}\\
	&=\mathbf{\Sigma }_{\boldsymbol{j}=\boldsymbol{1}}^{\boldsymbol{N}}\hat{\boldsymbol{D}}_{\boldsymbol{ii}}^{-\boldsymbol{1}}\hat{\boldsymbol{A}}_{\boldsymbol{ij}}\boldsymbol{X}_{\boldsymbol{j}}\\
	&=\mathbf{\Sigma }_{\boldsymbol{j}=\boldsymbol{1}}^{\boldsymbol{N}}\frac{\hat{\boldsymbol{A}}_{\boldsymbol{ij}}}{\hat{\boldsymbol{D}}_{\boldsymbol{ii}}}\boldsymbol{X}_{\boldsymbol{j}}\\
	&=\mathbf{\Sigma }_{\boldsymbol{j}=\boldsymbol{1}}^{\boldsymbol{N}}\frac{\hat{\boldsymbol{A}}_{\boldsymbol{ij}}}{\mathbf{\Sigma }_{\boldsymbol{k}=\boldsymbol{1}}^{\boldsymbol{N}}\hat{\boldsymbol{A}}_{\boldsymbol{ik}}}\boldsymbol{X}_{\boldsymbol{j}}\\
\end{aligned}
$$
D是一个度矩阵。

分母是结点的度数，也就是说有多少个邻居。求和符号将每个邻居节点的信息补足累加。

#### 问题

![image-20250605213219487](../AppData/Roaming/Typora/typora-user-images/image-20250605213219487.png)

这里会把B的特征直接聚合到A中，这使得A带有过多B的特征。但实际上，A、B之间的距离很远。

### 解决方案

于是GCN解决了这个问题。
$$
H^{\left( l+1 \right)}=\sigma \bigl( \tilde{D}^{-\frac{1}{2}}\tilde{A}\tilde{D}^{-\frac{1}{2}}H^{\left( l \right)}W^{\left( l \right)} \bigr)
$$
我们需要理解

<img src="../AppData/Roaming/Typora/typora-user-images/image-20250605214259777.png" alt="image-20250605214259777" style="zoom:50%;" />

首先我们搞清楚这个A^~和D^~是什么

<img src="../AppData/Roaming/Typora/typora-user-images/image-20250605214322000.png" alt="image-20250605214322000" style="zoom:33%;" />

首先我们构建图的这个邻接矩阵，对A做聚合的时候要给A加上自环。D就是A的度矩阵

接下来我们看看等式右边是个啥

（对称归一化的拉普拉斯矩阵）

<img src="../AppData/Roaming/Typora/typora-user-images/image-20250605214651869.png" alt="image-20250605214651869" style="zoom:80%;" />

<img src="../AppData/Roaming/Typora/typora-user-images/image-20250605214517757.png" alt="image-20250605214517757" style="zoom:50%;" />

原来B完全聚合到A的时候，A发生失真。

现在我们假设A是 i 节点，B是 j 节点。那么Dii就是1，Djj就是11。这样成功增大了分母，解决了这种问题。

总结下来，GCN比起GNN，多了节点度数的对称归一化。
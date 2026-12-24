# Hash函数

## 定义

是一个高效的确定性函数，将一个长消息映射成固定长度的输出
$$
H；~M~\rightarrow~Y~~(|M| >> |Y|)
$$

- 输入称为“消息”
- 输出称为“散列值”（又称Hash值，消息摘要等）
- 设 Y={0,1}^n，称n为散列值的长度

## 碰撞的定义

Hash函数的 H 的碰撞是指一对消息m0, m1 属于 m， 使得H(m0) = H(m1) , 但m0 不等于 m1

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250407092713297.png" alt="image-20250407092713297" style="zoom:33%;" />

（抽屉原理可得）

## Hash函数的安全性

### 原像稳固

#### 定义

给定散列值y，要找到一个消息m，并且H(m) = y是计算上不可行的

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250407092910203.png" alt="image-20250407092910203" style="zoom: 33%;" />

满足该性质的Hash函数称为“**单向的**” 或 “**原像稳固的**”

### 第二原像稳固

<font color='blue'>给定一个消息</font>，要找到另一个消息，使得两个消息的散列值相同是计算上不可行的

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250407093031309.png" alt="image-20250407093031309" style="zoom:33%;" />

满足该性质的Hash函数称为“**第二原像稳固的**”

### 碰撞稳固

<font color='blue'>找到一对消息</font>，使得两个消息的散列值相同时不可行的

满足该性质的Hash函数称为“**碰撞稳固的**”

### 一个安全的的Hash函数应该满足以下三个性质

- 原像稳固的（单向性）
- 第二原像稳固的（弱抗碰撞性）
- 碰撞稳固的（强抗碰撞性）

### 抗碰撞Hash函数

- 设 H 是 Hash函数，如果所有高效的攻击者 A 能够找到碰撞的概率是可忽略的，则称 H 为 抗碰撞Hash函数 

- 具有的性质：碰撞稳固、第二原像稳固

- 虽然定义中并未说明，但实际应用中的抗碰撞Hash函数也同时设计成原像稳固的。例如：SHA-256，SHA3-256 等



- 如果Hash函数 H 设计得“好”，对给定m，要想求得相应的散列值，必须通过计算H(m)才行。
- 如果想绕过 H，采用其他方法求出散列值是计算上不可行的。即使在已知若干散列值H(m1),H(m2),…的情况下，仍是如此。

```
因此，我们有

H(m1)+H(m2)≠H(m1+m2)

H(m1)H(m2)≠H(m1m2)
```



# 生日攻击

通过生日悖论我们得出，碰撞攻击的成功概率p>1/2时，有

![image-20250407100424628](../../../AppData/Roaming/Typora/typora-user-images/image-20250407100424628.png)

于是生日攻击告诉我们，攻击的时间复杂度时O(2^{n/2})

<font color='red'>要想达到O(2n) 安全性，选择的抗碰撞Hash函数的散列值长度应该是2n-bits。</font>



# 经典算法

## MD5

## SHA系列

不再建议使用MD5，SHA-0，SHA-1。且使用SHA2时，建议使用SHA-512/224、SHA-512/256



# Merkle-Damgard 迭代技术

大多数使用的抗碰撞Hash函数都是采用迭代技术构造的

### 定义

利用处理<font color='blue'>短消息</font>的<font color='red'>抗碰撞Hash函数</font>。通过<font color='blue'>迭代</font>技术，构造可以处理<font color='blue'>长消息</font>的<font color='red'>抗碰撞Hash函数</font>。

### 实现

![image-20250409102834486](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409102834486.png)

- 消息分组 m = m[0]||…||m[L]，m[i]∈X
- 用PB填充最后一个分组
- Hi= h(m[i-1], Hi-1)，其中 H0=IV
- 散列值 H(m) = HL

#### 定理

如果压缩函数 h 是碰撞稳固的，MD迭代技术构造的H是抗碰撞Hash函数

## Davies-Mayer压缩函数

![image-20250409103533012](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409103533012.png)

#### 定理

如果E是一个随机置换（PRP），找到 h 碰撞的时间复杂度是O(2^{n/2})

#### 例题

![image-20250409104627505](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409104627505.png)

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409104632656.png" alt="image-20250409104632656" style="zoom:40%;" />

```
E(m0,H0) = E(m1,H1)
所以选第一个
```



# 消息认证码MAC

### 数据完整性

如果传输/存储的消息被篡改，怎么能知道呢？

- 使用“数据完整性技术”

消息发生改变时，可以检查出来

### 实例研究

某公司为防范订单 m 遭恶意篡改，

- 先用抗碰撞Hash函数（如 SHA3-256）计算 H(m)，
- 再将之与订单一起发送 [m,H(m)]。

设接收方收到的订单为m’，

- 他们先计算 H(m’)，.
- 若与收到的散列值相同，则确信订单未被篡改。

 问此方法是否行得通？为什么？

```
不行，因为攻击者可以先伪造订单，再计算假订单的散列值
```

问题关键：<font color='red'>Hash函数没有密钥</font>。给定消息，任何人都可以计算散列值

所以如果设计一个带密钥的算法，就可以抵抗伪造

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409105140254.png" alt="image-20250409105140254" style="zoom: 33%;" />



# MAC

消息认证码（MAC）是实现数据完整性的重要工具
$$
MAC:~ K \times M \to T
$$
其中 m ∈M 称为“消息”，t ∈ T 称为“MAC”

t也可以看作是tag的缩写

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409105715404.png" alt="image-20250409105715404" style="zoom:33%;" />

## MAC的安全性

- ##### 攻击者攻击能力

  - 选择消息攻击：攻击者选择消息，可以获得相应的MAC

- ##### 攻击者攻击目的

  - 存在性伪造：伪造一对新的信息/MAC

MAC安全性（直觉）

- 攻击者不能为一个新消息产生有效的MAC
- 给定消息/MAC，攻击者不能为消息产生另一个有效的MAC

### 安全模型

![image-20250409110122926](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250409110122926.png)

### 定义（安全的MAC）

一个MAC算法是安全的，则对于任意高效的攻击者A，他在上述安全模型中伪造成功的概率
$$
Adv:= Pr[A伪造成功]
$$
是可忽略的

#### 例题1

![image-20250414092929086](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414092929086.png)
$$
Adv = \frac{1}{2}
$$


#### 例题2

![image-20250414093051453](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414093051453.png)
$$
Adv = \frac{1}{2^5}
$$

### PRF-based MACs

![image-20250414093315291](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414093315291.png)

![image-20250414093320954](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414093320954.png)

#### 定理

**只要<font color='red'>|Y|足够大</font>，则<font color='red'>安全的PRF => 安全的MAC</font>**

如基于AES可构造输出为128-bit的MAC

#### 截取问题

从PRF-based MAC 的输出中**<font color='red'>截取 w-bit 作为新的MAC</font>，其仍是<font color='red'>安全</font>的**

​    … 只要<font color='red'> **1/2^w 是可忽略**</font>的  (如 w >= 64)



### Small-MAC => Big-MAC

如何利用处理短消息的MAC构造可以处理长消息的MAC

- 基于CBC模式：**CBC-MAC**
- 基于抗碰撞Hash函数：**HMAC**

两种方法都是<font color='red'>将处理短消息的 PRF</font> (如 AES) <font color='red'>改造成可以处理长消息的 PRF</font>



# CBC-MAC

![image-20250414093758666](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414093758666.png)

**<font color='red'>只对定长消息是安全的</font>**。如果允许处理变长消息，就不安全

- 只要攻击者获得单分组消息 m 的MAC：t = MAC(k, m)
- 然后计算 m’= m || (t ⨁ m)，对应的MAC仍是t
- 易知 MAC(k, m’) = MAC(k, m || (t ⨁ m)) = MAC(k, t ⨁ (t ⨁ m)) = MAC(k, m) = t 

## 如何让CBC-MAC对于变长消息抗伪造

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414094230069.png" alt="image-20250414094230069" style="zoom: 33%;" />

### 再加密

-  MAC((k, k’), m)=F (k’, CBC-MAC(k,m))

如果消息不是分组的整数倍，需要填充。

### 填充

#### 填充0（不安全）

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414094413249.png" alt="image-20250414094413249" style="zoom:50%;" />

#### <font color='red'>**ISO填充方法**</font>

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414095055754.png" alt="image-20250414095055754" style="zoom: 33%;" />

![image-20250414094439236](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414094439236.png)

![image-20250414094443731](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414094443731.png)



### ISO标准的CBC-MAC

![image-20250414094516719](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414094516719.png)

# HMAC



# 消息认证

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250414095226277.png" alt="image-20250414095226277" style="zoom:50%;" />

### 消息认证的主要目标

- <font color='red'>完整性</font>（消息是否被改动过）
- <font color='red'>真实性</font>（消息是否是指定发送者送来的）

前情回顾：

- 机密性：CPA安全性。只能抵抗窃听
- 完整性：CMA下存在性不可伪造。

> CPA安全性不能保证主动攻击下的安全性。要防止篡改只能使用下面两种方法之一
>
> - 只需要完整性：完整性技术。如MAC，数字签名
> - 同时需要机密性和完整性：<font color='red'>认证加密</font>



# 认证加密


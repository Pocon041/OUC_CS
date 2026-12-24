## 已知明文攻击/穷举攻击

- 给定明密文对，找到密钥 k



## 中间相遇攻击（MMA）

- Meet-in-the-middle attack

![image-20250427205046528](../../../../AppData/Roaming/Typora/typora-user-images/image-20250427205046528.png)

## 选择明文攻击（CPA）

- 可以获得选择的一个或多个明文对应的密文

![image-20250427205953535](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250427205953535.png)

![image-20250427210009188](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250427210009188.png)

## 选择消息攻击（CMA）

- 攻击者不能为一个新消息产生有效的MAC
- 给定 (m’,t’)，攻击者甚至不能为m’产生另一个有效的MAC t，t ≠ t’ 

![image-20250427215005479](../../../../AppData/Roaming/Typora/typora-user-images/image-20250427215005479.png)

- 只要找到 <font color='red'>新的m或新的t</font> ， 形成对，即可



## 选择密文攻击（CCA）

![image-20250427221358058](../../../../AppData/Roaming/Typora/typora-user-images/image-20250427221358058.png)



## 中间人攻击（Man-in-the-Middle Attack）

![image-20250429135822777](https://cdn.jsdelivr.net/gh/Pocon041/blogimage@main/image-20250429135822777.png)

需要对交换的数据进行认证，以使通信双方知道到底在和谁进行密钥交换
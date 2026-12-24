# KMP算法

## 前缀函数

### 公式

$$
\pi [i]=\max_{k=0...i} \{k:s[0...k-1]=s[i-(k-1)...i]\}
$$

### 直观

对于下方字符串

```
abcabcd
```

$$Π[0]$$ = 0	a

$$Π[1]$$ = 0	ab

$$Π[2]$$ = 0	abc

$$Π[3]$$ = 1	abca	    有一对相等的真前缀和真后缀：a

$$Π[4]$$ = 2	abcab	  有一对相等的真前缀和真后缀：ab

$$Π[5]$$ = 3	abcabc	有一对相等的真前缀和真后缀：abc

$$Π[6]$$ = 0	abcabcd	

所以上述字符串的前缀函数为

```
[0,0,0,1,2,3,0]
```

同理可得字符串 `aabaaab` 的前缀函数为 `[0,1,0,1,2,2,3]`

### 算法

#### 朴素算法

```c++
vector<int> prefix_function(string s) {
  int n = (int)s.length();
  vector<int> pi(n);
  for (int i = 1; i < n; i++)
    for (int j = i; j >= 0; j--)
      if (s.substr(0, j) == s.substr(i - j + 1, j)) {
        pi[i] = j;
        break;
      }
  return pi;
}
```

#### 第一个优化

```c++
 j=i => j=pi[i-1]+1
```

因为前缀函数的值要么增加一，要么维持不变，要么减少

> 每次向后多探一个数，如果这个数相同，那么新的$$Π$$自增

#### 第二个优化

![img](https://oi-wiki.org/string/images/prefix_str_1.svg)

优先找最长长度（黄色的部分相同，即Π自增），接着找第二长度

![img](https://oi-wiki.org/string/images/prefix_str_2.svg)

第二长度j有以下的性质

> [前缀函数计算（参考OIWIKI）](https://www.bilibili.com/video/BV1LT411Y7Ge?t=635.9)
>
> [图解next数组计算](https://www.bilibili.com/video/BV1AY4y157yL?t=367.2)

$$
 \boldsymbol{s}[0...\boldsymbol{j}-1]=\boldsymbol{s}[\boldsymbol{i}-\boldsymbol{j}+1...\boldsymbol{i}]=\boldsymbol{s}[\pi [\boldsymbol{i}]-\boldsymbol{j}...\pi [\boldsymbol{i}]-1]
$$

图示如下

![img](https://oi-wiki.org/string/images/prefix_str_3.svg)

> 思路为：
>
> 当第i项目不匹配时，考虑第二长度。
>
> 由于前缀的前缀是后缀的后缀，所以我们在真前缀中寻找共同的前后缀。而左边的前后缀我们已经计算过了，直接查表得到前缀函数值为1.
>
> 于是我们只需要比较 s[1] 是否等于 s[i] 即可。

![image-20250808140700945](https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20250808140700945.png)

最终算法为

```c++
vector<int> prefix_function(string s) {
  int n = (int)s.length();
  vector<int> pi(n);
  for (int i = 1; i < n; i++) {
    int j = pi[i - 1];
    while (j > 0 && s[i] != s[j]) j = pi[j - 1];
    if (s[i] == s[j]) j++;
    pi[i] = j;
  }
  return pi;
}
```

## KMP算法

```c++
vector<int> find_occurrences(string text, string pattern) {
  string cur = pattern + '#' + text;
  int sz1 = text.size(), sz2 = pattern.size();
  vector<int> v;
  vector<int> lps = prefix_function(cur);
  for (int i = sz2 + 1; i <= sz1 + sz2; i++) {
    if (lps[i] == sz2) v.push_back(i - 2 * sz2);
  }
  return v;
}
```





## 例题

[KMP求最小循环节](https://www.luogu.com.cn/problem/P4391)
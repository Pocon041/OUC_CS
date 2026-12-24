## 赛前准备

```c++
void fast_io(){
	ios_base::sync_with_stdio(false);
	cin.tie(NULL);
	cout.tie(NULL);
}

typedef long long ll;
typedef pair<int,int> pii;
typedef vector<int> vi;
```





## 背包问题

27th_2	何以包邮?	https://sim.csp.thusaac.com/contest/27/problem/1

37th_2	机器人饲养指南	https://sim.csp.thusaac.com/contest/37/problem/1

#### 暴力枚举

##### DFS回溯法求子集

```c++
void backTrace(int start, vector<int>& nums, vector<int>& path, vector<vector<int>>& ans){
    ans.push_back(path);
    
    for(int i=start;i<nums.size();i++){
        path.push_back(nums[i]);
        backTrace(i+1,nums,path,ans);
        path.pop_back();
    }
}

vector<vector<int>> findSubset(vector<int> nums){
    vector<vector<int>> res;
    vector<int> path;
    backTrace(0,nums,path,res);
    return res;
	
}
```

#### 动态规划

1. 找到价值，负载，背包容量
2. 思考每轮决策
3. 找出最优子结构，得出状态转移方程
4. 确定边界条件和状态转移顺序

背包问题对应定义：

- 背包容量：背包能承受的最大重量
- 物品：可以选择放入或者不放入背包的东西

##### 0-1背包问题

```c++
/* 0-1 背包：动态规划 */
int knapsackDP(vector<int> &wgt, vector<int> &val, int cap) {
    int n = wgt.size();
    // 初始化 dp 表
    vector<vector<int>> dp(n + 1, vector<int>(cap + 1, 0));
    // 状态转移
    for (int i = 1; i <= n; i++) {
        for (int c = 1; c <= cap; c++) {
            if (wgt[i - 1] > c) {
                // 若超过背包容量，则不选物品 i
                dp[i][c] = dp[i - 1][c];
            } else {
                // 不选和选物品 i 这两种方案的较大值
                dp[i][c] = max(dp[i - 1][c], dp[i - 1][c - wgt[i - 1]] + val[i - 1]);
            }
        }
    }
    return dp[n][cap];
}
```

每个状态由正上方或左上方转移而来，我们可以进行空间优化，只使用一维数组

```c++
/* 0-1 背包：空间优化后的动态规划 */
int knapsackDPComp(vector<int> &wgt, vector<int> &val, int cap) {
    int n = wgt.size();
    // 初始化 dp 表
    vector<int> dp(cap + 1, 0);
    // 状态转移
    for (int i = 1; i <= n; i++) {
        // 倒序遍历
        for (int c = cap; c >= 1; c--) {
            if (wgt[i - 1] <= c) {
                // 不选和选物品 i 这两种方案的较大值
                dp[c] = max(dp[c], dp[c - wgt[i - 1]] + val[i - 1]);
            }
        }
    }
    return dp[cap];
}
```

###### 例题：何以包邮？

背包容量：无上限（书本总费用）

负载：书本价格

价值：书本价格

约束条件：包邮费

要求不重复选取书本，挑出能满足包邮的最小书本价格总和。

```c++
long long dp[32][300005] = {0};
int item[32];
int main()
{
    int n, x;
    cin >> n >> x;
    for (int i = 0; i < n; i++){
        cin >> item[i];
    }
    int up = accumulate(item, item+n, 0);
    for (int i = 0; i < n; i++){
        for (int j = 0; j <= up; j++){
            dp[i+1][j] = max(dp[i][j], dp[i][j-item[i]] + item[i]);
        }
    }
    for (int j = x; j <= up; j++){
        if (dp[n][j] == j){
            cout << j;
            break;
        }
    }
    return 0;
}
```

可以简化成一维bool数组，第二层循环逆向，范围从up到item[i]，步长为1。如果容量j和item[i]相同的时候，bool[j] = true

```c++
int price[1000] = {0};
int main(){
    int n,x;
    cin>>n>>x;
    int sum = 0;
    for(int i=0;i<n;i++){
        cin>>price[i];
        sum += price[i];
    }
    vector<bool> dp(sum+1,false);
    dp[0] = true;
    for(int i=0;i<n;i++){
        for(int j=sum;j>=price[i];j--){
            if(dp[j-price[i]]){
                dp[j] = true;
            }
        }
    }
    for(int i=x;i<=sum;i++){
        if(dp[i]){
            cout<<i<<endl;
            break;
        }
    }
    return 0;
}
```

##### 完全背包问题

唯一区别：将物品i放入背包后，仍然可以从前 i  个物品中选择

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20250916144030994.png" alt="image-20250916144030994" style="zoom:50%;" />

也就是说，每次只从正上方或者左边转移而来。

```c++
/* 完全背包：动态规划 */
int unboundedKnapsackDP(vector<int> &wgt, vector<int> &val, int cap) {
    int n = wgt.size();
    // 初始化 dp 表
    vector<vector<int>> dp(n + 1, vector<int>(cap + 1, 0));
    // 状态转移
    for (int i = 1; i <= n; i++) {
        for (int c = 1; c <= cap; c++) {
            if (wgt[i - 1] > c) {
                // 若超过背包容量，则不选物品 i
                dp[i][c] = dp[i - 1][c];
            } else {
                // 不选和选物品 i 这两种方案的较大值
                dp[i][c] = max(dp[i - 1][c], dp[i][c - wgt[i - 1]] + val[i - 1]);
            }
        }
    }
    return dp[n][cap];
}
```

同样也可以优化空间，并且第二次遍历是正向的

```c++
/* 完全背包：空间优化后的动态规划 */
int unboundedKnapsackDPComp(vector<int> &wgt, vector<int> &val, int cap) {
    int n = wgt.size();
    // 初始化 dp 表
    vector<int> dp(cap + 1, 0);
    // 状态转移
    for (int i = 1; i <= n; i++) {
        for (int c = 1; c <= cap; c++) {
            if (wgt[i - 1] > c) {
                // 若超过背包容量，则不选物品 i
                dp[c] = dp[c];
            } else {
                // 不选和选物品 i 这两种方案的较大值
                dp[c] = max(dp[c], dp[c - wgt[i - 1]] + val[i - 1]);
            }
        }
    }
    return dp[cap];
}
```

###### 例题：机器人饲养指南

背包容量：总苹果数

物品：每天投喂的苹果数

物品负载：每天投喂的苹果数

物品价值：苹果数对应的快乐值

```c++
int dp[100010]={0};
int a[110]={0};
int main(){
	int n,m;
	cin>>n>>m;
	for(int i=1;i<=m;i++){
		cin>>a[i];
	}
    //这里先遍历物品，再遍历容量，一般背包问题是这样
    /*
    for (int i = 1; i <= m; i++) {  // 遍历物品（投喂数量1~m）
		for (int j = i; j <= n; j++) {  // 遍历容量（总苹果数）
			dp[j] = max(dp[j], dp[j-i] + a[i]);
		}
	}
    */
    //这里i先遍历容量，再遍历物品（每天投喂的苹果数量）
	for(int i=1;i<=n;i++){
		for(int j=1;j<=i&&j<=m;j++){
			dp[i]=max(dp[i-j]+a[j],dp[i]);
		}
	}
	cout<<dp[n];

	return 0;
}
```

注意这里先遍历每天投喂数量的话，要记得遍历苹果总数时要从投喂数量开始，不然会发生数组越界。（实际上dp表这一块也都是0）

如果考虑先遍历容量，那么 j 的含义是最后一天投喂的数量。

##### 找零问题

###### 最少数量

物品：硬币

物品重量：硬币面值

背包容量：目标金额

优化目标：最小化物品数量

```c++
/* 零钱兑换：动态规划 */
int coinChangeDP(vector<int> &coins, int amt) {
    int n = coins.size();
    int MAX = amt + 1;
    // 初始化 dp 表
    vector<vector<int>> dp(n + 1, vector<int>(amt + 1, 0));
    // 状态转移：首行首列
    for (int a = 1; a <= amt; a++) {
        dp[0][a] = MAX;
    }
    // 状态转移：其余行和列
    for (int i = 1; i <= n; i++) {
        for (int a = 1; a <= amt; a++) {
            if (coins[i - 1] > a) {
                // 若超过目标金额，则不选硬币 i
                dp[i][a] = dp[i - 1][a];
            } else {
                // 不选和选硬币 i 这两种方案的较小值
                dp[i][a] = min(dp[i - 1][a], dp[i][a - coins[i - 1]] + 1);
            }
        }
    }
    return dp[n][amt] != MAX ? dp[n][amt] : -1;
}
```

状态从正上方或者左方（减去当前面值）转移而来。

###### 组合数量

```c++
/* 零钱兑换 II：动态规划 */
int coinChangeIIDP(vector<int> &coins, int amt) {
    int n = coins.size();
    // 初始化 dp 表
    vector<vector<int>> dp(n + 1, vector<int>(amt + 1, 0));
    // 初始化首列
    for (int i = 0; i <= n; i++) {
        dp[i][0] = 1;
    }
    // 状态转移
    for (int i = 1; i <= n; i++) {
        for (int a = 1; a <= amt; a++) {
            if (coins[i - 1] > a) {
                // 若超过目标金额，则不选硬币 i
                dp[i][a] = dp[i - 1][a];
            } else {
                // 不选和选硬币 i 这两种方案之和
                dp[i][a] = dp[i - 1][a] + dp[i][a - coins[i - 1]];
            }
        }
    }
    return dp[n][amt];
}
```



## 前缀与差分

#### 前缀和数组

##### 一维数组中的前缀和

用于计算某个区间的和

```c++
// 存储着所有同学的分数
int[] scores = new int[]{...};
// 试卷满分 100 分
int[] count = new int[100 + 1];
// 记录每个分数有几个同学
for (int score : scores) {
    count[score]++;
}
// 构造前缀和数组
for (int i = 1; i < count.length; i++) {
    count[i] = count[i] + count[i-1];
}
// 利用 count 这个前缀和数组进行分数段查询
// 查询分数在 [80, 90] 之间的同学有多少人
int result = count[90] - count[80];
```

##### 二维矩阵中的前缀和

```c++
vector<vector<int>> presum;
NumMatrix(vector<vector<int>>& matrix) {
    //...presum.resize，n是行，m是列
    for(int i=1;i<=n;i++){
        for(int j=1; j<=m; j++){
            presum[i][j] = presum[i][j-1] + presum[i-1][j] + matrix[i-1][j-1] - presum[i-1][j-1];
        }
    }
}
int sumRegion(int row1, int col1, int row2, int col2) {
    int sum = presum[row2+1][col2+1] - presum[row2+1][col1] - presum[row1][col2+1] + presum[row1][col1];
    return sum;
}
```

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/5.jpeg" alt="img" style="zoom:33%;" />

##### 经典例题

[P1147 连续自然数和 - 洛谷](https://www.luogu.com.cn/problem/P1147)	基础的题目，以 l 和 r 为区间进行遍历，区间和小于目标则r++，反之l++。如果恰好等于区间和 则l r都++（区间向右平移）

[P2697 宝石串 - 洛谷](https://www.luogu.com.cn/problem/P2697)	注意为了避免数组下标溢出，所有下标加上字符串长度的pad（1000000）

#### 差分数组

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/3.jpeg" alt="img" style="zoom:33%;" />

首先让`diff[0] = nums[0]`

闭区间[a,b]中增加 inc， 则 `diff[a] += inc`;   `diff[min(b+1,diff.size()-1)] += inc`;



## DFS与BFS

### BFS

##### 算法模板

```c++
vector<int> graph[N];
int dist[N];

void bfs(int start) {
    memset(dist, -1, sizeof(dist));
    queue<int> q;
    
    q.push(start);
    dist[start] = 0;
    
    while (!q.empty()) {
        int u = q.front();	q.pop();
        for (int v : graph[u]) {
            if (dist[v] == -1) { // 如果未访问过
                dist[v] = dist[u] + 1;
                q.push(v);
            }
        }
    }
}
```

##### 应用场景

- 树的层次遍历

  - 使用队列存储每层的节点。在处理每一层之前，先记录该层的节点数量。处理完当前所有节点后，再处理下一层。

  ```c++
  vector<vector<int>> levelOrder(TreeNode* root) {
      vector<vector<int>> ans;
      if(!root){
          return ans;
      }
      queue<TreeNode*> q;
      q.push(root);
      while(!q.empty()){
          int currentSize = q.size();
          ans.push_back(vector<int>());
          for(int i=1; i<=currentSize; i++){
              auto node = q.front(); q.pop();
              ans.back().push_back(node->val);
              if(node->left) q.push(node->left);
              if(node->right) q.push(node->right);
          }
      }
      return ans;
  }
  ```

- 图的遍历和搜索

  - 经典例题——走马

  ```c++
  int dx[N] = {-2,-1,1,2,2,1,-1,-2};
  int dy[N] = {1,2,2,1,-1,-2,-2,-1};
  bool vis[100][100];
  typedef struct{
      int x,y,step = 0;
  }Loc;
  
  int main(){
      int n,k,x,y;
      int count = 0;
    	cin>>n>>k>>x>>y;
      queue<Loc> que;
      que.push({x,y,0});
      vis[x][y] = true;
      count++;
      while(!que.empty()){
          Loc p = que.front(); que.pop();   
          if(p.step >= k)	continue;      
  		for(int i=0; i<N; i++){
              int nx = p.x + dx[i];
              int ny = p.y + dy[i];
              if(check(nx,ny,n) && !vis[nx][ny]){
                  vis[nx][ny] = true;
                  que.push({nx,ny,p.step + 1});
                  count++;
              }
          }
      }
      printf("%d",count);
      return 0;
  }
  ```

- 状态转换问题 - 寻找最短路径

- 多源BFS

##### 实现框架

1. 初始化队列和访问标记
2. 处理当前层的节点
3. 生成下一层的节点
4. 记录必要的信息（层数，路径等）

### DFS

##### 核心特征

- 递归性
  - 问题可以分解成子问题
  - 子问题的解决方案和原问题相同
  - 有明确的终止条件
- 回溯性
  - 当前路径不同时，返回上一步
  - 尝试其他可能的选择
  - 记录和恢复状态
- 完整性
  - 保证访问所有可能的路径
  - 不会重复访问节点
  - 一定能找到解（如果存在）

##### 算法模板

```c++
vector<int> graph[N];
bool visited[N];

void dfs(int u) {
    visited[u] = true;
    // 对节点u的操作
    for (int v : graph[u]) {
        if (!visited[v]) {
            dfs(v);
        }
    }
}
```

#### DFS处理网格问题

##### 岛屿数量问题	[岛屿问题Ⅰ](https://leetcode.cn/problems/number-of-islands/solutions/13103/dao-yu-shu-liang-by-leetcode/?source=vscode)

```c++
void dfs(vector<vector<char>>& grid, int x, int y){
    int m = grid.size();
    int n = grid[0].size();
    if(x<0 || x>=m || y<0 || y>=n) return;
    if(grid[x][y] != '1') return;
    grid[x][y] = '2';
    dfs(grid,x-1,y);
    dfs(grid,x,y+1);
    dfs(grid,x+1,y);
    dfs(grid,x,y-1);
}

int numIslands(vector<vector<char>>& grid) {
    int m = grid.size();
    int n = grid[0].size();
    int cnt = 0;
    for(int i=0;i<m;i++){
        for(int j=0;j<n;j++){
            if(grid[i][j] == '1'){
                dfs(grid,i,j);
                cnt++;
            } 
        }
    }
    return cnt;
}
```

同样也可以使用BFS

```c++
int numIslands(vector<vector<char>>& grid) {
    int dx[4] = {0,1,0,-1};
    int dy[4] = {1,0,-1,0};
    int m = grid.size();
    int n = grid[0].size();
    int count = 0;
    queue<pair<int,int>> q;
    for(int i=0; i<m; i++){
        for(int j=0; j<n; j++){
            if(grid[i][j] == '1'){
                grid[i][j] = '0';
                count++;
                q.push({i,j});

                while(!q.empty()){
                    auto p = q.front(); q.pop();
                    for(int k=0;k<4;k++){
                        int nx = p.first +dx[k];
                        int ny = p.second+dy[k];
                        if(0<=nx && nx<m && 0<=ny && ny<n && grid[nx][ny] == '1'){
                            q.push({nx,ny});
                            grid[nx][ny] = '0';
                        }
                    }
                }
            }
        }
    }
    return count;
}
```

#### DFS求解回溯问题

##### 模板

```
void backtracking(参数) {
    if (终止条件) {
        存放结果;
        return;
    }
    for (选择 : 本层集合中的元素) {
        处理节点;
        backtracking(路径, 选择列表); // 递归
        撤销处理; // 回溯
    }
}
```

##### 排列问题

```c++
vector<int> nums = {1,2,3};
vector<int> path;
vector<vector<int>> res;
vector<bool> used(nums.size(),false);

void backTrack(vector<int>& nums, vector<bool>& used){
    if(path.size() == nums.size()){		//终止条件
        res.push_back(path);			//存放结果
        return;
    }
    for(int i=0; i<nums.size(); i++){
        if(used[i]) continue;
        path.push_back(nums[i]);		//处理节点
        used[i] = true;
        backTrack(nums,used);			//递归
        path.pop_back();				//回溯
        used[i] = false;		
    }
}
```

##### 组合问题

```c++

vector<int> nums = {1,2,3,4};
vector<int> path;
vector<vector<int>> res;

void backTrack(int n, int k, int startIndex){
    if(path.size() == k){		//终止条件
        res.push_back(path);	//存放结果
        return;
    }

    for(int i=startIndex; i<n-(k-path.size())+1; i++){
        path.push_back(nums[i]);
        backTrack(n,k,i+1);
        path.pop_back();
    }
}
```

##### 子集问题（背包问题已写）



## 双指针

#### fast and slow

- 原地去重
- 原地去掉某一个元素

#### left and right

##### 相向而行

- 二分查找

```c++
int binarySearch(vector<int>& nums, int target) {
    // 一左一右两个指针相向而行
    int left = 0, right = nums.size() - 1;
    while(left <= right) {
        int mid = (right + left) / 2;
        if(nums[mid] == target)
            return mid; 
        else if (nums[mid] < target)
            left = mid + 1; 
        else if (nums[mid] > target)
            right = mid - 1;
    }
    return -1;
}
```

- 有序列表中两数之和等于某数

```c++
vector<int> twoSum(vector<int>& numbers, int target) {
        int left = 0, right = numbers.size() - 1;
        while (left < right) {
            int sum = numbers[left] + numbers[right];
            if (sum == target) {
                return vector<int>{left + 1, right + 1};
            } else if (sum < target) {
                left++;
            } else if (sum > target) {
                right--;
            }
        }
        return vector<int>{-1, -1};
    }
```

- 反转字符串
- 回文串判断

##### 背向而行

- 找到最长回文字串

```c++
string palindrome(string s, int l, int r){
    while(l>=0 && r<s.length() && s[l]==s[r]){
        l--;
        r++;
    }
    return s.substr(l+1,r-l-1);
}

string longestPalindrome(string s){
    string res = "";
    for(int i=0;i<s.length();i++){
        string s1 = palindrome(s,i,i);
        string s2 = palindrome(s,i,i+1);
        res = res.length() > s1.length() ? res : s1;
		res = res.length() > s2.length() ? res : s2;
    }
    return res;
}
```



## 滑动窗口

滑动窗口算法主要用来解决子数组问题，比如让你寻找符合某个条件的最长/最短子数组

#### 算法思路

- 初始化left right = 0，把索引左闭右开的空间 [left, right) 称为一个窗口
- 先扩大窗口，直到满足要求
- 再缩小窗口，直到不满足要求
- 重复以上两步，直到到达尽头

#### 算法框架

```c++
// 滑动窗口算法伪码框架
void slidingWindow(string s) {
    // 用合适的数据结构记录窗口中的数据，根据具体场景变通
    // 比如说，我想记录窗口中元素出现的次数，就用 map
    // 如果我想记录窗口中的元素和，就可以只用一个 int
    auto window = ...

    int left = 0, right = 0;
    while (right < s.size()) {
        // c 是将移入窗口的字符
        char c = s[right];
        window.add(c);
        // 增大窗口
        right++;

        // 进行窗口内数据的一系列更新
        ...

        // *** debug 输出的位置 ***
        printf("window: [%d, %d)\n", left, right);
        // 注意在最终的解法代码中不要 print
        // 因为 IO 操作很耗时，可能导致超时

        // 判断左侧窗口是否要收缩
        while (window needs shrink) {
            // d 是将移出窗口的字符
            char d = s[left];
            window.remove(d);
            // 缩小窗口
            left++;

            // 进行窗口内数据的一系列更新
            ...
        }
    }
}
```

#### 例题

##### 最小覆盖字串

```c++
class Solution {
public:
    string minWindow(string s, string t) {
        unordered_map<char, int> need, window;
        for (char c : t) {
            need[c]++;
        }
        int left = 0, right = 0;
        // 记录window中的字符满足need条件的字符个数
        int valid = 0;
        // 记录最小覆盖子串的起始索引及长度
        int start = 0, len = INT_MAX;
        while (right < s.size()) {
            // c 是将移入窗口的字符
            char c = s[right];
            // 扩大窗口
            right++;
            // 进行窗口内数据的一系列更新
            if (need.count(c)) {
                window[c]++;
                if (window[c] == need[c])
                    valid++;
            }
            // 判断左侧窗口是否要收缩
            while (valid == need.size()) {
                // 在这里更新最小覆盖子串
                if (right - left < len) {
                    start = left;
                    len = right - left;
                }
                // d 是将移出窗口的字符
                char d = s[left];
                // 缩小窗口
                left++;
                // 进行窗口内数据的一系列更新
                if (need.count(d)) {
                    if (window[d] == need[d])
                        valid--;
                    window[d]--;
                }
            }
        }
        // 返回最小覆盖子串
        return len == INT_MAX ? "" : s.substr(start, len);
    }
};
```

##### 字符串排列

```c++
class Solution {
public:
    // 判断 s 中是否存在 t 的排列
    bool checkInclusion(string t, string s) {
        unordered_map<char, int> need, window;
        for (char c : t) need[c]++;

        int left = 0, right = 0;
        int valid = 0;
        while (right < s.size()) {
            char c = s[right];
            right++;
            // 进行窗口内数据的一系列更新
            if (need.count(c)) {
                window[c]++;
                if (window[c] == need[c])
                    valid++;
            }

            // 判断左侧窗口是否要收缩
            while (right - left >= t.size()) {
                // 在这里判断是否找到了合法的子串
                if (valid == need.size())
                    return true;
                char d = s[left];
                left++;
                // 进行窗口内数据的一系列更新
                if (need.count(d)) {
                    if (window[d] == need[d])
                        valid--;
                    window[d]--;
                }
            }
        }
        // 未找到符合条件的子串
        return false;
    }
};
```

##### 找所有字母异位词

```c++
#include <vector>
#include <string>
#include <unordered_map>

using namespace std;

class Solution {
public:
    vector<int> findAnagrams(string s, string t) {
        unordered_map<char, int> need;
        unordered_map<char, int> window;
        for (char c : t) {
            need[c]++;
        }

        int left = 0, right = 0;
        int valid = 0;
        // 记录结果
        vector<int> res;
        while (right < s.size()) {
            char c = s[right];
            right++;
            // 进行窗口内数据的一系列更新
            if (need.count(c)) {
                window[c]++;
                if (window[c] == need[c]) {
                    valid++;
                }
            }
            // 判断左侧窗口是否要收缩
            while (right - left >= t.size()) {
                // 当窗口符合条件时，把起始索引加入 res
                if (valid == need.size()) {
                    res.push_back(left);
                }
                char d = s[left];
                left++;
                // 进行窗口内数据的一系列更新
                if (need.count(d)) {
                    if (window[d] == need[d]) {
                        valid--;
                    }
                    window[d]--;
                }
            }
        }
        return res;
    }
};
```

##### 最长无重复子串

```c++
class Solution {
public:
    int lengthOfLongestSubstring(string s) {
        unordered_map<char, int> window;

        int left = 0, right = 0;
        // 记录结果
        int res = 0;
        while (right < s.size()) {
            char c = s[right];
            right++;
            // 进行窗口内数据的一系列更新
            window[c]++;
            // 判断左侧窗口是否要收缩
            while (window[c] > 1) {
                char d = s[left];
                left++;
                // 进行窗口内数据的一系列更新
                window[d]--;
            }
            // 在这里更新答案
            res = max(res, right - left);
        }
        return res;
    }
};
```



## 贪心

[P5019 [NOIP 2018 提高组\] 铺设道路 - 洛谷](https://www.luogu.com.cn/problem/P5019)

```c++
int n,a[100005];
long long ans=0;
int main(){
	cin>>n;
	for(int i=1;i<=n;i++)     cin>>a[i];
	for(int i=2;i<=n;i++)     if(a[i]>a[i-1]) ans+=a[i]-a[i-1];
	cout<<ans+a[1];
	return 0;
}
```

<img src="https://img2018.cnblogs.com/blog/1340330/201908/1340330-20190815143119464-380537941.png" alt="img" style="zoom: 50%;" />

对大坑来说，小坑是送的

## STL应用与避坑

### vector

```c++
vector<int> v;
v.push_back(x);      // 尾部添加
v.pop_back();        // 尾部弹出
int val = v[i];      // 下标访问
int sz = v.size();   // 获取大小
v.clear();           // 清空
bool empty = v.empty(); // 判空
// 迭代器
auto it = v.begin(); // 指向第一个元素
v.erase(v.begin() + i); // 删除第i个元素
v.insert(v.begin() + i, x); // 在第i个位置插入x
sort(v.begin(), v.end()); // 排序
```

vector的初始化和resize

在进行二维vector的初始化时，我们可以采取

```c++
vector<vector<int>> M(m, vector<int>(n));
```

因为构造函数是深拷贝，每个一维的vector在构造的时候分配独立的内存。

但是如果是resize的话，如：

```c++
M.resize(p, vector<int>(q));	//错的错的错的错的错的错的
```

是错误的。resize的第二个参数是个默认值。正确的操作如下

```c++
vec.resize(new_rows);
for (auto& row : vec) {
    row.resize(new_cols);
}
```

~~当我没说，好像都可以。但是之前我用第一种方法有问题。~~

### priority_queue

优先队列

##### 定义

```c++
priority_queue<int> a; 	//大顶堆
//等同于 priority_queue<int, vector<int>, less<int> > a;

priority_queue<int, vector<int>, greater<int> > c;  //小顶堆
```

##### 输入

```c++
for (int i = 0; i < 5; i++) {
    a.push(i);
    c.push(i);
}
```

##### 输出

```c++
while (!a.empty()) {
    cout << a.top() << ' ';
    a.pop();
} 
/* 4 3 2 1 0 */

while (!c.empty()) {
    cout << c.top() << ' ';
    c.pop();
}
/* 0 1 2 3 4 */
```

##### 例题

###### 29th_2 垦田计划	[AcWing 5017. 垦田计划](https://www.acwing.com/solution/content/237691/)

```c++
priority_queue< pair<int,int> > q;
int min_day = 0;

int main(){
    int n,m,k;
    cin>>n>>m>>k;
    while(n--){
        int t,c;
        cin>>t>>c;
        q.push({t,c});
        min_day = max(min_day,t);
    }
    while(m>0 && min_day > k){
        auto p = q.top();   q.pop();
        if(p.first <= k) {
            min_day = k;
            break;
        }
        if(p.second > m){
            min_day = p.first;
            break;
        }
        p.first--;
        m -= p.second;
        q.push(p);
        //min_day = p.first;
        min_day = q.top().first;
    }
    cout<<min_day<<endl;
}
```

[NOIP 2004 提高组\] 合并果子 - 洛谷P1090](https://www.luogu.com.cn/problem/P1090)

[P1334 瑞瑞的木板 - 洛谷](https://www.luogu.com.cn/problem/P1334)

### set

```c++
set<int> s;
s.insert(x);          // 插入元素
s.erase(x);           // 删除值为x的元素
s.count(x);           // 返回x的数量 (set中为0或1)
auto it = s.find(x);  // 查找x, 返回迭代器, 找不到则返回s.end()
```

### map

```c++
map<string, int> m;
m["hello"] = 1;     // 插入或访问
m.insert({"world", 2}); // 另一种插入方式
int val = m["hello"];
m.erase("hello");   // 按key删除
if (m.count("key")) { /* ... */ } // 检查key是否存在
// 遍历
for (auto const& [key, val] : m) {
    cout << key << ":" << val << endl;
}
```



## 常用函数

* `sort(v.begin(), v.end())`: 排序。

  * **降序**: `sort(v.rbegin(), v.rend());` 或 `sort(v.begin(), v.end(), greater<int>());`

  * **自定义排序**:

    ```cpp
    struct Point { int x, y; };
    vector<Point> points;
    // 使用 Lambda 表达式 (C++11)
    sort(points.begin(), points.end(), [](const Point& a, const Point& b) {
        return a.x < b.x;
    });
    ```

* `reverse(v.begin(), v.end())`: 翻转序列。

* `*min_element(v.begin(), v.end())`: 返回序列中最小元素的值。

* `*max_element(v.begin(), v.end())`: 返回序列中最大元素的值。

* `lower_bound(v.begin(), v.end(), x)`: 在**有序**序列中查找第一个**大于等于** `x` 的元素的迭代器。

* `upper_bound(v.begin(), v.end(), x)`: 在**有序**序列中查找第一个**大于** `x` 的元素的迭代器。

  *   `distance(v.begin(), it)` 或 `it - v.begin()` 可获得索引。
  *   `upper_bound(...) - lower_bound(...)` 可计算 `x` 的数量。

* `next_permutation(v.begin(), v.end())`: 生成下一个字典序更大的排列，如果已经是最大排列则返回 `false`。常用于暴力枚举全排列。

* `unique(v.begin(), v.end())`: 对**有序**序列去重，返回去重后尾部的迭代器。需要配合 `erase` 使用。

  ```cpp
  sort(v.begin(), v.end());
  v.erase(unique(v.begin(), v.end()), v.end());
  ```

* `memset(array, value, sizeof(array))`: 按字节填充数组。**注意**: 只能用于赋 `0` 或 `-1`。赋其他值（如 `1`）会导致错误，因为是按字节填充。例如，`int` 是4字节，赋 `1` 会变成 `0x01010101`。

##### 最短路径

```c++
const int INF = 1e9;
vector<pii> adj[N]; // pair<邻接点, 边权>
int dist[N];

void dijkstra(int start) {
    for (int i = 0; i < N; ++i) dist[i] = INF;
    dist[start] = 0;

    priority_queue<pii, vector<pii>, greater<pii>> pq; // pair<距离, 节点>
    pq.push({0, start});

    while (!pq.empty()) {
        auto [d, u] = pq.top();
        pq.pop();

        if (d > dist[u]) continue; // 已经有更短的路径

        for (auto& edge : adj[u]) {
            auto [v, weight] = edge;
            if (dist[u] + weight < dist[v]) {
                dist[v] = dist[u] + weight;
                pq.push({dist[v], v});
            }
        }
    }
}
```

##### **快速幂**: 计算 a^b mod m

```cpp
ll power(ll base, ll exp, ll mod) {
    ll res = 1;
    base %= mod;
    while (exp > 0) {
        if (exp % 2 == 1) res = (res * base) % mod;
        base = (base * base) % mod;
        exp /= 2;
    }
    return res;
}
```*   **求最大公约数 (GCD)**:

```

##### 求最大公约数 (GCD):

```c++
ll gcd(ll a, ll b) {
    return b == 0 ? a : gcd(b, a % b);
}
```

##### 拓扑排序

```c++
#include <iostream>
#include <vector>
#include <queue>
using namespace std;
 
bool TopSort(vector<vector<int>> &G, int n, vector<int> &inDegree) {
	/*
	*	param
	*	G：	邻接表
	*	n：	顶点数
	*	InDegree：	记录顶点的入度	
	*/
	int num = 0;				//记录加入拓扑排序的顶点数
	queue<int> q;
	for (int i = 0; i < n; i++)
		if (inDegree[i] == 0)
			q.push(i);		//将所有入度为0的顶点入队
	while (!q.empty()) {
		int u = q.front();		//取队首顶点u
		cout << u << " ";		
		q.pop();
		for (int i = 0; i < G[u].size(); i++) {
			int v = G[u][i];		//u的后继节点
			inDegree[v]--;			//v的入度减1
			if (inDegree[v] == 0)		//顶点v的入度减为0则入队
				q.push(v);
		}
		G[u].clear();			//清空顶点u的所有出边
		num++;
	}
	if (num == n)				//加入拓扑序列的顶点数为n，说明拓扑排序成功，否则，失败
		return true;
	else
		return false;
}
 
int main() {
	int n, m;
	cout << "请输入顶点数和边数:";
	cin >> n >> m;
	vector<vector<int>> G(n);
	for (int i = 0; i < m; i++) {
		int x, y;
		cout << "请输入第" << i+1 << "条边的顶点:";
		cin >> x >> y;
		G[x].push_back(y);
	}
	cout << "拓扑排序为:";
	vector<int> inDegree(n);
	for (auto x : G) {
		for (auto y : x)
			inDegree[y]++;
	}
	bool res = TopSort(G, n, inDegree);
	return 0;
}
```

 

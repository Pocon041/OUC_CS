## DFS专题



### 利用dfs求解回溯问题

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

#### 排列问题

```
输入：nums = [1,2,3]
输出：[[1,2,3],[1,3,2],[2,1,3],[2,3,1],[3,1,2],[3,2,1]]
```

##### 代码

```c++
class Solution {
private:
    std::vector<std::vector<int>> result;
    std::vector<int> path; // 存放当前路径

    void backtracking(std::vector<int>& nums, std::vector<bool>& used) {
        // 终止条件：当路径长度等于原数组长度时，说明找到了一个完整的排列
        if (path.size() == nums.size()) {
            result.push_back(path); // 存放结果
            return;
        }

        for (int i = 0; i < nums.size(); ++i) {
            // 剪枝：如果当前元素已经被使用，则跳过
            if (used[i]) {
                continue;
            }

            // 处理节点：做出选择，将当前元素加入路径
            path.push_back(nums[i]);
            used[i] = true; // 标记该元素已使用

            // 递归：进入下一层
            backtracking(nums, used);

            // 回溯：撤销处理，恢复状态
            path.pop_back();
            used[i] = false;
        }
    }

public:
    std::vector<std::vector<int>> permute(std::vector<int>& nums) {
        result.clear();
        path.clear();
        std::vector<bool> used(nums.size(), false); // 标记元素是否被使用
        backtracking(nums, used);
        return result;
    }
};
```



#### 组合问题

```
输入：n = 4, k = 2
输出：[[1,2],[1,3],[1,4],[2,3],[2,4],[3,4
]]
```

##### 代码

```c++
#include <vector>

class Solution {
private:
    std::vector<std::vector<int>> result;
    std::vector<int> path;

    // 参数：n, k, startIndex (用于剪枝，避免重复)
    void backtracking(int n, int k, int startIndex) {
        // 终止条件：当路径长度等于 k 时，找到一个组合
        if (path.size() == k) {
            result.push_back(path);
            return;
        }

        // for 循环遍历本层所有可能的选择
        // 剪枝优化：如果剩余元素数量不足以填满路径，就无需继续
        // k - path.size() 是还需要填的元素个数
        // (n - i + 1) 是从当前位置到 n 的元素总数
        for (int i = startIndex; i <= n - (k - path.size()) + 1; ++i) {
            // 处理节点：将当前元素加入路径
            path.push_back(i);

            // 递归：从 i+1 开始继续寻找下一个数
            backtracking(n, k, i + 1);

            // 回溯：撤销处理，恢复状态
            path.pop_back();
        }
    }

public:
    std::vector<std::vector<int>> combine(int n, int k) {
        result.clear();
        path.clear();
        backtracking(n, k, 1);
        return result;
    }
};
```



#### 子集问题

```
输入：nums = [1,2,3]
输出：[[],[1],[2],[3],[1,2],[1,3],[2,3],[1,2,3]]
```

##### 代码

```c++
void findSubset(int start, vector<int>& price, vector<int>& path, vector<vector<int>>& res){
    res.push_back(path);

    for(int i=start;i<price.size();i++){
        path.push_back(price[i]);

        findSubset(i+1,price,path,res);

        path.pop_back();
    }

}


vector<vector<int>> meijv(int start,vector<int>& price){
    vector<vector<int>> res;
    vector<int> path;

    findSubset(0,price,path,res);

    return res;

}
```


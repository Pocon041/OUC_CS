#include<bits/stdc++.h>
using namespace std;

// 使用 long long 来防止结果溢出，对于一些数据范围较大的题目是好习惯
using ll = long long;

int main() {
    // 提高C++ IO效率
    std::ios_base::sync_with_stdio(false);
    std::cin.tie(NULL);

    int n, m;
    // 1. 读取输入
    std::cin >> n >> m;

    // A[j] 表示吃 j 个苹果的快乐值
    // 使用大小为 m+1 的vector，让索引 j 直接对应吃 j 个苹果
    // A[0] 不会被使用
    std::vector<int> A(m + 1);
    for (int i = 1; i <= m; ++i) {
        std::cin >> A[i];
    }

    // 2. 初始化DP数组
    // dp[i] 表示吃 i 个苹果能获得的最大快乐值
    std::vector<ll> dp(n + 1, 0);

    // 3. 循环计算
    // i 代表当前要计算总苹果数
    for (int i = 1; i <= n; ++i) {
        // j 代表最后一餐吃的苹果数
        for (int j = 1; j <= m; ++j) {
            // 必须保证总苹果数 i 大于等于最后一餐吃的数量 j
            if (i >= j) {
                // 状态转移方程：
                // dp[i] 的值是 "不选择吃j个苹果" 和 "选择最后一餐吃j个苹果" 两种策略中的最大值
                dp[i] = std::max(dp[i], dp[i - j] + A[j]);
            }
        }
    }

    // 4. 输出结果
    std::cout << dp[n] << std::endl;

    return 0;
}
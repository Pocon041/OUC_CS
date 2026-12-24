#include<bits/stdc++.h>
using namespace std;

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


int main(){
    int n,x;
    cin>>n>>x;
    vector<int> price(n,0);
    for(int i=0; i<n; i++){
        cin>>price[i];
    }
    vector<vector<int>> ans = meijv(0,price);

    int min = 100000;

    for(auto& subset : ans){
        int sum = 0;
        for(int val : subset){
            sum += val;
        }
        if(sum < min && sum>=x){
            min = sum;
        }
    }
    cout<<min;

}


/*
#include <iostream>
#include <vector>
#include <climits>
using namespace std;

int main() {
    int n, x;
    cin >> n >> x;
    
    vector<int> a(n);
    int sum = 0;
    for (int i = 0; i < n; i++) {
        cin >> a[i];
        sum += a[i];
    }
    
    // 计算最大可能需要考虑的金额，即所有书的总价
    int max_m = sum;
    vector<bool> dp(max_m + 1, false);
    dp[0] = true;
    
    // 动态规划填表
    for (int i = 0; i < n; i++) {
        // 逆序遍历防止重复使用同一本书
        for (int j = max_m; j >= a[i]; j--) {
            if (dp[j - a[i]]) {
                dp[j] = true;
            }
        }
    }
    
    // 找到最小的m >= x且dp[m]为true
    int result = max_m; // 默认值为所有书的总价
    for (int m = x; m <= max_m; m++) {
        if (dp[m]) {
            result = m;
            break; // 找到第一个满足条件的m即可
        }
    }
    
    cout << result << endl;
    return 0;
}


*/
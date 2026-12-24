#include<bits/stdc++.h>
using namespace std;

int ans = 0;
int last = 0;
// 将f数组足够大，并用-1来初始化，-1表示该前缀和未出现过
int f[2000010];

// pad用于确保数组索引为正
int pad = 1000000;

int main(){
    // 使用memset将数组所有元素初始化为-1
    memset(f, -1, sizeof(f));
    
    string s;
    cin>>s;
    
    // 核心思想：子串[j+1, i]的R、G个数相同，等价于 s[0...i]的前缀和 等于 s[0...j]的前缀和
    // 我们需要记录每个前缀和第一次出现的位置
    
    // 设定一个初始状态：在开始之前（可看作索引-1处），前缀和为0
    f[pad + 0] = -1; 

    for(int i=0; i<s.length();i++){
        if(s[i] == 'G') last++;
        else if(s[i] == 'R') last--;
        
        // 检查当前前缀和'last'是否出现过
        if(f[pad + last] != -1){
            // 如果出现过，说明从上一次出现的位置到当前位置的子串R、G个数相同
            // 计算并更新最大长度
            ans = max(ans, i - f[pad + last]);
        } 
        else {
            // 如果是第一次出现，记录下当前位置i
            f[pad + last] = i;
        }
    }
    cout<<ans<<endl;
    return 0;
}

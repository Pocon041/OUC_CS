#include<bits/stdc++.h>
using namespace std;

int ans = 0;
int last = 1000000;
int f[2000010];

int main(){
    string s;
    cin>>s;
    for(int i=1; i<=s.length();i++){
        if(s[i-1] == 'G') last++;
        else if(s[i-1] == 'R') last--;
        
        if(!f[last]){
            f[last] = i;
        } 
        else {
            ans = max(ans,i-f[last]);
        }
        if(last == 1000000)  ans = i;
    }
    cout<<ans<<endl;
}
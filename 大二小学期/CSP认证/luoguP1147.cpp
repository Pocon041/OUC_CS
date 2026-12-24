#include<bits/stdc++.h>
using namespace std;

typedef long long ll;

vector<ll> presum(2000000,0);

int main(){
    int m;
    cin>>m;

    //int n = m / 2;
    for(int i=1;i<=m;i++){
        presum[i] = presum[i-1] + i;
    }

    int l = 1;
    int r = 1;

    while(r != m){
        int now = presum[r] - presum[l-1];
        if(now == m){
            cout<<l<<" "<<r<<endl;
            l++;
            r++;
        }
        else if(now<m){
            r++;
        }
        else if(now>m){
            l++;
        }
    }
    return 0;

}
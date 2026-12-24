#include<bits/stdc++.h>
using namespace std;

typedef long long ll;
ll n;

bool isPrime(int x){
    if(x == 1) return false;
    if(x == 2)  return true;

    for(int i=2;i<=sqrt(x);i++){
        if(x%i == 0) return false;
    }
    return true;
}


int main(){
    int q;
    cin>>q;
    while(q--){
        int k;
        cin>>n>>k;
        ll ans = 1;
        for(int i=2;i<=sqrt(n);i++){
            if(isPrime(i)){
                int cnt = 0;
                while(n%i == 0){
                    cnt++;
                    n = n/i;                 
                }
                if(cnt >= k){
                    while(cnt--){
                        ans *= i;
                    }
                }
            } 
        }
        cout<<ans<<endl;
    }
}
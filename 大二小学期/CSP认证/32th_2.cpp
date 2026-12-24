#include<bits/stdc++.h>
using namespace std;

bool is_prime(long long x){
    if(x==1) return false;
    if(x==2) return true;
    for(int i=2;i<sqrt(x);i++){
        if(x%i == 0) return false;
    }
    return true;
}


int main(){
    int q;
    cin>>q;
    

    for(int i=0;i<q;i++){
        long long n,k;
        long long ans = 1;
        cin>>n>>k;
        map<int,int> yinshu;
        for(int i=2;i<sqrt(n);i++){
            if(n/i == 0) break;
            if(is_prime(i)){
                if(n%i==0){
                    int cnt = 0;
                    while(n%i == 0){
                        n/=i;
                        cnt++;
                    }
                    if(cnt >= k){
                        while(cnt--){
                            ans*=i;
                        }
                    }
                }
            }
        }
        if(k==1) ans*=n;
        cout<<ans<<endl;
    }

    return 0;
}
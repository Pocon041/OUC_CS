#include<bits/stdc++.h>
using namespace std;

typedef long long ll;
vector<ll> a;


ll max_k_vec(int k){
    ll left = 0;
    ll right = left + k;
    ll max = 0;
    while(right < a.size()){
        max = (max>a[right]-a[left])? max : a[right]-a[left];
        right++;
        left++;
    }
    return max;

}

int main(){
    ll n,k;
    cin>>n>>k;
    a.resize(n+1);
    for(ll i=1;i<n;i++){
        ll t;
        cin>>t;
        a[i] = a[i-1] + t;
    }
    cout<<a[n-1]-max_k_vec(k)<<endl;
    //cout<<max_k_vec(k)<<endl;

}
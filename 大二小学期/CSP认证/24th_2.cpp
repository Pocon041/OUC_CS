#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,N;
    cin>>n>>N;
    vector<int> a(n+1,0);
    for(int i=1;i<=n;i++){
        cin>>a[i];
    }
    int r = N / (n+1);

    vector<int> f(N,0);
    vector<int> g(N,0);
    vector<int> ans(N,0);

    for(int j=1; j<n;j++){
        for(int k=a[j]; k<a[j+1]; k++){
            f[k] = j;
        }
    }
    for(int i=a[n];i<N;i++){
        f[i] = n;
    }

    for(int i=0;i<N;i++){
        g[i] = i/r;
    }

    for(int i=0;i<N;i++){
        ans[i] = abs(f[i] - g[i]);
    }

    int sum = 0;
    for(auto num : ans){
        sum += num;
    }
    cout<<sum<<endl;

    return 0;


}
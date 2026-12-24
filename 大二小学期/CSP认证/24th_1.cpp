#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,N;
    cin>>n>>N;
    int sum = 0;

    vector<int> a(n+1,0);

    for(int i=1;i<=n;i++){
        cin>>a[i];
    }

    for(int i=1;i<=n;i++){
        sum += (i-1) * (a[i] - a[i-1]);
    }

    sum += (N-a[n]) * n;

    cout<<sum;


}
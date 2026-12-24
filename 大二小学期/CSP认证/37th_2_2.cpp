#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,m;
    scanf("%d %d",&n,&m);
    int A[m+1];
    for(int i=1; i<=m; i++){
        scanf("%d",&A[i]);
    }
    
    int dp[n+1] = {0};

    for(int i=1; i<=n; i++){
        for(int j=1; j<=m; j++){
            if(i >= j){
                dp[i] = max(dp[i],dp[i-j]+A[j]);
                
            }
        }
    }

    printf("%d",dp[n]);

    return 0;
}
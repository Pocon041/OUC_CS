#include<bits/stdc++.h>
using namespace std;


int price[1000] = {0};

int main(){
    int n,x;
    cin>>n>>x;
    int sum = 0;
    for(int i=0;i<n;i++){
        cin>>price[i];
        sum += price[i];
    }
    

    vector<bool> dp(sum+1,false);
    dp[0] = true;

    for(int i=0;i<n;i++){
        for(int j=sum;j>=price[i];j--){
            if(dp[j-price[i]]){
                dp[j] = true;
            }
        }
    }

    for(int i=x;i<=sum;i++){
        if(dp[i]){
            cout<<i<<endl;
            break;
        }
    }

    return 0;

}
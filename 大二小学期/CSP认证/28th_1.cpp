#include<bits/stdc++.h>
using namespace std;

double k;
vector<double> money;

double cnt(double money, int year){
    if(year == 0) return money;
    while(year--){
        money = money/(1+k);
    }
    return money;
}



int main(){
    double n;

    cin>>n>>k;
    money.resize(n+1);
    for(int i=0;i<=n;i++){
        cin>>money[i];
    }
    
    double sum = 0;
    for(int i=0;i<=n;i++){
        sum += cnt(money[i],i);
    }
    cout<<sum<<endl;
    return 0;
}
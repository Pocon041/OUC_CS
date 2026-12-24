#include<bits/stdc++.h>
using namespace std;

vector<vector<int>> a;

int main(){
    int n;
    cin>>n;
    a.resize(n+1);
    for(auto& vec : a){
        a.resize(n+1);
    }

    for(int i=1; i<=n;i++){
        for(int j=1; j<=n; j++){
            cin>>a[i][j];
        }
    }

    vector<vector<int>> premax(n+1, vector<int>(n+1));
    for(int i=1;i<=n;i++){
        for(int j=1;j<=n;j++){
            premax[i][j] = premax[i-1][j] + premax[i][j-1] + a[i][j] - premax[i-1][j-1];
        }
    }

    for(int i=1;i<=n;i++){
        for(int j=1;j<=n;j++){
            
        }
    }
}
#include<bits/stdc++.h>
using namespace std;



int main(){
    int n,m;
    cin>>n>>m;
    
    vector<vector<int>> store(n,vector<int>(m));

    for(int i = 0; i < n; i++){
        for(int j = 0; j < m; j++){
            cin >> store[i][j];
        }
    }

    for(int i=0;i<n;i++){
        int result = 0;
        for(int j=0;j<n;j++){
            if(i==j) continue;

            int count = 0;
            for(int k=0;k<m;k++){
                if(store[i][k] < store[j][k]) count++;
            }
            if(count == m){
                result = j+1;
                break;
            }   
        }
        cout<<result<<endl;
    }

    return 0;
}
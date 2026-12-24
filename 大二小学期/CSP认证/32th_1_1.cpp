#include<bits/stdc++.h>
using namespace std;

vector<vector<int>> store;

int main(){
    int n,m;
    cin>>n>>m;
    store.resize(n);
    for(auto& vec : store){
        vec.resize(m);
    }

    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            cin>>store[i][j];
        }
    }

    for(int i=0;i<n;i++){
        int ans=0;
        for(int j=0;j<n;j++){
            int k = 0;
            if(i==j) continue;
            
            while(store[i][k] < store[j][k]){
                k++;
            }

            if(k == m){
                ans = j+1;
                break;
            }
        }
        cout<<ans<<endl;
    }

    return 0;

    // for(int i=0;i<n;i++){
    //     for(int j=0;j<m;j++){
    //         cout<<store[i][j]<<" ";
    //     }
    //     cout<<endl;
    // }
}
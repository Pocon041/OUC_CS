#include<bits/stdc++.h>
using namespace std;

int x[1000000];
int y[1000000];

int main(){
    int n,k;
    cin>>n>>k;

    bool vis[n+1] = {false};
    vis[0] = true;

    for(int i=0;i<k;i++){
        cin>>x[i]>>y[i];
    }

    int count=0;
    for(int i=0;i<k;i++){
        if(vis[y[i]] == false){
            count++;
        }
        vis[x[i]] = true;
    }
    cout<<count;
    return 0;

}
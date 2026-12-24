#include<bits/stdc++.h>
using namespace std;

int dx[1000] = {};
int dy[1000] = {};


int main(){
    int n, m;
    cin>>n>>m;
    for(int i=0;i<n;i++){
        cin>>dx[i];
        cin>>dy[i];
    }
    int x,y;
    for(int i=0;i<m;i++){
        cin>>x>>y;
        for(int j=0;j<n;j++){
            x += dx[j];
            y += dy[j];
        }
        cout<<x<<" "<<y<<endl;
    }
    return 0;
}
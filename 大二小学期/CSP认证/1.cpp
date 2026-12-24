#include<bits/stdc++.h>
using namespace std;

typedef struct 
{
    int x;
    int y;
    int step;
}Loc;

int dx[8] = {-2,-1,1,2,2,1,-1,-2};
int dy[8] = {1,2,2,1,-1,-2,-2,-1};
bool vis[1000][1000] = {false};
int cnt = 0;

int main(){
    int n,k;
    cin>>n>>k;
    int x,y;
    cin>>x>>y;

    queue<Loc> q;
    q.push({x,y,0});
    vis[x][y] = true;
    cnt++;
    while(!q.empty()){
        auto p = q.front(); q.pop();

        if(p.step>=k)   break;

        for(int i=0;i<8;i++){
            int nx = p.x + dx[i];
            int ny = p.y + dy[i];
            if(1<=nx&&nx<=n&&1<=ny&&ny<=n&&!vis[nx][ny]){
                q.push({nx,ny,p.step+1});
                vis[nx][ny] = true;
                cnt++;
            }
        }
    }

    cout<<cnt<<endl;

    return 0;
}
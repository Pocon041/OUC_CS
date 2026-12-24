#include<bits/stdc++.h>
using namespace std;

#define N 8

int dx[N] = {-2,-1,1,2,2,1,-1,-2};
int dy[N] = {1,2,2,1,-1,-2,-2,-1};
bool vis[100][100];

typedef struct{
    int x;
    int y;
    int step;
}Loc;

bool check(int x,int y,int n){
	if(x>=1 && x<=n && y>=1 && y<=n) return true;
    return false;
}

int main(){
    int n,k,x,y;
    int count = 0;
    scanf("%d %d",&n,&k);
    scanf("%d %d",&x,&y);
    
    queue<Loc> que;
    que.push({x,y,0});
    vis[x][y] = true;
    count++;
    
    while(!que.empty()){
        Loc p = que.front();
        que.pop();
        
        if(p.step >= k)	continue;
        
		for(int i=0; i<N; i++){
            int nx = p.x + dx[i];
            int ny = p.y + dy[i];
            if(check(nx,ny,n) && !vis[nx][ny]){
                vis[nx][ny] = true;
                que.push({nx,ny,p.step + 1});
                count++;
            }
        }
    }
    
    printf("%d",count);
    
    return 0;
}
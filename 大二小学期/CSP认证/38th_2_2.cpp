#include<bits/stdc++.h>
using namespace std;

int n, k;
struct Loc{
    int x; 
    int y;
    int step;
};

bool check(int x, int y){
    if(x>=1 && x<=n && y>=1 && y<=n) return true;
    return false;
}

int main() {
    bool visited[100][100] = {false};
    int dx[] = {-2, -1, 1, 2, 2, 1, -1, -2};
    int dy[] = {1, 2, 2, 1, -1, -2, -2, -1};
    int count = 1;

    scanf("%d %d",&n,&k);
    int x, y;
    int nx,ny;
    scanf("%d %d",&x,&y);

    queue<Loc> q;
    q.push({x,y,0});
    visited[x][y] = true;

    while(!q.empty()){
        Loc p = q.front();
        q.pop();

        if(p.step >= k) break;

        for(int i=0; i<8; i++){
            nx = p.x + dx[i];
            ny = p.y + dy[i];
            if(check(nx,ny) && !visited[nx][ny]){
                visited[nx][ny] = true;
                q.push({nx,ny,p.step+1});
                count++;
            }
        }
    }

    printf("%d",count);


    return 0;
}
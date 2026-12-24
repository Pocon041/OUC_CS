## BFS思想

https://smallbei.com/posts/bfs-leetcode-classic/

每次搜索一层

1. 将第 i 层（起始点）加入队列中，并标记
2. 第 i 层出列，找到与其相连的第 i+1 层，并标记
3. i++......直到队列为空或者到达指定层数



## 队列 in STL

##### 初始化

```c++
queue<int> my_queue;	//创建一个空的队列

deque<int> my_dequ = {10,20,30};
queue<int> q2(my_deque);	//使用已有容器赋值
```

##### 元素访问

```c++
queue.front();
queue.back();
```

##### 容量

```c++
queue.empty();
queue.size();	//返回队列中元素的数量
```

##### 修改器

```
queue.push(const T& value)	//入队，在队尾添加元素
queue.pop();	//出队，移除队头的元素，这个函数不会返回任何值
```



## 例题

### 走马

https://sim.csp.thusaac.com/contest/38/problem/1

##### 

```c++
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
```


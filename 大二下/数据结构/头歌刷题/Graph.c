#include <stdio.h>
#include <stdlib.h>
#define N  6
//邻接矩阵数据结构 
typedef  struct{
   int vcount;//顶点数
   int type ;//0 无向图，1 有向图
   char  vexs[N]  ;     // 顶点信息
   int  arcs[N][N]; //关系矩阵
} GraphMatrix;

//邻接表数据结构
struct EdgeNode { //边表中的结点
      int  endvex;     //相邻顶点在顶点表中下标
      int  weight;  //边的权
      struct EdgeNode  * nextedge;   //链字段
};   
typedef struct EdgeNode * EdgeList;

typedef struct
{
   char  vertex;  //记录顶点信息
   int degree;//用于记录顶点的入度，在拓扑排序时需使用
   EdgeList  edgelist;  //指向边表的指针
} VexNode; 

typedef struct{
   VexNode  vexs[N];  //N个顶点
   int type ;//0 无向图，1 有向图
   int vcount;//顶点数
} GraphList; 

/*第一关 完成图初始化
*/
void printGraph(GraphMatrix *G)
{//本函数输出图的邻接矩阵
   int i,j;
   for(i=0;i<G->vcount;i++){
      for( j=0;j<G->vcount;j++)
         printf("%d ",G->arcs[i][j]);
      printf("\n");
   }
}

/*第一关 完成图初始化-邻接矩阵
*/
GraphMatrix *initGraphMatrix( )
{
  /*第一行输入图的类型、图的顶点数和边数，第二行输入各条边的两顶点的编号，按顶点编号从小到大的顺序输入。
输出邻接矩阵，不需要考虑输入的数字非法情况，不输入顶点的信息*/
   GraphMatrix* G = (GraphMatrix*)malloc(sizeof(GraphMatrix));
    int t,v,s;
    scanf("%d %d %d",&t,&v,&s);
    G->type = t;
    G->vcount = v;
    for(int i = 0; i < N; i++){
        for(int j = 0; j < N; j++){
            G->arcs[i][j] = 0;
        }
    }
    int x,y;
    if(t == 0){
        for(int i = 0; i < s; i++){
            scanf("%d %d",&x,&y);
            G->arcs[x][y] = 1;
            G->arcs[y][x] = 1;
        }
    }
    if(t == 1){
        for(int i = 0; i < s; i++){
            scanf("%d %d",&x,&y);
            G->arcs[x][y] = 1;
        }
    }
    return G;
} 

/*第二关 完成图初始化-邻接表,并完成输出图的邻接表函数
*/
GraphList* initGraphList()
{
    /*第一行输入图的类型、图的顶点数和边数，第二行输入各条边的两顶点的编号，按顶点编号从小到大的顺序输入。
输出邻接表。不需考虑输入的数字非法情况，输入顶点的信息*/
    GraphList *G = (GraphList*) malloc(sizeof(GraphList));
    int t,v,s;
    scanf("%d%d%d",&t,&v,&s);
    G->type = t;
    G->vcount = v;
    char vex[N];
    char ch = getchar();
    for(int i = 0;i<v; i++){
        scanf("%c",&vex[i]);
    }
    for(int i=0;i<v;i++){
 	    //G->vexs[i] = (VexNode *)malloc(sizeof(VexNode));
        G->vexs[i].vertex = vex[i];
        G->vexs[i].edgelist = (EdgeList) malloc(sizeof(struct EdgeNode));
        G->vexs[i].edgelist->nextedge = NULL;
        G->vexs[i].degree = 0;
    }
    for(int i=0; i<s ; i++){
        int head, tail;
        scanf("%d %d",&head,&tail);
        if(t == 0){
            for(int k = 0; k<v; k++){
                if(G->vexs[k].vertex - '0' == head){
                    EdgeList node1 = (EdgeList)malloc(sizeof(struct EdgeNode));
                    for(int j = 0 ; j<v ; j++){
                        if(vex[j] - '0' == tail){
                            node1->endvex = j;
                            node1->nextedge = G->vexs[k].edgelist->nextedge;
                            G->vexs[k].edgelist->nextedge = node1;
                            break;
                        }
                    }
                    for(int j=0; j<v; j++){
                        if(G->vexs[j].vertex - '0' == tail){
                            EdgeList node2 = (EdgeList)malloc(sizeof(struct EdgeNode));
                            for(int l=0;l<v;l++){
                                if(vex[l] - '0' == head){
                                    node2->endvex = l;
                                    node2->nextedge = G->vexs[j].edgelist->nextedge;
                                    G->vexs[j].edgelist->nextedge = node2;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
        else if(t ==1){
            for(int k=0;k<v;k++){
                if(G->vexs[i].vertex - '0' == head){
                    EdgeList node1 = (EdgeList)malloc(sizeof(struct EdgeNode));
                    for(int j =0;j<v;j++){
                        if(vex[j]- '0' == tail){
                            for(int l=0 ; l<G->vcount ; l++){
                                if(G->vexs[l].vertex - '0' ==tail){
                                    G->vexs[l].degree++;
                                }
                            }
                            node1->endvex=j;
                            node1->nextedge = G->vexs[k].edgelist->nextedge;
                            G->vexs[j].edgelist->nextedge = node1;
                            break;
                        }
                    }
                }
            }
        }
    }
    return G;
}

void printGraphLit( GraphList *G)
{
    /*输出邻接表，输出格式：顶点->邻接顶点编号->...*/
    for(int i =0; i<G->vcount; i++){
        printf("%c->",G->vexs[i].vertex);
        EdgeList tp = G->vexs[i].edgelist->nextedge;
        while (tp->nextedge!=NULL)
        {
            printf("%d->",tp->endvex);
            tp=tp->nextedge;
        }
        printf("%d\n",tp->endvex);
    }
}


/*第三关 完成图的广度遍历（周游），可根据需要添加自定义函数
*/
int visited[N] = {0};
void BFS_list(GraphList *G)
{
    printf("%c ",G->vexs[0].vertex);
    visited[0] = 1;
    EdgeList tp = G->vexs->edgelist->nextedge;
    while(tp->nextedge!=NULL){
        printf("%d ",tp->endvex);
        visited[tp->endvex] = 1;
        tp = tp->nextedge;
    }
    printf("%d ",tp->endvex);
    visited[tp->endvex] = 1;
    for(int i = N-1; i>=0; i--){
        if(visited[i]==1){
            EdgeList tp = G->vexs[i].edgelist->nextedge;
            while(tp->nextedge!=NULL && visited[tp->endvex]==0){
                printf("%d ",tp->endvex);
                visited[tp->endvex] = 1;
                tp = tp->nextedge;
            }
        }
    }
}

/*第四关 完成图的深度遍历（周游），可根据需要添加自定义函数
*/
int visited2[N];
void DFS_list(GraphList *G)
{
	int i,j,k;
	for(i=0;i<N;i++){
		visited2[i]=0;
	}
	printf("%c ",G->vexs[0].vertex);
	visited2[0]=1;
	EdgeList tp=G->vexs[0].edgelist->nextedge;
	printf("%d ",tp->endvex);
	visited2[tp->endvex]=1;
	int num=4;
	while(1){
		for(i=0;i<G->vcount;i++){
			if(G->vexs[i].vertex-'0'==tp->endvex){
				EdgeList tp2=G->vexs[i].edgelist->nextedge;
				if(visited2[tp2->endvex]==0){
					tp=tp2;
					printf("%d ",tp2->endvex);
					visited2[tp2->endvex]=1;
					break;
				}
				else if(visited2[tp2->endvex]==1){
					for(tp2=tp2->nextedge;tp2!=NULL;tp2=tp2->nextedge){
						if(visited2[tp2->endvex]==0){
							tp=tp2;
							printf("%d ",tp2->endvex);
							visited2[tp2->endvex]=1;
							break;
						}
					}
				}
			}
		}
		int count=0;
		for(i=0;i<N;i++){
			if(visited2[i]==1) count++;
		}
		if(count==G->vcount) break;
	}
}

/*第五关 生成图的拓扑排序，可根据需要添加自定义函数
*/

void Top_list(GraphList *G)
{


}

/*第六关 prim算法生成最小生成树
*/

void Prim_list(GraphList *G)
{


}
/*第七关 Kruskal算法生成最小生成树
*/

void Kruskal_list(GraphList *G)
{


}

/*第八关 Dijistra算法求最短路径
*/

void Dijkstra_list(GraphList *G)
{


}

/*
0 4 5
0123
0 1 0 2 0 3 1 2 1 3
*/

int main(){
    GraphList* G = initGraphList();
    printGraphLit(G);
    BFS_list(G);
}
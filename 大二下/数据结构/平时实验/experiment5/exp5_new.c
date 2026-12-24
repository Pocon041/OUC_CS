#include<stdio.h>
#include<stdlib.h>
#include<windows.h>
#define TRUE 1
#define FALSE 0
#define MAX_VERTEX_NUM 12//最大顶点个数，在此及景点个数
#define INFINITY 30000//默认最大值

typedef struct {
    int num;    //景点序号
    char* name; //景点名字
    char* info; //景点介绍
}VertexType;

typedef struct{
    VertexType vexs[MAX_VERTEX_NUM];    //顶点（景点）
    int arcs[MAX_VERTEX_NUM][MAX_VERTEX_NUM];   //弧长（距离）
    int vexnum; //顶点数（景点数）
    int arcnum; //弧数（路数）
}MGraph;

VertexType CreatePlace(int num, char* name, char* info){
    VertexType v;
    v.num = num;
    v.name = name;
    v.info = info;
    return v;
}

MGraph CreateMGraph(MGraph* G){
    G->vexnum = MAX_VERTEX_NUM;
    G->arcnum = 15;
    G->vexs[0] = CreatePlace(0,"听海餐厅","听海餐厅最好吃的是里面开的711");
    G->vexs[1] = CreatePlace(1,"听海苑","皇家海景宿舍，住进去的这辈子有了");
    G->vexs[2] = CreatePlace(2,"望海苑","到教学楼距离堪比东海苑到四区");
    G->vexs[3] = CreatePlace(3,"工程楼","没去过");
    G->vexs[4] = CreatePlace(4,"望海餐厅","感觉比听海好");
    G->vexs[5] = CreatePlace(5,"信息北楼","电子信息和物理实验圣地");
    G->vexs[6] = CreatePlace(6,"综合楼北楼","研究生上课圣地");
    G->vexs[7] = CreatePlace(7,"图书馆","除宿舍学校最好去处");
    G->vexs[8] = CreatePlace(8,"综合楼南楼","本科生上课圣地");
    G->vexs[9] = CreatePlace(9,"信息南楼","计算机实验和上课圣地");
    G->vexs[10] = CreatePlace(10,"高峪村","学校对面的村子");
    G->vexs[11] = CreatePlace(11,"石油大学","隔壁大学");

    for(int i=0; i<MAX_VERTEX_NUM; i++){
        for(int j =0; j<MAX_VERTEX_NUM;j++){
            if(i==j) G->arcs[i][j]=0;
            else G->arcs[i][j] = INFINITY;
        }
    }

    G->arcs[0][1] = G->arcs[1][0] = 5;
    G->arcs[1][2] = G->arcs[2][1] = 35;
    G->arcs[1][5] = G->arcs[5][1] = 10;
    G->arcs[2][3]= G->arcs[3][2] = 12;
    G->arcs[2][4] = G->arcs[4][2] = 8;
    G->arcs[2][7] = G->arcs[7][2] = 60;
    G->arcs[3][4] = G->arcs[4][3] = 10;
    G->arcs[5][6] = G->arcs[6][5] = 5;
    G->arcs[5][7] = G->arcs[7][5] = 8;
    G->arcs[6][7] = G->arcs[7][6] = 3;
    G->arcs[7][8] = G->arcs[8][7] = 3;
    G->arcs[7][9] = G->arcs[9][7] = 8;
    G->arcs[7][10] = G->arcs[10][7] = 30;
    G->arcs[8][9] = G->arcs[9][8] = 5;
    G->arcs[10][11] = G->arcs[11][10] = 25;
}

void ShortestPath_DIJ(MGraph *G, int v0, int P[][G->vexnum],int *D){
    int final[G->vexnum];   //final[v]为TRUE当且仅当v∈S，即已经求得从v0到v的最短路径。

    for(int v=0;v<G->vexnum;v++){
        final[v] = FALSE;   //设空最后路径
        D[v] = G->arcs[v0][v];  //更新权重
        for(int w=0;w<G->vexnum;w++){   //设空路径
            P[v][w] = FALSE;
        }
        if(D[v]<INFINITY){  //如果相连
            P[v][v0] = TRUE;    //v0是路径上的一个结点
            P[v][v] = TRUE;     //v是路径上的一个结点
        }
    }
    D[v0] = 0;
    final[v0] = TRUE;

    int min,v;
    int w;
    for(int i = 1;i<G->vexnum;i++){
        min = INFINITY + 1;
        //找到距离v0最近的顶点w,赋值给v
        for(w=0; w<G->vexnum;w++){
            if(!final[w]){  //当前结点w未被选
                if(D[w]<min){   //找到距离v0顶点的最近距离点w
                    v = w;
                    min = D[w];
                }
            }
        }
        final[v] = TRUE;    //将距离v0最近的结点加入S集中
        for(w = 0;w<G->vexnum;w++){ //更新当前最短路径及距离
            if(!final[w] && (min + G->arcs[v][w]<=D[w]) ){   //更新当前最短路径和距离
                D[w] = min + G->arcs[v][w];
                for(int j=0;j<G->vexnum;j++){
                    P[w][j] = P[v][j];  
                }
                P[w][w] = TRUE; //将w加入S中
            }
        }
    }
}

void SeeInfo(MGraph* G){
    printf("景点列表为：\n");
    for(int i=0;i<G->vexnum;i++){
        printf("    %-2d: %s\n",G->vexs[i].num,G->vexs[i].name);
    }
    printf("\n输入你想查询的景点序号(输入%d结束)\n: ",G->vexnum);
    int n;
    scanf("%d",&n);
    while(n != G->vexnum){
        while(n<0 ||n>G->vexnum){
            printf("输入错误，请重新输入(输入%d结束)\n: ",G->vexnum);
            scanf("%d",&n);
        }
        if(n != G->vexnum){
            printf("%-2d: %s  %s\n",G->vexs[n].num,G->vexs[n].name,G->vexs[n].info);
            printf("\n继续查看景点信息请输入序号(输入%d结束)\n: ",G->vexnum);
            scanf("%d",&n);
        }
    }
}

void Search_Path(MGraph* G){
    printf("共有%d个景点\n",G->vexnum);
    for(int i = 0; i < G->vexnum; i++){
        printf("    %-2d: %s\n",G->vexs[i].num,G->vexs[i].name);
    }
    int start,end;
    printf("\n请输入起点和目的地的序号：(不在序号范围则退出该功能)\n");
    scanf("%d %d",&start, &end);
    while(0 <= start && start < G->vexnum && 0 <= end && end < G->vexnum){
        int P[G->vexnum][G->vexnum], D[G->vexnum];
        ShortestPath_DIJ(G, start, P, D);

        if(D[end] >= INFINITY)
            printf("无法达到！\n");
        else if(D[end] == 0)
            printf("原地！\n");
        else{
            printf("最短距离是：%d\n",D[end]);
            printf("最短路径是：");

            int i, j;
            int count = 0;//记录路径的顶点个数
            for(i = 0; i < G->vexnum; i++)
                if(P[end][i])
                    count++;

            int a[count];//记录路径的顶点序号
            a[0] = start;//保证头尾是用户输入的始终点
            a[count - 1] = end;
            for(i = 0, count = 1; i < G->vexnum; i++)
                if(P[end][i] && i != start && i != end)
                    a[count++] = i;
            count = count + 1;

            //让数组a按路径顺序排序
            int min1, tmp, i1;//均为中间变量，min1记录最小的权值，tmp用于交换序号,i1记录权值最小的序号
            for(i = 0; i < count - 1; i++){
                min1 = INFINITY;
                for(j = i + 1; j < count; j++)
                    //可能有多条通路，那么就选选择权值最小的
                    if(G->arcs[a[i]][a[j]] < min1){
                        min1 = G->arcs[a[i]][a[j]];
                        i1 = j;
                    }
                tmp = a[i1];
                a[i1] = a[i + 1];
                a[i + 1] = tmp;
            }

            for(i = 0; i < count - 1; i++)
                printf("%d%s -> ",a[i],G->vexs[a[i]].name);
            printf("%d%s\n",a[i],G->vexs[a[i]].name);
        }

        printf("\n继续查询请直接输入起点和目的地序号，不在序号范围则退出该功能：\n");
        scanf("%d %d",&start, &end);
    }
}

int main(){
    system("chcp 65001");
    MGraph *G = (MGraph*)malloc(sizeof(MGraph));
    CreateMGraph(G);

    int fic;
    printf("\n-----------------------------------------\n");
    printf("\t1、查询某个景点的简介。\n   \t2、查询两景点间最短距离和路径。");
    printf("\n-----------------------------------------\n");
    printf("\n请选择功能(1 or 2)(退出该系统请输入其他数字)：");
    scanf("%d",&fic);

    while(fic == 1 || fic ==2){
        system("cls");
        switch(fic){
            case 1:SeeInfo(G);break;
            case 2:Search_Path(G);break;
        }//switch
        system("cls");
        printf("-----------------------------------------\n");
        printf("\t1、查询某个景点的简介。\n   \t2、查询两景点间最短距离和路径。\n");
        printf("-----------------------------------------\n");
        printf("继续使用请输入功能序号(1 or 2)，退出则输入其他数字\n：");
        scanf("%d",&fic);
    }

    free(G);
    G = NULL;
    return 0;
}

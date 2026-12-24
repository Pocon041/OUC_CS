#include<stdio.h>     
#include<string.h>
#include<stdlib.h>

#define N 10
#define LEAST 3

typedef struct votes   //投票的信息
{
    char voter_name[20];  //名字
    int goods_id;  //商品编号
    float point;      //投票分数
}vote;

typedef struct counts   //商品的信息 
{
    float sum;   //投票总分
    int n;    //投票人数
}count;

int process(count a[N])  
{
    int i,j;
    for(j=0;a[j].n<LEAST&&j<N;j++);
    if(j==N) return -1;
    for(i=j+1;i<N;i++)
    {
        if(a[i].n<LEAST) continue;
        if((a[i].sum/(float)a[i].n)>(a[j].sum/(float)a[j].n)) j=i;
    }
    return j;
}

void print(count item[])
{
    int i;
    printf("\n*****商品信息一览表*****\n");
    for(i=0;i<10;i++)
    {
        if(item[i].n==0) continue;
        printf("%d\t%d\t%.1f\n",i+1,item[i].n,item[i].sum/(float)item[i].n);
    }
}

int main()
{
    FILE *fp;
    vote peo;  //定义名为peo的vote结构体
    count item[N]={0,0};   //定义名为item的count结构体数组，长度为N,并初始化
    int i;
    if((fp=fopen("vote.txt","a+"))==NULL)
    {
        printf("文件无法打开");
        exit (0); 
    }
    while(1)
    {
        printf("投票人姓名：");
        scanf("%s",peo.voter_name);
        putchar('\n');
        if(strcmp(peo.voter_name,"exit")==0) break;
        while(1)
        {
            printf("商品编号：");
            scanf("%d",&peo.goods_id);
            if(peo.goods_id==0) break;
            if(peo.goods_id>N)
            {
                printf("输入错误，请再次输入");
                while(getchar()!='\n');
                scanf("%d",&peo.goods_id); 
            }
            printf("评分：");
            scanf("%f",&peo.point);
            putchar('\n');
            fprintf(fp,"%s,%d,%-3.1f\n",peo.voter_name,peo.goods_id,peo.point);
        }
    }
    rewind(fp);
    while (fscanf(fp, "%[^,],%d,%f\n", peo.voter_name, &peo.goods_id, &peo.point)==3) 
    {
        i = peo.goods_id - 1; 
        item[i].n++;
        item[i].sum += peo.point;
        printf("%-8s\t%d\t%.1f\n", peo.voter_name, peo.goods_id, peo.point);
    }
    print(item); 
    i=process(item);
    if(i==-1) printf("\n对不起，没有最受欢迎的产品\n");
    else  printf("\n不少于%d人投票的最受欢迎产品为：\n%d\t%d\t%.1f\n",LEAST,i+1,item[i].n,item[i].sum/(float)item[i].n);
    fclose(fp);
}
#include<stdio.h>
#include<stdlib.h>
#define STU 7
#define CLA 5

void print(float *p){
    for(int i=0; i<CLA+1;i++){
        printf("-5%d",i+1);
        printf("%.1f",*(p+i));
    }
    printf("\n");
}

float ave_cla(float (*p)[CLA+1], int n){
    int i;
    float sum=0;
    for(i=0;i<STU;i++){
        sum+= *(*(p+i)+(n-1));   //第一门课程的索引n是0
    }
    return (sum/STU);
}

float* fail(float (*p)[CLA+1], int n){
    int i=0,count=0;
    float* pt;
    pt=NULL;
    for(;i<STU;i++){
        if(*(*p+i)<=60) count++;
        if(count>=2) pt=*p;
    }
    return (pt);
}

int main(){
    float score[STU][CLA+1] = {
        {84, 91, 93, 92, 87.5},
        {63, 56, 87, 72, 92},
        {51, 78, 77, 65, 47},
        {85, 86, 87, 90, 84},
        {87, 85, 91, 85, 89},
        {73, 56, 47, 52, 81},
        {99, 98, 97, 58, 98}
    };
    int i,j;
    for(i=0;i<STU;i++){
        for(j=0;j<CLA;j++){
            if(score[i][j]-(int)score[i][j]==0)
                printf("%-4.0f",score[i][j]);
            if(score[i][j]-(int)score[i][j]!=0)
                printf("%-4.1f",score[i][j]);
        }
        printf("\n");
    }
    printf("\n***原始数据如下***\n");
    for(i=0;i<STU;i++){
        float sum=0;
        printf("%d  ",i+1);
        for(j=0;j<CLA;j++){
            printf("%8.1f",score[i][j]);
            sum+=score[i][j];
        }
        score[i][CLA]=sum/CLA;
        printf("%11.2f\n",score[i][CLA]);
    }
    printf("\n");
    int n=1;
    float AverageOfClass;
    AverageOfClass=ave_cla(score,n);
    printf("第%d门课程平均分为%.2f\n",n,AverageOfClass);
    printf("\n***2门（含）以上不及格的学生信息***\n");
    float *p;
    for(i=0;i<STU;i++){
        p=fail(score+i,CLA);
        if(p!=NULL){
            printf("-6%d",i);
            for(j=0;j<CLA;j++){
                printf("%5.1f",*(p+j));
            }
            printf("\n");
        }
    }
    return 0;
}

#include <stdio.h>  
#define STU 7  
#define CLA 5  
  
float ave_cla(float (*p)[CLA+1], int n){  
    int i;  
    float sum=0;  
    for(i=0;i<STU;i++){  
        sum+= *(*(p+i)+n);  
    }  
    return (sum/STU);  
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
    printf("***原始数据如下***\n");  
    for(i=0;i<STU;i++){  
        float sum=0;  
        for(j=0;j<CLA;j++){  
            printf("%8.1f ",score[i][j]);  
            sum+=score[i][j];  
        }  
        printf("%11.2f\n",sum/CLA);  
    }  
      
    printf("\n");  
      
    int n=1; // 第一门课程的索引为0  
    float AverageOfClass;  
    AverageOfClass=ave_cla(score,n);  
    printf("第一门课程的平均分为%.2f\n",AverageOfClass);  
      
    return 0;  
}
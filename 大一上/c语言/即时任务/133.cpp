#include<stdio.h>
#define STU 7
#define CLA 5

void print(float (*p)[CLA+1]){
	int i;
	for(i=0;i<CLA+1;i++){
		printf("%d",*p);
		printf("%.1f",*(*p+i));
	}
}

float ave_cla(float (*p)[CLA+1], int n){
	int i;
	float sum=0;
	for(i=0;i<STU;i++){
		sum+= *(*(p+i)+(n-1));   //第一门课程的索引n是0
	}
	return (sum/STU);
}

int fail(float (*p)[CLA+1]){
    int count=0,flag=0;
    float **ptr = (float **)p;
    for(int i=0;i<STU;i++){
        for(int j=0;j<CLA;j++){
            if(ptr[i][j]<=60){
                count++;
            }
        }
    }
    if(count>=2) flag=1;
    return flag;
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
	float (*p)[STU][CLA+1];
	p=score;
	for(i=0;i<STU;i++){
		if(fail(*p[CLA+1]))
			print((*p)[CLA+1]);
	}
}
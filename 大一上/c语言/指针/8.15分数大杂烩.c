/*84 91 93 92 87.5
63 56 87 72 92
51 78 77 65 47
85 86 87 90 84
87 85 91 85 89
73 56 47 52 81
99 98 97 58 98*/

#include<stdio.h>
#define M 7   //学生
#define N 5   //课程

void print(float *p,int i){
	int j;
	printf("%d\t",i+1);
	for(j=1;j<N+1;j++)
		printf("%.1f\t",*(p+j));
	printf("%.2f\n",*p);
}

float ave_course(float(*p)[N+1],int n){
	float sum=0;
	int i;
	for(i=0;i<M;i++)
		sum=sum+*(*(p+i)+n);
	return sum/M;
}

float* fail(float *p,float line,int num){
	int j,n=0;
	float *temp=NULL;
	for(j=1;j<N+1;j++)
		if(*(p+j)-line<1e-6) n++;
	if(n>=num) temp=p;
	return temp;
}

int good(float*p,int m,int n){
	if(*p-m>=1e-6) return 1;
	int i;
	for(i=1;i<N+1;i++)
		if(*(p+i)-n<1e-6) return 0;
		else return 1;
}

int main(){
	float score[M][N+1],sum=0;
	
	int i,j;
	for(i=0;i<M;i++)
	{
		for(j=1;j<N+1;j++)
		{
			scanf("%f",&score[i][j]);
			sum+=score[i][j];	
		}
		score[i][0]=sum/N;
		sum=0;
	}
	float(*p1)[N+1]=score;
	
	printf("\n***原始成绩如下***\n");
	for(i=0;i<M;i++)
		print(*(p1+i),i);
	putchar('\n');	
	
	int n=1;//平均分 
	printf("第%d门课程的平均成绩为:%.2f\n\n",n,ave_course(p1,n));
	float line=60;
	
	
	int FailOfClass=2,NumOfFAil=0;//不及格 
	printf("***%d门(含)以上不及格的学生信息***\n",FailOfClass);
	for(i=0;i<M;i++)
		if(fail(*(p1+i),line,FailOfClass)!=NULL){
			print(*(p1+i),i);
			NumOfFAil++;
		}
	if(NumOfFAil==0) printf("无%d门（含）以上不及格的学生\n",FailOfClass);

	int average=90,particular=85,NumOfGood=0;//优秀
	printf("\n***平均成绩在%d分以上或所有课程分数都在%d分以上的学生信息***\n",average,particular);
	for(i=0;i<M;i++)
		if(good(*(p1+i),average,particular)) {
			print(*(p1+i),i);
			NumOfGood++;
		}
	if(NumOfGood==0) printf("无平均成绩在%d分以上或所有课程分数都在%d分以上的同学"); 
} 

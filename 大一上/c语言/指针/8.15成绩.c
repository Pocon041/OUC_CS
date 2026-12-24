#include<stdio.h>
#define M 7   //学生数
#define N 5   //课程数

void print(float *p,int i)
{
	int j;
	printf("(%d)\t",i+1);
	for(j=1;j<N+1;j++)
		printf("%.1f\t",*(p+j));
	printf("%.2f\n",*p);
}

int great(float*p,int m,int n)
{
	if(*p-m>=1e-6) return 1;
	int i;
	for(i=1;i<N+1;i++)
		if(*(p+i)-n<1e-6) return 0;
		else return 1;
}

float ave_course(float(*p)[N+1],int n)
{
	float sum=0;
	int i;
	for(i=0;i<M;i++)
		sum=sum+*(*(p+i)+n);
	return sum/M;
}

float* fail(float *p,float jige,int bad)
{
	int j,n=0;
	float *temp=NULL;
	for(j=1;j<N+1;j++)
		if(*(p+j)-jige<1e-6) n++;
	if(n>=bad) temp=p;
	return temp;
}

int main()
{
	float score[M][N+1],sum=0;
	int i,j,k=85,m=90,good=0;//优秀修改处 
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
	int n=1;//课程平均分 
	printf("第%d门课程的平均成绩为:%.2f\n\n",n,ave_course(p1,n));
	float jige=60;
	int bad=2,no=0;//不及格修改处 
	printf("***%d门及以上不及格的学生信息***\n",bad);
	for(i=0;i<M;i++)
		if(fail(*(p1+i),jige,bad)!=NULL)
		{
			print(*(p1+i),i);
			no++;
		}
	if(no==0) printf("无%d门及以上不及格的学生\n",bad);
	printf("\n***平均成绩在%d分以上每门成绩在%d分以上的同学信息***\n",m,k);
	for(i=0;i<M;i++)
		if(great(*(p1+i),m,k)) 
		{
			print(*(p1+i),i);
			good++;
		}
	if(good==0) printf("无平均成绩在%d分以上每门成绩在%d分以上的同学"); 
} 

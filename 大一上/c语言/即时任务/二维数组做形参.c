//7.14
#include<stdio.h>
#define STU 3
#define CLASS 5

void ave1(float data[][CLASS],float ave[]){ //每个学生的平均分
	int i,j;
	float sum=0;
	for(i=0;i<STU;i++){
		for(j=0;j<CLASS;j++)
			sum+=data[i][j];
		ave[i]=sum/CLASS;
		sum=0;
	}
}

void ave2(float data[][CLASS],float ave[]){ //每门课的平均分
	int i,j;
	float sum=0;
	for(i=0;i<CLASS;i++){
		for(j=0;j<STU;j++)
			sum+=data[j][i];
		ave[i]=sum/STU;
		sum=0;
	}
}

void highest(float data[],int n){  //最高分所在的学生及其课程
	int i,numstu,numcla,a=0,b=0;
	float max=data[0];
	for(i=1;i<=STU*CLASS;i++){
		if(data[i]>max){
			max=data[i];
			b=i;
		}
	}
	numstu=b/CLASS+1;
	numcla=b%CLASS+1;
	printf("最高分为%.1f分，是第%d个学生的第%d门课程",max,numstu,numcla);
	printf("\n");
}

double var(float ave[],int n){  //求学生或课程的方差
	int i;
	double s=0,sum1=0,sum2=0;
	for(i=0;i<n;i++){
		sum1+=ave[i]*ave[i];
		sum2+=ave[i];
	}
	s=sum1/n-(sum2/n)*(sum2/n);
	return (s);
}

int main(){
	//4float score[STU][CLASS]={{70,70,70,70,70},{70,70,70,70,70},{70,70,70,70,70}};
	float score[STU][CLASS]={{70,70,70,70,70},{70,70,99.5,70,70},{70,70,70,70,70}};
	float ave_s[STU],ave_c[CLASS];
	int i,j;
	double s1,s2;
	printf("      ");
	for(i=0;i<CLASS;i++)    //打印原数据
		printf("课程%d   ",i+1);
	printf("\n");
	for(i=0;i<STU;i++){
		printf("学生%d  ",i+1);
		for(j=0;j<CLASS;j++)
			printf("%-8.1f",score[i][j]);
		printf("\n");
	}
	printf("\n");
	ave1(score,ave_s);    //打印学生平均分
	for(i=0;i<STU;i++){
		printf("第%d个学生平均分是%.2f",i+1,ave_s[i]);
		printf("\n");
	}
	printf("\n");
	ave2(score,ave_c);     //打印课程平均分
	for(i=0;i<CLASS;i++){
		printf("第%d门课程平均分是%.2f",i+1,ave_c[i]);
		printf("\n");
	}
	printf("\n");
	highest(score[0],15);    //最高分
	printf("\n");
	s1=var(ave_s,STU);       //方差
	s2=var(ave_c,CLASS);
	printf("学生平均分方差为%.3lf",s1);
	printf("\n");
	printf("课程平均分方差为%.3lf",s2);
	printf("\n");
	return 0;
}
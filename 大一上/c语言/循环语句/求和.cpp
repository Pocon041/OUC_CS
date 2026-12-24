//N个数字求和 ,平均值
#include<stdio.h>
#define N 5

int main()
{
	int i=0,a,sum=0;
	float aver=0;	
	while(i<N)
	{
		scanf("%d",&a);
		sum=sum+a;
		i++;
	}
	aver=(float)sum/N;
	printf("sum=%d\n",sum);
	printf("average=%.2f",aver);
	return 0;
}

#include<stdio.h>
#define N 10

int main()


{
	int max,a,i=1,n=1;
	printf("请输入一个数字："); 
	scanf("%d",&max);
	while(i<N)
	{
		printf("请输入一个数字：");
		scanf("%d",&a);
		if(a>max)
		{
			max=a;
			n=i+1;
		}
		i++;
	}
	printf("最大的数字是%d\n",max);
	printf("最大的数字是第%d个数",n);
	return 0; 
}

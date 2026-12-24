#include <stdio.h>
#define N 10

int main()
{
	int a, i = 1,max,n = 1;
	printf("请输入十个数字:");
	scanf("%d",&max);
	while(i<N)
	{
		scanf("%d",&a);
		if(a>max)
	 	{
			max = a;
			n = i + 1;
	 	}
		i = i + 1; 
	}
    printf("最大的数字为%d\n",max);
    printf("最大的数字是第%d个数",n);
    return 0;
}


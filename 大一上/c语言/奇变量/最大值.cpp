#include <stdio.h>
#define N 5

int main()
{
	int a, i=1,max;
	scanf("%d",&max);
	while(i<N)
		{
		scanf("%d",&a);
		if(a>max)
	 		max=a;
		i=i+1; 
		}
    printf("max=%d",max);
    return 0;
}

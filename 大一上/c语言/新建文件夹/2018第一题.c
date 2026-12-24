#include<stdio.h>
int add(int a)
{
	int sum=0;
	while(a)
	{
		sum+=a%10;  //sum=39     12     3
		a/=10;       //a=0     0     0
	}
	return(sum);
}
void main()			
{
	int n;
	scanf("%d",&n);
	while(n>=10) n=add(n);
	printf("The result is: %d\n",n);
}
#include<stdio.h>

int isperfect1(int n)
{
	int k,sum=1;
	for(k=2;k*k<=n;k++)
	{
		if(n%k==0)
		{
			if(k==n/k) sum=sum+k;
			if(k!=n/k) sum=sum+n/k+k;
		}
	}
	return(sum);
}

void isperfect2(int n)
{
	int k;
	printf("1");
	for(k=2;k<n;k++)
	{
		if(n%k==0) printf(",%d",k);
	}
	putchar('\n');
}

int main()
{
	int x,y,r=0;
	printf("1000000（含）以内的完数有：\n"); 
	for(x=3;x<=1e6;x++)
		if(x==isperfect1(x)) 
		{
			printf("%-7d因子为：",x);
			isperfect2(x);
			r++;
		}
	printf("共%d个!",r);
}
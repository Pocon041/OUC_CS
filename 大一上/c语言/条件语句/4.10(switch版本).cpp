#include<stdio.h>
#define N 100000

int main()
{
	double I,a=0.0;
	int n;
	printf("Please input a number:");
	scanf("%lf",&I);
	printf("profit is RMB %.2lf!",I);
	n=I/N;
	switch(n)
	{
		default:a=(I-1e6)*0.01;
				I=1e6; 
		case 10:a+=(I-1e6)*0.01;
				I=1e6;
		case 9: 
		case 8:
		case 7:
		case 6: a+=(I-6e5)*0.015;
			    I=6e5;
		case 5:
		case 4: a+=(I-4e5)*0.03;
				I=4e5;
		case 3:
		case 2: a+=(I-2e5)*0.05;
			    I=2e5;
		case 1: a+=(I-1e5)*0.075;
			    I=1e5;
		case 0: a+=I*0.1;
	}
	printf("\nCongratulations!\nYour bonus is %.2lf\n",a);
	return 0;	
}

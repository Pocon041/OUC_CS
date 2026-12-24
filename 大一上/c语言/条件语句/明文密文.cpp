#include<stdio.h>

int main()
{
	char c1,c2;
	printf("明文为：");
	c1=getchar();
	if(c1=='\n') {
		printf("密文为: \n"); 
		return 0;
	}
	printf("密文为："); 
	do 
	{
		if ((65<=c1&&c1<87)||(97<=c1&&c1<119))
			c2=c1+4;
		else if((c1>87&&c1<=90)||c1>=119)
			c2=c1-22;
		putchar(c2); 
	}while((c1=getchar())!='\n');
	putchar('\n');
	return 0;
}

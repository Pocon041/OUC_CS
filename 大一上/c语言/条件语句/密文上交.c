#include<stdio.h>

int main()
{
	char ch1,ch2;
	printf("明文为:");
	ch1=getchar();
	ch2=ch1;
	printf("密文为:");
	do 
		{
			if((64<ch1&&ch1<87)||(96<ch1&&ch1<119))
				ch2=ch1+4;
			else if((86<ch1<91)&&(118<ch1<123))	
				ch2=ch1-22;
			putchar(ch2);
			ch1=getchar();	
		}while(ch1!='\n');
	putchar('\n');
		
}

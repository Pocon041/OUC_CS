#include<stdio.h>
#include<string.h>


void longest(char str[],char max[])
{
    int i,j;
	char b[50];
	for(i=0;str[i]!='\0';i++)
	{
	    j=0;
		while(str[i]>='a' && str[i]<='z' || str[i]>='A' && str[i]<='Z')
			b[j++]=str[i++];
		b[j]='\0';
		if(strlen(b)>strlen(max))
			strcpy(max,b);
	}
}

int main()
{
    char str[100],max[45];
	max[0]='\0';
	printf("请输入一行字符：");
	gets(str);
	longest(str,max);
	printf("最长的单词是：");
	puts(max);
	return 0;
}
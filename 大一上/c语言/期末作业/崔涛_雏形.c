#include<stdio.h>
#include<string.h>
#include<stdlib.h>
#define N 2

void search_frequency(char folder[])
{
	FILE *fp;
	char a[30]="\0",ch,b[30]="\0",c[30]="\0",file[30]="\\\\p",temp[100]="\0";
	int fre=0,i;
	while(1)
	{
		fre=0;
		printf("请输入一个单词(不区分大小写,输入退出即可退出):");
		scanf("%s",a);
		if(strcmp(a,"退出")==0) break;
		strlwr(a);
		for(i=1;i<=N;i++)
		{
			strcpy(temp,folder);
			c[0]=i+'0';
			strcat(temp,file);
			strcat(temp,c);
			strcat(temp,".txt");
			if((fp=fopen(temp,"r"))==NULL)
			{
				printf("Error!\n");
				exit(0);
			}
			while((ch=fgetc(fp))!=EOF)
			{
				if(ch!='\n'&&ch!=' '&&ch!='.'&&ch!=','&&ch!='!'&&ch!='?'&&ch!='('&&ch!=')')
				{
					c[0]=ch;
					strcat(b,strlwr(c));
				}
				else
				{
					c[0]='\0';
					if(strcmp(b,a)==0) fre++;
					strcpy(b,c);
				}
			}
		}
		printf("%s总频率:%d\n\n",a,fre);
		fre=0;
	}
}

void search_location(char folder[])
{
	int words=0,para=1,i,con=0;
	FILE *fp;
	char a[30]="\0",b[30]="\0",c[30]="\0",ch,file[30]="\\\\p",temp[100]="\0";
	while(1)
	{
		con=0;
		printf("**********单词查找功能************\n");
		printf("请输入一个单词(不区分大小写,输入退出即可退出):");
		scanf("%s",a);
		if(strcmp(a,"退出")==0) break;
		strlwr(a);
		for(i=1;i<=N;i++)
		{
			strcpy(b,"\0");
			para=1;
			words=0;
			strcpy(temp,folder);
			c[0]=i+'0';
			strcat(temp,file);
			strcat(temp,c);
			strcat(temp,".txt");
			if((fp=fopen(temp,"r"))==NULL)
			{
				printf("Error!\n");
				exit(0);
			}
		while((ch=fgetc(fp))!=EOF)
		{
			if(ch!='\n'&&ch!=' '&&ch!='.'&&ch!=','&&ch!='!'&&ch!='?'&&ch!='('&&ch!=')'&&ch!='\''&&ch!='\"')
			{
				c[0]=ch;
				strcat(b,strlwr(c));
			}
			else if(ch=='\n')
			{
				c[0]='\0';
				words++;
				if(strcmp(b,a)==0)
				{
					con=1;
					printf("%d号文章%d段%d单词\n\n",i,para,words);
				}
				strcpy(b,c);
				para++;
				words=0;
			}
			else if(ch!=' ') continue;
			else if(ch==' ')
			{
				words++;
				if(strcmp(b,a)==0)
				{
					con=1;
					printf("%d号%d段%d单词\n\n",i,para,words);
				}
				c[0]='\0';
				strcpy(b,c);
			}
		}
		}
		if(con==0) printf("没有%s这个单词\n",a);
	}
}

void count_words(char folder[])
{
	FILE *fp;
	int para1,para=1,file1,words=0;
	char ch,file[30]="\\\\p",c[30]="\0",temp[100]="\0";
	while(1)
	{
		para=1;
		words=0;
		printf("请输入一个文件的段落号(输入两个-1即可退出):");
		scanf("%d%d",&file1,&para1);
		if(file1==-1&&para1==-1) break;
		strcpy(temp,folder);
		c[0]=file1+'0';
		strcat(temp,file);
		strcat(temp,c);
		strcat(temp,".txt");
		if((fp=fopen(temp,"r"))==NULL)
		{
			printf("Error!\n");
			exit(0);
		}
		while(para!=para1&&(ch=fgetc(fp))!=EOF) if(ch=='\n') para++;
		if(para==para1)
		{
			do
			{
				ch=fgetc(fp);
				if(ch==' '||ch=='('||ch==')'||ch=='\''||ch=='\"') words++;
			}while(ch!='\n');
			words++;
			printf("%d文章%d段共%d单词\n\n",file1,para1,words);
		}
		else printf("%d文章没有%d段\n\n",file1,para1); 
	}
}

int main()
{
	char folder[100]="\0";
	int t;
	printf("请输入文件夹地址:");
	scanf("%s",folder);
	while(1)
	{
		printf("\n(1)查找单词位置\n");
		printf("(2)统计段落单词数\n");
		printf("(3)统计某一单词词频\n");
		printf("请选择你的功能:");
		scanf("%d",&t);
		switch(t)
		{
			case 1:
					{
						search_location(folder);
						break;
					}
			case 2:
					{
						count_words(folder);
						break;
					}
			case 3:
					{
						search_frequency(folder);
						break;
					} 
		}
	}
}

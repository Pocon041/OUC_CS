#include<stdio.h>	
#include<string.h>
#include<ctype.h>
#include<stdlib.h>

#define MAX_FILE 10
#define MAX_FILE_NAME 100
#define MAX_PARA 50
#define MAX_WORD_LEN 50

char path[50];

void model()
{
    printf("*****功能选择区*****\n");
	printf("1.寻找单词位置\t2.查找某段的单词数\t3.查找单词词频\t4.替换\t5.查看高频词汇(次数>=5)\t0.退出\n");
    printf("请选择你想要的功能:"); 
}

void replace() 
{
    FILE *fp, *fp1;
    char oldwords[MAX_FILE_NAME] = {0}, newwords[MAX_FILE_NAME], ch[MAX_FILE_NAME],upnewwords[MAX_FILE_NAME],upoldwords[MAX_FILE_NAME];
    char filename[MAX_FILE_NAME],tpfilename[MAX_FILE_NAME];
    char file_count[MAX_FILE_NAME]; // 修改为字符串类型
    char c;
    int i,flag=0;
	while(1)
	{
	    printf("请输入你想修改的文章编号(输入0退出该功能)：");
	    scanf("%s", file_count); // 读取文件编号字符串
	    if(strcmp("0",file_count)==0)
	    {
	    	printf("\n\n");
	    	break;
		}
	    printf("请输入旧单词:");
	    scanf("%s", oldwords);
	    strcpy(upoldwords,oldwords);
	    oldwords[0]=tolower(oldwords[0]); 
	    upoldwords[0]=toupper(upoldwords[0]);
	    printf("请输入新单词:");
	    scanf("%s", newwords);
	    strcpy(upnewwords,newwords);
	    upnewwords[0]=toupper(upnewwords[0]);//首字母大写 
	    newwords[0]=tolower(newwords[0]);		//首字母小写 
	    sprintf(filename, "%s\\file(%s).txt",path, file_count);  // 更改文件名
	    sprintf(tpfilename, "%s\\temp.txt",path);
	    fp = fopen(filename, "r");
	    if (fp == NULL)
		{
	        printf("无法打开文件\n");
	        return;
	    }
	    fp1 = fopen(tpfilename, "w");
	    if (fp1 == NULL) 
	    {
	        printf("无法创建临时文件\n");
	        fclose(fp);
	        return;
	    }
	    while ((c = fgetc(fp)) != EOF) 
	    {
	        if (isalnum(c))
	        {
	            i = 0; 
	            while (isalnum(c) || c == '\'' || c == '-') 
	            {
	                ch[i] = c;
	                i++;
	                c = fgetc(fp);
	            }
	            ch[i] = '\0';
	            if (strcmp(oldwords, ch) == 0) 
	            {
	                fputs(newwords, fp1);
	                flag=1;
	            }
	            else if(strcmp(upoldwords,ch)==0)
				{
	                fputs(upnewwords, fp1);
	                flag=1;
	            } 
	            else 
	            {
	                fputs(ch, fp1);
	            }
	            fputc(c, fp1);
	        } 
	        else
	            fputc(c, fp1);
	    }
	    fclose(fp);
	    fclose(fp1);
	    remove(filename);  // 删除原文件
	    rename(tpfilename,filename);  // 重命名临时文件为原文件名	
	    if(flag==1) printf("修改成功\n\n");
		else printf("该文章中没有这个单词\n\n"); 	 
	} 
}

void search(int choice)
{
	FILE *fp;
    char word[MAX_WORD_LEN]={0},temp[MAX_WORD_LEN],ch[MAX_WORD_LEN]={0}; // 储存查找单词  
   	char filename[MAX_FILE_NAME];
	while(1)
	{
		int i,file_count=1,flag=0;
		int word_count=0,word_index=0,para=1; 	// 记录段落数和单词在该段的位置
		printf("请输入你想查找的单词(输入0退出该功能)：");
	    scanf("%s", word);
	    if(strcmp(word,"0")==0) 
		{
	    	printf("\n");
	    	break;
		}
	    strcpy(temp,word);
	    word[0]=tolower(word[0]);    //转换为小写
	    char c;
	    while(1)
	    {
			sprintf(filename,"%s\\file(%d).txt",path,file_count);	//更改文件名 
			if((fp=fopen(filename, "r"))==NULL) break;
	    	while((c=fgetc(fp))!= EOF)
	    	{
		        if(isalnum(c)) // 如果是字母或者数字 
		        {
		            i=0;
		            ch[i]=tolower(c); // 将首字母转换为小写形式
		            i++;
		            flag=0;
		            while(isalnum(c=fgetc(fp))||c=='\''||c=='-') // 读取单词
		            {
		                ch[i]=c; 
		                i++;
		            }
		            ch[i] = '\0';
		            word_count++;
		            if (strcmp(word, ch) == 0)
		            {
		            	if(choice==1)
		               		printf("第%d文件的第%d段第%d个字\t\t",file_count,para,word_count);
		               	word_index++;
		            }
		        }
		        if (c == '\n'&&flag==0) // 如果是换行符
		        {
		        	flag=1;
		            para++;
		            word_count = 0;
		        }
	    	}
	    	file_count++;
	    	fclose(fp);
	    	word_count=0;
	    	para=1;
		}
		if(choice==1&&word_index!=0) printf("\n\n");
		if(word_index==0)
		{
			printf("该单词在文件中没有出现\n\n");
			continue;
		}
	    if(choice==3) printf("%s的词频为%d\n\n",temp,word_index);
	} 
}

void count_word_in_para(int a[][MAX_PARA+1])
{
	int file,para;
	while(1)
	{
		while(1)
		{
			printf("请输入你需要访问的文章(输入0退出该功能)：");
			if(scanf("%d",&file) != 1) 
			{
				printf("输入错误，请重新输入\n");
				fflush(stdin); // 清空输入缓冲区
				continue;
			}
			if(file==0) {
				printf("\n");
				return;	
			}
			printf("请输入你要查询哪个段落的字数（输入0查询总字数）：");
			while(scanf("%d",&para) != 1) 
			{
				printf("输入错误，请重新输入\n");
				fflush(stdin); // 清空输入缓冲区
				printf("请输入你要查询哪个段落的字数（输入0查询总字数）：");
			}
			if(file < 0 || file > MAX_FILE || para < 0 || para > MAX_PARA) 
				printf("输入错误，请重新输入\n");
			else if(a[file][para]==0)
				printf("输入错误或此文件不存在，请重新输入或退出\n\n");
			else break;
		}
		if(para==0)
			printf("第%d文件的字数总数为%d\n\n",file,a[file][0]); 
		else 
			printf("第%d个文件第%d段的字数为%d\n\n",file,para,a[file][para]);     
	}
}

void process(int para[][MAX_PARA+1])
{    
	char ch; 
    int word_count=0,para_num = 1,sum = 0,flag=0; // word_count 统计字数,flag用于表示是否处理过换行符
    FILE *fp;
    int i=1;		//记录文件数 
	while(1)
	{
		char filename[MAX_FILE_NAME];
		sprintf(filename,"%s\\file(%d).txt",path,i);
		if ((fp = fopen(filename, "r")) == NULL) break;
		while ((ch = fgetc(fp)) != EOF)
    	{
	        if (isalnum(ch))		//如果是字母或者数字 
	        {
	        	flag=0;
	            while ((ch = fgetc(fp)) =='\'' ||isalnum(ch)||ch=='.'||ch=='-');
	            word_count++;
	        }
	        if (ch == '\n'&&flag==0)
	        {
	        	flag=1;
	            para[i][para_num] = word_count - sum;
	            sum = word_count;
	            para_num++;
	        }
    	}
	    para[i][para_num]=word_count-sum;		//处理最后一段 
	    para[i][0]=word_count;		//0代表总数 
	    word_count=sum=0;			//方便下一次记录 
	    para_num=1;
	    i++;
	    fclose(fp);
	}
}

struct word
	{
		char word[30];
		int count;
	}words[200]={"\0",0};

void bubble(struct word words1[],int num)
{
	int i,k;
	struct word t;
	for(i=1;i<num;i++)
	{
		for(k=0;k<num-i;k++)
		{
			if(words1[k].count<words1[k+1].count)
			{
				t=words1[k];
				words1[k]=words1[k+1];
				words1[k+1]=t;
			}
		}
	}
}

int judge(struct word words[200],int n)
{
	int i,j,k;
	char exclusion[50][30]={"have","such","its","the","she","he","I","you","it","something","like","your","our","as","with","we","and","a","to","am","is","are","in","on","off","of"};
	for(i=0;i<50;i++)
	{
		if(strcmp(words[n].word,exclusion[i])==0) return(1);
	}
	return(0);
}

void high_frequency()
{
	char temp[30],file_count[50],ch,c[30]="\0";
	FILE *fp;
	int i,n,max=0,j,k,con=1,choice=0,con1=0,num=0;
	struct word words1[20]={"\0",0};
	while(1)
	{
		for(i=0;i<200;i++)
		{
			words[i].count=0;
			strcpy(words[i].word,"\0");
		}
		max=0;
		strcpy(temp,"\0");
		strcpy(file_count,"\0");
		printf("请输入要打开的文件编号(输入0退出):");
		scanf("%d",&n);
		if(n==0) break;
		sprintf(file_count,"%s\\file(%d).txt",path,n);
		printf("*********请选择高频词汇查询相关功能*********\n1.查看所有高频词汇 2.仅查看关键词汇(词频最大):");
		scanf("%d",&choice);
		while(choice!=2&&choice!=1)
		{
			printf("非法输入，请重新输入:");
			scanf("%d",&choice);
		}
		if((fp=fopen(file_count,"r"))==NULL)
		{
			printf("Error to open %d.txt!",n);
			exit(0);
		}
		while((ch=fgetc(fp))!=EOF)
			{
				if(ch!='\n'&&ch!=' '&&ch!='.'&&ch!=','&&ch!='!'&&ch!='?'&&ch!='('&&ch!=')')
				{
					c[0]=ch;
					strcat(temp,strlwr(c));
				}
				else
				{
					c[0]='\0';
					con=1;
					for(i=0;i<200;i++)
					{
						if(strcmp(temp,words[i].word)==0)
						{
							words[i].count++;
							con=0;
							break;
						}
					}
					for(i=0;con==1&&i<200;i++)
					{
						if(words[i].word[0]=='\0')
						{
							strcpy(words[i].word,temp);
							break;
						}
					}
					strcpy(temp,"\0");
				}
			}
			fclose(fp);
			for(i=0;i<200;i++)
			{
				if(words[i].count!=0)
				{
					if(judge(words,i)==0)
					{
						if(words[max].count<words[i].count) max=i;
					}
				}
			}
			switch(choice)
			{
				case 2:
						{
							if(words[max].count>=5)
					{
						printf("高频词%s,词频为%d\n\n",words[max].word,words[max].count);
					}
					else printf("没有高频词\n\n");
						};break;
				case 1:
						{
							for(i=0;i<200;i++)
							{
								if(words[i].count!=0)
								{
									if(judge(words,i)==0&&words[i].count>=5)
									{
										for(j=0;j<20;j++)
										{
											if(words1[j].word[0]=='\0')
											{
												strcpy(words1[j].word,words[i].word);
												words1[j].count=words[i].count;
												num++;
												break;
											}
										}
										con1=1;
									}
								}
							}
							bubble(words1,num);
							for(i=0;i<num;i++)
								printf("%s %d\n",words1[i].word,words1[i].count);
							if(con1==0) printf("没有高频词汇\n");
						};break;
			}
			fclose(fp);
	}
	printf("\n\n");
}

int main()
{
	int choice;
	int para[MAX_FILE+1][MAX_PARA+1] = {0};
    char ch;
	printf("提醒：最多支持%d个文章，每个文章最多%d个段落\n\n请输入文件夹路径：",MAX_FILE,MAX_WORD_LEN);
	scanf("%s",path);
	process(para);
 	while(1)
 	{
	 	model();
	    scanf("%d",&choice);
	 	while(choice>5||choice<0)
	 	{
	 		printf("输入错误，请重新输入：");
	 		while(getchar()!='\n');
	 		scanf("%d",&choice);
		}
		switch(choice)
   		{
	    	case 1:search(1);break;
	    	case 2:count_word_in_para(para);break;
	    	case 3:search(3);break;
	    	case 4:replace();break; 
	    	case 5:high_frequency();break;
	    	case 0:	return 1;
		}
    }
    return 0;
}

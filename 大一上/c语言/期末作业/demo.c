#include<stdio.h>	
#include<string.h>
#include<ctype.h>

#define MAX_FILE 10
#define MAX_FILE_NAME 25
#define MAX_PARA 50

void model()
{
    printf("*****功能选择区*****\n");
	printf("1.寻找单词位置\t  2.查找某段的单词数\t3.查找单词词频\t  0.退出\n");
    printf("请选择你想要的功能："); 
}

void search(int choice)
{
	FILE *fp;
	int i,file_count=1;
    char word[MAX_FILE_NAME]={0},temp[MAX_FILE_NAME],ch[MAX_FILE_NAME]={0}; // 储存查找单词
    int word_count=0,word_index=0,para=1; 	// 记录段落数和单词在该段的位置
    printf("请输入你想查找的单词：");
    scanf("%s", word);
    strcpy(temp,word);
    word[0]=tolower(word[0]);    //转换为小写
    char c;	
    while(1)
    {
    	char filename[MAX_FILE_NAME];
		sprintf(filename,"D:\\class\\file(%d).txt",file_count);	//更改文件名 
		if((fp=fopen(filename, "r"))==NULL) break;
    	while((c=fgetc(fp))!= EOF)
    	{
	        if(isalnum(c)) // 如果是字母或者数字 
	        {
	            i=0;
	            ch[i]=tolower(c); // 将首字母转换为小写形式
	            i++;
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
	        if (c == '\n') // 如果是换行符
	        {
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
		return;
	}
    if(choice==3) printf("%s的词频为%d\n\n",temp,word_index);
}

void count_word_in_para(int a[][MAX_PARA+1])
{
	int file,para;
	printf("请输入你需要访问第几篇文章：");
	scanf("%d",&file);
	printf("请输入你要查询哪个段落的字数（输入0查询总字数）：");
	scanf("%d",&para);
	//printf("请输入你想查找的段落(x y表示查找第x个文件第y段，输入x 0可以输出总数):");
	//scanf("%d%d",&file,&n);
	if(para==0)
	{
		printf("第%d文件的字数总数为%d\n\n",file,a[file][0]);
		return;
	} 
	printf("第%d个文件第%d段的字数为%d\n\n",file,para,a[file][para]);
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
		sprintf(filename,"D:\\class\\file(%d).txt",i);
		//sprintf(filename,"ceshi(%d).txt",i);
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
	            para[i][para_num] = word_count-sum;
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

int main()
{
	int choice;
	int para[MAX_FILE+1][MAX_PARA+1] = {0};
    char ch;
	process(para);
 	while(1)
 	{
	 	model(); 
	    scanf("%d",&choice);
	 	while(choice>3||choice<0)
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
	    	case 0:	return 1;
		}
    }
    return 0;
}
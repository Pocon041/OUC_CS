#include <stdio.h>		//问题1 无法将数字作为字数统计。需要改进 
#include<string.h>
#include<ctype.h>

void model()
{
    printf("\n\n1.寻找单词位置\t2.查找某段的单词数\t3.查找单词词频\t0.退出\n");
    printf("请选择你想要的功能："); 
}

void find(FILE *fp,int m)
{
	int i;
    rewind(fp);
    char word[20] = {'\0'}, tem[20],ch[20] = {'\0'}; // 储存查找单词
    int words = 0,num=0, par = 1; // 记录段落数和单词在该段的位置
    printf("请输入你想查找的单词：");
    scanf("%s", word);
    strcpy(tem,word);
    for (i = 0; i < (int)strlen(word); i++)
    {
        word[i] = tolower(word[i]); // 将单词转换为小写形式
    }
    int c;
    while ((c = fgetc(fp)) != EOF)
    {
        if (isalpha(c)) // 如果是字母
        {
            int i = 0;
            ch[i] = tolower(c); // 将单词转换为小写形式
            i++;
            while (isalpha(c = fgetc(fp))||c=='\'') // 读取单词
            {
                ch[i] = tolower(c); // 将单词转换为小写形式
                i++;
            }
            ch[i] = '\0';
            words++;
            if (strcmp(word, ch) == 0)
            {
            	if(m==1)
               		printf("第%d段第%d个字\t\t", par, words);
               	num++;
            }
        }
        if (c == '\n') // 如果是换行符
        {
            par++;
            words = 0;
        }
    }
    if(m==3) printf("%s的词频为%d",tem,num);
}

void parnum(int a[])
{
	int n;
	printf("请输入你想查找的段落:");
	scanf("%d",&n);
	printf("第%d段的字数为%d",n,a[n]);
}

int main()
{
    char ch;
    int par[30] = {0}; // 统计每个段落的字数
    int words = 0, no = 1, choice,sum = 0; // words 统计字数
    FILE *fp;
    if ((fp = fopen("ceshi2.txt", "r+")) == NULL)
    {
        printf("input.txt文件打开失败");
        return 1;
    }
    while ((ch = fgetc(fp)) != EOF)
    {
        if (isalpha(ch))
        {
            while ((ch = fgetc(fp)) != ' ' && ch != '\n' && ch != EOF);
            words++;
        }
        if (ch == '\n')
        {
            par[no] = words - sum;
            sum = words;
            no++;
        }
    }
 	while(1)
 	{
	 	model(); 
	    scanf("%d",&choice);
	 	while(choice>3||choice<0)
	 	{
	 		printf("输入错误，请重新输入：");
	 		scanf("%d",&choice);
		}
		switch(choice)
   		{
	    	case 1:find(fp,1);break;
	    	case 2:parnum(par);break;
	    	case 3:find(fp,3);break;
	    	case 0: fclose(fp); // 关闭文件
					return 1;
		}
    }
    fclose(fp);
    return 0;
}

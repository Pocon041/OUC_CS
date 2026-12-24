#include<stdio.h>
#include<string.h>
#include<stdlib.h>
#include<ctype.h>

#define MAX_FILE 10
#define MAX_FILE_NAME 100
#define MAX_PARA 50
#define MAX_WORD_LEN 50
void replace() 
{
    FILE *fp, *fp1; // 声明文件指针
    char oldwords[MAX_WORD_LEN] = {0}, newwords[MAX_WORD_LEN], ch[MAX_WORD_LEN],upnewwords[MAX_WORD_LEN],upoldwords[MAX_WORD_LEN];
    char filename[MAX_FILE_NAME]; // 声明存储文件名的数组
    char file_count[MAX_FILE_NAME]; // 声明存储文件编号的数组
    char c; // 用于存储读取的字符
    int i,flag=0; // 声明整型变量和标志变量

    while(1) // 进入无限循环
    {
        printf("请输入你想修改的文章编号(输入0退出该功能)：");
        scanf("%s", file_count); // 读取文件编号字符串
        if(strcmp("0",file_count)==0) // 检查是否输入0，如果是则退出循环
        {
            printf("\n\n");
            break;
        }
        printf("请输入旧单词:");
        scanf("%s", oldwords);				  // 读取旧单词
        strcpy(upoldwords,oldwords); 		  // 复制旧单词到新的数组
        oldwords[0]=tolower(oldwords[0]); 	  // 将旧单词的首字母转换为小写
        upoldwords[0]=toupper(upoldwords[0]); // 将旧单词的首字母转换为大写
        printf("请输入新单词:");
        scanf("%s", newwords); 				  // 读取新单词
        strcpy(upnewwords,newwords); 		  // 复制新单词到新的数组
        upnewwords[0]=toupper(upnewwords[0]);  //将新单词的首字母转换为大写
        newwords[0]=tolower(newwords[0]);     //将新单词的首字母转换为小写
        sprintf(filename, "file%s.txt", file_count);  // 根据文件编号创建文件路径
        fp = fopen(filename, "r"); // 以只读方式打开文件
        if (fp == NULL) // 检查文件是否成功打开
        {
            printf("无法打开文件\n");
            return;
        }
        fp1 = fopen("input.txt", "w"); // 创建临时文件
        if (fp1 == NULL) // 检查临时文件是否成功创建
        {
            printf("无法创建临时文件\n");
            fclose(fp);
            return;
        }
        while ((c = fgetc(fp)) != EOF)  // 读取文件直到文件末尾
        {
            if (isalnum(c)) // 检查字符是否为字母或数字
            {
                i = 0; 
                while (isalnum(c) || c == '\'' || c == '-') // 读取连续的字母、单引号或连字符
                {
                    ch[i] = c; // 存储读取的字符
                    i++;
                    c = fgetc(fp); // 继续读取下一个字符
                }
                ch[i] = '\0'; // 在字符串末尾添加空字符
                if (strcmp(oldwords, ch) == 0)  // 检查是否找到旧单词
                {
                    fputc(' ',fp1); // 写入空格
					fputs(newwords, fp1); // 将新单词写入临时文件
                    flag=1; // 设置标志为1，表示找到并替换了旧单词
                }
                else if(strcmp(upoldwords,ch)==0) // 检查是否找到首字母大写的旧单词
                {
                    fputc(' ',fp1); // 写入空格
					fputs(upnewwords, fp1); // 将首字母大写的新单词写入临时文件
                    flag=1; // 设置标志为1，表示找到并替换了首字母大写的旧单词
                } 
                else 
                {
                    fputc(' ',fp1); // 写入空格
					fputs(ch, fp1); // 将读取的单词写入临时文件
                    
                }
            } 
            else
                fputc(c, fp1); // 将非字母和数字的字符写入临时文件
        }
        fclose(fp); // 关闭原文件
        fclose(fp1); // 关闭临时文件
        remove(filename);  // 删除原文件
        rename("file%s.txt", filename);  // 重命名临时文件为原文件名	
        if(flag==1) printf("修改成功\n\n"); // 输出修改成功的消息
        else printf("该文章中没有这个单词\n\n"); // 输出未找到旧单词的消息 
    } 
}

int main(){
	FILE* fp;
	fp=fopen("input.txt","r+");
	replace(fp);
}

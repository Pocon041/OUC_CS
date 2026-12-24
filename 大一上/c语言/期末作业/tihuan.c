#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

#define MAX_FILE_NAME 100
#define MAX_WORD_LEN  50

void replace() {
    FILE *fp, *fp1;
    char oldwords[MAX_WORD_LEN] = {0}, newwords[MAX_WORD_LEN], ch[MAX_WORD_LEN];
    char filename[MAX_FILE_NAME];
    char file_count[MAX_FILE_NAME]; // 修改为字符串类型
    char c;
    int i;

    printf("请输入你想修改的文章编号：");
    scanf("%d", file_count); // 读取文件编号字符串

    printf("请输入旧单词:");
    scanf("%s", oldwords);
    printf("请输入新单词:");
    scanf("%s", newwords);

    sprintf(filename, "file%d.txt", file_count);  // 更改文件名
    fp = fopen(filename, "r");
    if (fp == NULL) {
        printf("无法打开文件\n");
        return;
    }

    fp1 = fopen("temp.txt", "w");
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
                fputc(' ',fp1);
            }
            else 
            {
                fputs(ch, fp1);
                fputc(' ',fp1);
            }
        } 
        else
            fputc(c, fp1);
    }

    fclose(fp);
    fclose(fp1);

    remove(filename);  // 删除原文件
    rename("temp.txt", filename);  // 重命名临时文件为原文件名
}

int main() 
{
    replace();
    return 0;
}
#include <stdio.h>
#include <string.h>
#include <stdlib.h>

#define MAX_WORD 50
#define MAX_FILE_LEN 200000

// 函数声明，用于替换文件中的词
void replace(const char *oldword, const char *newword, char *article);

int main() {
    char oldword[MAX_WORD], newword[MAX_WORD];
    
    // 从用户获取替换前后的词
    printf("请输入替换前的词：");
    gets(oldword);
    printf("请输入替换后的词：");
    gets(newword);
    
    // 调用replace函数进行替换
    replace(oldword, newword, article);
    
    return 0;
}

// 函数定义，用于替换文件中的词
void replace(const char *oldword, const char *newword, char *article) {
    FILE *fp = fopen("ceshi1.txt", "r");
    if (fp == NULL) {
        perror("Error opening file");
        exit(0);
    }
    
    int i = 0, len = 0;
    while ((article[i] = fgetc(fp)) != EOF) {
        i++;
        len++;
    }
    article[len] = '\0'; // 确保字符串结束
    
    // 关闭文件
    fclose(fp);
    
    // 替换单词
    char *pos = strstr(article, oldword);
    while (pos) {
        // 找到旧词的结束位置
        pos += strlen(oldword);
        // 替换为新词
        char *newpos = strstr(pos, oldword);
        if (newpos) {
            *newpos = '\0'; // 截断旧词
            strcpy(pos, newword); // 复制新词
        } else {
            // 如果没有找到下一个旧词，直接复制新词
            strcpy(pos, newword);
        }
    }
    
    // 打印替换后的文章
    printf("替换后的文章：\n");
    printf("%s\n", article);
}

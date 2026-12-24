#include <stdio.h>
#include <string.h>
#include <stdlib.h>

#define MAX_FILE 10
#define MAX_FILE_NAME 100
#define MAX_PARA 50
#define MAX_WORD_LEN 50
// 子函数：replaceWord
void replaceWord(char *article, const char *oldWord, const char *newWord) {
    // 使用 strstr 函数找到文章中第一次出现旧单词的位置
    char *found = strstr(article, oldWord);
    if (found) {
        // 计算旧单词出现的位置
        int start = found - article;
        // 将后面的内容向后移动，为新单词腾出空间
        memmove(found + strlen(newWord), found + strlen(oldWord), strlen(found + strlen(oldWord)) + 1);
        // 将新单词复制到文章中
        memcpy(found, newWord, strlen(newWord));
    }
}

int main() {
    // 打开输入文件
    FILE *file = fopen("in.txt", "r");
    if (file == NULL) {
        perror("Error opening file");
        return 1;
    }

    // 获取文件大小
    fseek(file, 0, SEEK_END);
    long fileSize = ftell(file);
    fseek(file, 0, SEEK_SET);

    // 为文章内容分配内存
    char *article = (char *)malloc(fileSize + 1);
    // 读取文件内容到 article 中
    fread(article, 1, fileSize, file);
    article[fileSize] = '\0';

    // 关闭输入文件
    fclose(file);

    // 定义旧单词和新单词
    char oldWord[] = "a";
    char newWord[] = "b";

    // 调用 replaceWord 函数进行替换
    replaceWord(article, oldWord, newWord);

    // 打开输出文件
    FILE *outputFile = fopen("out.txt", "w");
    if (outputFile == NULL) {
        perror("Error opening file");
        return 1;
    }

    // 将替换后的文章内容写入输出文件
    fwrite(article, 1, strlen(article), outputFile);
    // 关闭输出文件
    fclose(outputFile);

    // 释放内存
    free(article);

    return 0;
}

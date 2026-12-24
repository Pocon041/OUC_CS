#include <stdio.h>
#include <stdlib.h>
#include <string.h>

// 替换文件中的指定字符串
void replaceWord(const char *filePath, const char *oldWord, const char *newWord) {
    // 打开文件
    FILE *file = fopen(filePath, "r+");
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }

    // 创建临时文件
    char buffer[1000];
    char *tempFile = "temp.txt";
    FILE *temp = fopen(tempFile, "w");
    if (temp == NULL) {
        printf("无法创建临时文件\n");
        fclose(file);
        return;
    }

    // 逐行读取文件内容
    while (fgets(buffer, 1000, file) != NULL) {
        // 在当前行中查找旧字符串
        char *pos = strstr(buffer, oldWord);
        if (pos != NULL) { // 如果找到了旧字符串
            int index = pos - buffer;
            buffer[index] = '\0'; // 在旧字符串的位置处插入字符串结束符，截断字符串
            fprintf(temp, "%s%s", buffer, newWord); // 写入新字符串
            fprintf(temp, "%s", pos + strlen(oldWord)); // 写入旧字符串后面的部分
        } else { // 如果没有找到旧字符串
            fprintf(temp, "%s", buffer); // 直接写入当前行内容
        }
    }

    // 关闭文件
    fclose(file);
    fclose(temp);

    // 删除原文件
    remove(filePath);
    // 将临时文件重命名为原文件名
    rename(tempFile, filePath);
    // 删除临时文件
    remove(tempFile);
}

int main() {
    const char *filePath = "ceshi4.txt";
    const char *oldWord = "a";
    const char *newWord = "b";

    // 调用替换函数
    replaceWord(filePath, oldWord, newWord);

    return 0;
}

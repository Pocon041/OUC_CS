#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

#define MAX_PARA 100
#define MAX_WORDS 100
#define MAX_WORD_LEN 50

typedef struct {
    char words[MAX_WORDS][MAX_WORD_LEN];
    int word_count;
} Paragraph;

void process_file(FILE* fp, FILE* fileData, int choice) {
    // 定义自然段数组
    Paragraph para[MAX_PARA];
    int para_count = 0;
    char word[MAX_WORD_LEN];
    int word_index = 0;
    int c;
    // 逐字符读取文件内容
    while ((c = fgetc(fp)) != EOF) {
        // 如果是字母或连字符，则将其转换为小写并存储在word中
        if (isalnum(c) || c == '-') {
            word[word_index++] = tolower(c);
        }
        // 如果是撇号，且前一个字符是字母，则将其存储在word中
        else if (c == '\'') {
            if (word_index > 0 && isalpha(word[word_index - 1])) {
                word[word_index++] = c;
            }
        }
        // 如果是空格或换行符，则将word存储在当前自然段的单词数组中
        else if (word_index > 0) {
            word[word_index] = '\0';
            if (para[para_count].word_count < MAX_WORDS) {
                strcpy(para[para_count].words[para[para_count].word_count], word);
                para[para_count].word_count++;
            }
            word_index = 0;
        }
        // 如果是换行符，则增加自然段计数器
        if (c == '\n') {
            para_count++;
            // 如果自然段计数达到最大值，则跳出循环
            if (para_count == MAX_PARA) {
                break;
            }
        }
    }
    // 如果到达文件末尾，则增加自然段计数器
    if (c == EOF) {
        para_count++;
    }
    // 如果word中还有单词未存储，则存储在当前自然段的单词数组中
    if (word_index > 0) {
        word[word_index] = '\0';
        if (para[para_count].word_count < MAX_WORDS) {
            strcpy(para[para_count].words[para[para_count].word_count], word);
            para[para_count].word_count++;
        }
    }

    // 根据用户选择进行不同的操作
    if (choice == 1) {
        // 查询单词
        char word_to_find[MAX_WORD_LEN];
        printf("请输入要查询的单词：");
        scanf("%s", word_to_find);

        int section_count = 0;
        int sections[MAX_PARA];
        // 遍历自然段数组，查找包含要查询单词的自然段
        for (int i = 0; i < para_count; i++) {
            for (int j = 0; j < para[i].word_count; j++) {
                if (strcmp(para[i].words[j], word_to_find) == 0) {
                    sections[section_count++] = i;
                }
            }
        }
        // 如果未找到要查询的单词，则输出提示信息
        if (section_count == 0) {
            printf("单词 \"%s\" 不在文件中。\n", word_to_find);
            return;
        }
        // 输出包含要查询单词的自然段及其位置
        for (int i = 0; i < section_count; i++) {
            int section = sections[i];
            int word_index_in_section = -1;
            for (int j = 0; j < para[section].word_count; j++) {
                if (strcmp(para[section].words[j], word_to_find) == 0) {
                    word_index_in_section = j;
                    break;
                }
            }
            if (word_index_in_section != -1) {
                printf("单词 \"%s\" 在第 %d 段，第 %d 个位置。\n", word_to_find, section + 1, word_index_in_section + 1);
            }
        }
    } else if (choice == 2) {
        // 查询段落字数
        int section_number;
        printf("请输入要查询的段落号（1-%d）：", para_count);
        scanf("%d", &section_number);
        // 如果输入的段落号不在有效范围内，则输出提示信息
        if (section_number < 1 || section_number > para_count) {
            printf("无效的段落号。\n");
            return;
        }
        // 输出指定段落的字数
        printf("第 %d 段有 %d 个字。\n", section_number, para[section_number - 1].word_count);
    } else if (choice == 3) {
        // 统计词频
        char word_to_count[MAX_WORD_LEN];
        printf("请输入要统计词频的单词：");
        scanf("%s", word_to_count);
        int word_count = 0;
        // 遍历自然段数组，统计指定单词出现的次数
        for (int i = 0; i < para_count; i++) {
            for (int j = 0; j < para[i].word_count; j++) {
                if (strcmp(para[i].words[j], word_to_count) == 0) {
                    word_count++;
                }
            }
        }
        // 输出指定单词出现的次数
        printf("单词 \"%s\" 出现了 %d 次。\n", word_to_count, word_count);
    }
}

int main() {
    FILE* fp;
    int choice;
    // 打开文件
    fp = fopen("input.txt", "r");
    if (fp == NULL) {
        printf("无法打开文件。\n");
        return 1;
    }
    // 输出功能菜单并获取用户选择
    printf("******文章查询功能******\n\n");
    printf("功能：1.查询单词\t 2.查询段落字数\t\t 3.统计词频\n");
    printf("请输入你的选择：");
    scanf("%d", &choice);
    // 处理文件并关闭文件
    process_file(fp, NULL, choice);
    fclose(fp);
    return 0;
}


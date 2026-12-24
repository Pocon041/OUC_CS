#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>
#define MAX_FILE 1    // 最多多少个文件
#define MAX_PARA 100   // 每个文件最多多少自然段
#define MAX_WORDS 400  // 每个自然段最多多少个单词
#define MAX_WORD_LEN 50   // 每个单词最长多少
typedef struct {
    char words[MAX_WORDS][MAX_WORD_LEN];
    int word_count;
} Paragraph;

void process_file(FILE* fp, void* fileData, int choice) {
    Paragraph para[MAX_PARA];
    int para_count = 0;
    char word[MAX_WORD_LEN];
    int word_index = 0;
    int c;
    while ((c = fgetc(fp)) != EOF) {
        if (isalnum(c) || c == '-') {
            word[word_index++] = tolower(c);
        }
        else if (c == '\'') {
            if (word_index > 0 && isalpha(word[word_index - 1])) {
                word[word_index++] = c;
            }
        }
        else if (word_index > 0) {
            word[word_index] = '\0';
            if (para[para_count].word_count < MAX_WORDS) {
                strcpy(para[para_count].words[para[para_count].word_count], word);
                para[para_count].word_count++;
            }
            word_index = 0;  // 重置word_index的值
        }
        if (c == '\n') {
            para_count++;
            if (para_count == MAX_PARA) {
                break;
            }
        }
    }
    if (c == EOF) {
        para_count++;
    }
    if (word_index > 0) {
        word[word_index] = '\0';
        if (para[para_count].word_count < MAX_WORDS) {  // 不越界
            strcpy(para[para_count].words[para[para_count].word_count], word);
            para[para_count].word_count++;
        }
    }

    if (choice == 1) {
        // 调用 find_word 函数查找单词
        char word_to_find[MAX_WORD_LEN];
        printf("请输入要查询的单词：");
        scanf("%s", word_to_find);

        int section_count = 0;
        int sections[MAX_PARA];
        for (int i = 0; i < para_count; i++) {
            for (int j = 0; j < para[i].word_count; j++) {
                if (strcmp(para[i].words[j], word_to_find) == 0) {
                    sections[section_count++] = i; // 记录单词出现的自然段
                }
            }
        }
        if (section_count == 0) {
            printf("单词 \"%s\" 不在文件中。\n", word_to_find);
            return;
        }

        // 打印每个出现的位置的详细信息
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
                              printf("单词 \"%s\" 是自然段 %d 中第 %d 个单词。\n", word_to_find, section+1, word_index_in_section+1);
            }
        }
    } else if (choice == 2) {
        // 查询段落字数
        int paragraph_number;
        printf("请输入要查询的自然段号：");
        scanf("%d", &paragraph_number);

        if (paragraph_number < 1 || paragraph_number > para_count) {
            printf("自然段号无效。\n");
            return;
        }

        printf("自然段 %d 中有 %d 个单词。\n", paragraph_number, para[paragraph_number - 1].word_count);
    } else if (choice == 0) {
        exit(0);
    } else {
    	printf("无效的选择\n");
	}
}

int main() {
    FILE* fp;
    int choice;
    if ((fp = fopen("ceshi2.txt", "r")) == NULL) {
        printf("打开文件失败！\n");
        exit(1);
    }
    printf("******文章查询功能******\n\n");
    while(1){
    	printf("功能：1.查询单词\t 2.查询段落字数\t\t 0.退出\n");
    	printf("请输入你的选择：");
    	scanf("%d", &choice);
    	process_file(fp, NULL, choice); // 调用 process_file 函数，使用 NULL 代替 fileData 结构体
		putchar('\n');
	}
	
    fclose(fp);
    return 0;
}


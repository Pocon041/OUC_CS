#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<ctype.h>  // 提供一些字符分类函数，如 isalpha, isdigit, isalnum 等

#define MAX_FILE 1    // 最多多少个文件
#define MAX_PARA 100   // 每个文件最多多少自然段
#define MAX_WORDS 400  // 每个自然段最多多少个单词
#define MAX_WORD_LEN 50   // 每个单词最长多少

typedef struct{
    char words[MAX_WORDS][MAX_WORD_LEN];  // 存储单词的数组
    int word_count;                       // 记录单词数量
} Paragraph;                             // 定义一个结构体来存储每个自然段的信息

void process_file(FILE* fp, void* fileData){
    // 处理文件内容
    Paragraph para[MAX_PARA];              // 定义一个数组来存储所有自然段的信息
    int para_count = 0;                     // 初始化段数
    char word[MAX_WORD_LEN];               // 定义一个数组来存储当前单词
    int word_index = 0;                     // 初始化当前单词在数组中的位置
    int c;                                 // 定义一个变量来存储读取到的字符

    // 循环读取文件内容
    while ((c=fgetc(fp))!=EOF){
        // 如果读取到的字符是字母或数字或下划线，则添加到 word 数组中
        if (isalnum(c)||c=='-'){
            word[word_index++]=tolower(c);  // 将字符转换为小写并添加到 word 数组中
        }
        // 如果读取到的字符是单引号，且 word 数组中已经有字符，则将单引号添加到 word 数组中
        else if(c == '\''){
            if(word_index>0&&isalpha(word[word_index-1])){
                word[word_index++]=c;
            }
        }
        // 如果读取到的字符是换行符，则将 word 数组添加到 para 数组中，并重置 word 数组和 word_index
        else if(c == '\n') {
            para_count++;                  // 段数加一
            if (para_count==MAX_PARA){   // 如果段数等于最大段数，则退出循环
                break;
            }
            word_index = 0;                  // 重置 word_index
        }
    }

    // 如果读取完文件后，word 数组中还有单词，则添加到 para 数组中
    if (c == EOF) {
        para_count++;
    }
    if(word_index>0){
        word[word_index]='\0';  // 为 word 数组添加一个空字符，表示单词结束
        if (para[para_count].word_count < MAX_WORDS){  // 如果当前段落的单词数没有达到最大值，则添加单词
            strcpy(para[para_count].words[para[para_count].word_count], word);
            para[para_count].word_count++;
        }
    }

    // 调用 find_word 函数查找单词
    const char* word_to_find;
    printf("请输入要查询的单词：");
    scanf("%s", word_to_find);

    // 初始化 sections 数组和 section_count
    int sections[MAX_PARA];
    int section_count = 0;

    // 遍历 para 数组，统计每个自然段中出现单词的次数
    for(int i = 0; i < para_count; i++){
        for(int j = 0; j < para[i].word_count; j++){
            if(strcmp(para[i].words[j], word_to_find) == 0){
                sections[section_count++] = i;  // 记录单词出现的自然段
            }
        }
    }

    // 判断是否找到单词
    if(section_count == 0){
        printf("单词 \"%s\" 不在文件中。\n", word_to_find);
        return;
    }

    // 打印单词出现的位置
    printf("单词 \"%s\" 在以下自然段出现：\n", word_to_find);
    for(int i = 0; i < section_count; i++){
        printf("%d ", sections[i] + 1);
    }
    printf("\n");

    // 打印每个出现位置的详细信息
    for(int i = 0; i < section_count; i++){
        int section = sections[i];
        int word_index_in_section = -1;
        for(int j = 0; j < para[section].word_count; j++){
            if(strcmp(para[section].words[j], word_to_find) == 0){
                word_index_in_section = j;
                break;
            }
        }
        if(word_index_in_section != -1){
            printf("单词 \"%s\" 是自然段 %d 中第 %d 个单词。\n", word_to_find, section + 1, word_index_in_section+1);
        }
    }
}

int find_word_in_paragraph(Paragraph* para, int para_count, const char* word){
    // 遍历 para 数组，查找单词出现的位置
    for(int i = 0; i < para_count; i++){
        for(int j = 0; j < para[i].word_count; j++){
            if(strcmp(para[i].words[j], word) == 0){
                return i;  // 返回单词出现的位置
            }
        }
    }
    return -1;  // 如果没有找到，返回 -1
}

int main(){
    FILE* fp;
    if((fp=fopen("ceshi2.txt","r"))==NULL){
        printf("error!\n");
        exit(0);
    }
    process_file(fp, NULL); // 调用 process_file 函数，使用 NULL 代替 fileData 结构体
    fclose(fp);
    return 0;
}

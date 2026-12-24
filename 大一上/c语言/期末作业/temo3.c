#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<ctype.h>
#define MAX_FILE 1    //最多多少个文件
#define MAX_PARA 100   //每个文件最多多少自然段
#define MAX_WORDS 400  //每个自然段最多多少个单词
#define MAX_WORD_LEN 50   //每个单词最长多少
typedef struct{
    char words[MAX_WORDS][MAX_WORD_LEN];
    int word_count;
}Paragraph;
void process_file(FILE* fp, void* fileData){
    Paragraph para[MAX_PARA];
    int para_count = 0;
    char word[MAX_WORD_LEN];
    int word_index = 0;
    int c;
    while ((c=fgetc(fp))!=EOF){
        if (isalnum(c)||c=='-'){
            word[word_index++]=tolower(c);
        }
        else if(c == '\''){
            if(word_index>0&&isalpha(word[word_index-1])){
                word[word_index++]=c;
            }
        }
        else if(word_index>0){
            word[word_index]='\0';
            if(para[para_count].word_count < MAX_WORDS){
                strcpy(para[para_count].words[para[para_count].word_count], word);
                para[para_count].word_count++;
            }
            word_index = 0;  // 重置word_index的值
        }
        if (c=='\n') {
            para_count++;
            if (para_count==MAX_PARA){
                break;
            }
        }
    }
    if (c == EOF) {
        para_count++;
    }
    if(word_index>0){
        word[word_index]='\0';
        if (para[para_count].word_count < MAX_WORDS) {  //不越界
            strcpy(para[para_count].words[para[para_count].word_count], word);
            para[para_count].word_count++;
        }
    }
    // 调用 find_word 函数查找单词
    const char* word_to_find;
    printf("请输入要查询的单词：");
    scanf("%s", word_to_find);
    
    int section_count = 0;
    int sections[MAX_PARA];
    for(int i = 0; i < para_count; i++){
        for(int j = 0; j < para[i].word_count; j++){
            if(strcmp(para[i].words[j], word_to_find) == 0){
                sections[section_count++] = i; // 记录单词出现的自然段
            }
        }
    }
    if(section_count == 0){
        printf("单词 \"%s\" 不在文件中。\n", word_to_find);
        return;
    }
    
   /* // 打印出现的段落
    printf("单词 \"%s\" 在以下自然段出现：\n", word_to_find);
    for(int i = 0; i < section_count; i++){
        printf("%d ", sections[i] + 1);
    }
    printf("\n");*/
    
    // 打印每个出现的位置的详细信息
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
    
	
	printf("自然段数量：%d\n", para_count);
    for (int i = 0; i < para_count; i++) {
        printf("自然段 %d 的单词数量：%d\n", i + 1, para[i].word_count);
    }
}

/*int find_word_in_paragraph(Paragraph* para, int para_count, const char* word){
    int sections[MAX_PARA];
    int section_count = 0;
    for(int i = 0; i < para_count; i++){
        for(int j = 0; j < para[i].word_count; j++){
            if(strcmp(para[i].words[j], word) == 0){
                sections[section_count++] = i; // 记录单词出现的自然段
            }
        }
    }
    if(section_count == 0){
        return -1; // 如果没有找到，返回 -1
    }
    return sections[0]; // 返回第一个出现的位置
}*/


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

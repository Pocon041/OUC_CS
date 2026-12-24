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
typedef struct{
    Paragraph para[MAX_PARA];
    int para_count;
}FileData;

int process_file(FILE* fp, FileData* fileData){
    fileData->para_count = 0;
    int para_index = 0;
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
            if(fileData->para[para_index].word_count < MAX_WORDS){
                strcpy(fileData->para[para_index].words[fileData->para[para_index].word_count], word);
                fileData->para[para_index].word_count++;
            }
            word_index = 0;  // 重置word_index的值
        }
        if (c=='\n') {
            para_index++;
            fileData->para_count++;
            if (fileData->para_count==MAX_PARA){
                break;
            }
        }
    }
    if (c == EOF) {
        para_index++;
        fileData->para_count++;
    }
    if(word_index>0){
        word[word_index]='\0';
        if (fileData->para[para_index].word_count < MAX_WORDS) {  //不越界
            strcpy(fileData->para[para_index].words[fileData->para[para_index].word_count], word);
            fileData->para[para_index].word_count++;
        }
    }
    return fileData->para_count;
}

int main(){
    FILE* fp;
    FileData fileData;
    if((fp=fopen("ceshi2.txt","r"))==NULL){
        printf("error!\n");
        exit(0);
    }
    int para_count = process_file(fp, &fileData);
    fclose(fp);
    // 打印结果
    printf("自然段数量：%d\n", para_count);
    for (int i = 0; i < para_count; i++) {
        printf("自然段 %d 的单词数量：%d\n", i+1, fileData.para[i].word_count);
    }
}

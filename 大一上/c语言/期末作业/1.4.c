#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<ctype.h>

#define MAX_FILE 1    // 最多多少个文件
#define MAX_PARA 100   // 每个文件最多多少自然段
#define MAX_WORDS 400  // 每个自然段最多多少个单词
#define MAX_WORD_LEN 50   // 每个单词最长多少

// 单个文件的信息包含各个自然段的信息，自然段的数量
// 自然段的信息有单词和单词的数量
typedef struct{
    char words[MAX_WORDS][MAX_WORD_LEN];
    int word_count;
}Paragraph;

typedef struct{
    Paragraph para[MAX_PARA];
    int para_count;
}FileData;

void loadFiles(const char *folderPath, FileData *fileData){
    FILE* file;
    fileData->para_count = 0;
    char filePath[MAX_WORD_LEN];
    snprintf(filePath, sizeof(filePath), "%s/input.txt", folderPath);
    if((file = fopen(filePath, "r")) == NULL){
        printf("无法打开文件 %s\n", filePath);
        exit(0);
    }
    char line[1000];
    int word_count = 0; // 用于计数当前段落的单词数
    while(fgets(line, sizeof(line), file) != NULL){
        // 去除标点并转换为小写
        for(int i = 0; line[i]; i++){
            if (ispunct(line[i])){
                line[i] = ' ';
            } 
            else {
                line[i] = tolower(line[i]);
            }
        }
        char *token = strtok(line, " ");
        while(token != NULL){
            // 将单词存储到fileData中
            if (word_count < MAX_WORDS && strlen(token) < MAX_WORD_LEN){
                strcpy(fileData->para[fileData->para_count].words[word_count], token);
                word_count++;
            }
            token = strtok(NULL, " ");
        }
        // 当遇到换行符时，认为是一个新的段落
        if (line[strlen(line) - 1] == '\n' || word_count == MAX_WORDS){
            word_count = 0; // 重置单词计数
            fileData->para_count++; // 增加段落计数
        }
    }
    fclose(file); 
}

// 在文件数据中搜索单词
void Search(const char *word, const FileData *fileData) {
    // 搜寻单词在文件中的位置并返回
    int n=0;
    //遍历每一段的每一个单词
    for(int i=0; i<fileData->para_count;i++) {
        for(int j=0;j<fileData->para[i].word_count;j++) {
            if (strcmp(word, fileData->para[i].words[j]) == 0) {
                printf("'%s'是第%d段的第%d个单词\n", word, i+1, j+1);
                n++;
            }
        }
    }
    if(n==0) printf("没有这个单词！\n");
}

// 统计指定段落的单词数
int countParagraphWords(int paraNum, const FileData *fileData) {
    if (paraNum > 0 && paraNum <= fileData->para_count) {
        return fileData->para[paraNum-1].word_count; // 返回指定段落的单词数
    } else {
        return -1; // 返回-1表示无效的段落号
    }
}

// 统计单词在所有文件中出现的次数
int countWordFrequency(const char *word, const FileData *fileData) {
    int frequency = 0;
    for (int i = 0; i < fileData->para_count; i++) {
        for (int j = 0; j < fileData->para[i].word_count; j++) {
            if (strcmp(word, fileData->para[i].words[j]) == 0) {
                frequency++; // 单词出现次数加一
            }
        }
    }
    return frequency; // 返回单词出现次数
}

int main(){
    char folderPath[MAX_WORD_LEN] = "input.txt";
    FileData fileData;
    loadFiles(folderPath, &fileData); // 加载文件数据
    
    char searchWord[MAX_WORDS] = "paper";
    Search(searchWord, &fileData); // 搜索单词

    printf("请输入需要统计单词数的某个段落：");
    int paraNum = 0;
    scanf("%d", &paraNum);
    int wordCount = countParagraphWords(paraNum, &fileData); // 统计指定段落的单词数
        if (wordCount != -1) {
        printf("第%d段共有%d个单词\n", paraNum, wordCount);
    } else {
        printf("无效的段落\n");
    }

    char wordFrequency[MAX_WORDS];
    printf("请输入你要统计词频的单词：");
    scanf("%s", wordFrequency);
    int frequency = countWordFrequency(wordFrequency, &fileData); // 统计单词出现次数
    printf("'%s'的词频是: %d\n", wordFrequency, frequency);
    
    return 0;
}
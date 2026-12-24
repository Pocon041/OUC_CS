#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<ctype.h>

#define MAX_FILE 1    //最多多少个文件
#define MAX_PARA 100   //每个文件最多多少自然段
#define MAX_WORDS 400  //每个自然段最多多少个单词
#define MAX_WORD_LEN 50   //每个单词最长多少

//单个文件的信息包含各个自然段的信息，自然段的数量
//自然段的信息有单词和单词的数量
typedef struct{
	char words[MAX_WORDS][MAX_WORD_LEN];
	int word_count;
}Paragraph;

typedef struct{
	Paragraph para[MAX_PARA];
	int para_count;
}FileData;



//FileData filedata[MAX_FILE];    目前是一个文本文档的搜索

void loadFiles(FILE* fp,FileData* fileData){
	fileData->para_count=1;
	char line[1000]; //每一行的文本
	int word_count=0; //当前段落的单词数
	while(fgets(line,sizeof(line),fp)!=NULL)
		for(int i=0;line[i];i++){
			if(ispunct(line[i])){
				line[i]=' ';
			}
			else{
				line[i]=tolower(line[i]);
			}
		}
		char* token=strtok(line," ");
		while(token != NULL){    //未到末尾
            // 将单词存储到fileData中
            strcpy(fileData->para[fileData->para_count].words[word_count], token);
            word_count++;
            token = strtok(NULL, " ");
        }
        if (line[strlen(line) - 1] == '\n' || word_count == MAX_WORDS){
            word_count = 0; // 重置单词计数
            fileData->para_count++; // 增加段落计数
    	}
}



int main(){
	FILE* fp;
	FileData fileData;
		
	if((fp=fopen("input.txt","r"))==NULL){
		printf("error!\n");
		exit(0);
	}
	
	loadFiles(fp,&fileData);
	printf("%d\n",fileData.para_count);
	printf("%d\n",fileData.para[1].word_count);
	
	
	fclose(fp);
}
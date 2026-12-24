#include<stdio.h>
#include<string.h>
#include<stdlib.h>
#define MAX_WORD 50
#define MAX_FILE_LEN 200000


void replace(char oldword[], char newword[]){
	FILE *fp = fopen("ceshi1.txt", "r");
    if (fp == NULL) {
        perror("Error opening file");
        exit (0);
    }
	char article[MAX_FILE_LEN];
	int i=0,len;
	while ((article[i] = fgetc(fp)) != EOF) {
		i++;
	}
	article[i]='\0';
	len=strlen(article);
	for(i=0;i<len;i++);
		printf("%c",article[i]);
		
	fclose(fp);
}


int main(){
	char oldword[MAX_WORD], newword[MAX_WORD];
	/*printf("ÇëÊäÈëÌæ»»Ç°µÄ´Ê£º");
	gets(oldword);
	printf("ÇëÊäÈëÌæ»»ºóµÄ´Ê£º");
	gets(newword);*/
	replace(oldword,newword);
}
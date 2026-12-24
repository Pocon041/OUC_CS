#include<stdio.h>
#include<string.h>

int main(){
	char str[100];
	char str2[50];
	char max[50];
	max[0]='\0';   //切记要初  始化
	printf("请输入原文：");
	gets(str);
	int i,j;
	for(i=0;str[i]!='\0';i++){
		j=0;
		while(str[i]>='a'&&str[i]<='z'||str[i]>='A'&&str[i]<='Z'){
			str2[j++]=str[i++];
		}
		str2[j]='\0';
		if(strlen(str2)>strlen(max)){
			strcpy(max,str2);
		}
	}
	printf("最长的单词是：");
	puts(max);
}
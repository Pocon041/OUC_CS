#include<stdio.h>
#include<stdlib.h>
#include<string.h>

int main(){
	char str[3][10],temp[10];
	gets(str[0]);
	gets(str[1]);
	gets(str[2]);
	int i,j;
	for(i=0;i<2;i++){
		for(j=i+1;j<3;j++){
			if(strcmp(str[i],str[j])>0){
				strcpy(temp,str[i]);
				strcpy(str[i],str[j]);
				strcpy(str[j],temp);
			}
		}
	}
	FILE *fp;
	if((fp=fopen("1.txt","w"))==NULL){
		printf("error\n");
		exit(0);
	}
	for(i=0;i<3;i++){
		fputs(str[i],fp);
		fputc('\n',fp);
	}
	printf("\n´æ´¢³É¹¦\n");
	fclose(fp);
}
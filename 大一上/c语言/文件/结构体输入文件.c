#include<stdio.h>
#include<stdlib.h>

struct student{
	char name[50];
	int score;
}stu[2];

#define N 2

void save(){
	FILE *fp;
	if((fp=fopen("1.txt","a+"))==NULL){
		printf("error");
		exit(0);
	}
	for(int i=0;i<N;i++){
		fprintf(fp,"%-8s%4d",stu[i].name,stu[i].score);
		fputc('\n',fp);
	}
}

int main(){
	for(int i=0;i<N;i++){
		scanf("%s%d",stu[i].name,&stu[i].score);
	}
	save();
	while(fread(fp,sizeof(struct student),1,))
}
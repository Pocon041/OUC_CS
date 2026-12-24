#include<stdio.h>

void copy(char* path_from,char* path_to){
	FILE* fp_read=NULL;
	FILE* fp_write=NULL;
	char ch=!EOF;
	fp_read = fopen(path_from, "r");
    if (fp_read == NULL){
		printf("出错了\n");
	}
	fp_write=fopen(path_to,"w");
	while((ch=fgetc(fp_read))!=EOF){
		fputc(ch,fp_write);
	}
	fclose(fp_read);
	fclose(fp_write);
}

void add(char* path_from,char* path_to){
	FILE* fp_read=NULL;
	FILE* fp_add=NULL;
	char ch=!EOF;
	fp_read = fopen(path_from, "r");
	if (fp_read == NULL){
		printf("出错了\n");
	}
	fp_add=fopen(path_to,"a");
	fputc('\n',fp_add);
	while((ch=fgetc(fp_read))!=EOF){
		fputc(ch,fp_add);
	}
	fputc('\n',fp_add);
	fclose(fp_read);
	fclose(fp_add);
}


int main(){
	copy("history.txt","E:\backup.dat");
	printf("以前的日记保存成功！\n");
	add("diary.txt","history.txt");
	printf("当前日记已加入历史日记！\n");
	return 0;
}
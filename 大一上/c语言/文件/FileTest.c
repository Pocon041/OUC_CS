#include<stdio.h>

int main(){
	FILE *fp1,*fp2,*fp3;
	int n=0;
	char ch,str[10];
	fp1=fopen("file1.dat","r");
	while(!feof(fp1)){
		fgetc(fp1);   //消化一个字符，统计字符数的作用
		n++;
	}
	printf("%d\n",n);  //由于EOF也被计算了一次，故n会多一个
	
	rewind(fp1);
	fp2=fopen("file2.dat","w");
	while(!feof(fp1)){
		ch=fgetc(fp1);
		printf("%c",ch);
		fputc(ch,fp2);
	}
	
	putchar('\n');
	
	rewind(fp1);
	fp3=fopen("file3.dat","w+");
	while((ch=fgetc(fp1))!=EOF)   //正确操作
		fputc(ch, fp3);
		
	fputs("\n",fp3);
	fputs("abc\n",fp3);		//此处不会自动添加换行符
	fputs("def\n",fp3);
	
	rewind(fp3);
	while(fgets(str,10,fp3)!=NULL)  //换行符会被一并读入
		puts(str);
		
	rewind(fp3); 			//这段代码会多打印一行def
	while(!feof(fp3)){
		fgets(str,10,fp3);
		puts(str);
	}
	
	fclose(fp3);
	fclose(fp2);
	fclose(fp1);
	return 0;
}

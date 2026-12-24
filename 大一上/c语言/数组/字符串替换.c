#include<stdio.h>
#include<string.h>

int main(){
	char m_str[100];
	char a_str[100];
	char b_str[100];
	char new_str[100]="\0";
	char* ptr;
	printf("请输入母串：");
	gets(m_str);
	printf("请输入A子串：");
	gets(a_str);
	printf("请输入B字串：");
	gets(b_str);
	
	while((ptr=strstr(m_str,a_str))!=NULL){ //在母串中查找A子串
		*ptr='\0'; //将查找到的A子串替换为'\0'
		strcat(new_str,m_str); //将A子串前面的部分加入新串
		strcat(new_str,b_str); //将B子串加入新串
		strcpy(m_str,ptr+strlen(a_str)); //将指针指向A子串后面的部分
		}
	strcat(new_str,m_str);//将最后一部分加入新串
	printf("新串为：\n");
	puts(new_str);
}
#include<stdio.h>
#include<string.h>

int main(){
	char str[100]="abc123 132aa 12345";
	char *p=str;
	int count=0;
	while((*p)!='\0'){
		if(*p>='0'&&*p<='9'){
			count++;
			p++;
			while(*p>='0'&&*p<='9'){
				p++;
			}
		}
		else p++;
	}
	printf("%d",count);
}
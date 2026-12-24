#include<stdio.h>

int main(){
	char a[100];
	gets(a);
	char b[100];
	char *from,*to;
	from=a;
	to=b;
	while(*to++=*from++)
		;
	printf("result comes as:");
	puts(b);
}
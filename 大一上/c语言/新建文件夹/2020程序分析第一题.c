#include<stdio.h>
#define N 20

void main(){
	char str[N];
	int i,n;
	scanf("%d",&n);
	for(i=0;i<2*n-1;i++){
		str[i]='*';
	}
	str[i]='\0';
	for(i=0;i<n;i++){
		puts(str);
		str[i]=' ';
		str[2*(n-1)-i]='\0';
	}
}
#include<stdio.h>
#include<string.h>

void numtos(int num,char s[]){
	static int i=0;
	if(num>0){
		s[i++]=num%10+'0';
		numtos(num/10,s);
	}
}

void reverse(char s[]){
	char t;
	int i,j=strlen(s)-1;
	for(i=0;i<j;i++,j--){
		t=s[i];
		s[i]=s[j];
		s[j]=t;
	}
}

int main(){
	char str[12];
	int n;
	scanf("%d",&n);
	numtos(n,str);
	reverse(str);
	puts(str);
	return 0;
}
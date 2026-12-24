#include<stdio.h>

void swap(int a,int b){
	int t;
	t=a;
	a=b;
	b=t;
}

int main(){
	int m,n,t;
	scanf("%d%d",&m,&n);
	swap(m,n);
	t=m;
	m=n;
	n=t;
	printf("%d %d",m,n);
}
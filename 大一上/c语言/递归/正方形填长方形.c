#include<stdio.h>

void swap(int m, int n){
	int t;
	m=t;
	m=n;
	n=t;
}

int square(int m, int n){
	if(m<n) swap(m,n);
	if(m%n==0) return(m/n);
	else return(m/n+square(n,m%n));
}

int main(){
	int m,n,num;
	printf("请输入长方形的两条边长：");
	scanf("%d%d",&m,&n);
	num=square(m,n);
	printf("最少%d个正方形可以填满这个长方形",num);
}
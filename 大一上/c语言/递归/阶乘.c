//求n！
#include<stdio.h>

int fact(long long int n){
	if(n==0) return(1);
	else return(n*fact(n-1));
}

int main(){
	long long int n,ans;
	printf("请输入一个数：");
	scanf("%lld",&n);
	ans=fact(n);
	printf("阶乘为：%lld",ans);
	printf("\n");
	return 0;
}
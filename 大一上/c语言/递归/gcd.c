//最大公因数
#include<stdio.h>

int gcd(m,n){
	if(m<n) {
		printf("error");
		return 0;
	}
	if(m%n==0) return n;
	if(m%n!=0) return (n,m%n);
}

int main(){
	int m,n,ans;
	printf("请输入两个正整数（第一个数不小于第二个数）：");
	scanf("%d%d",&m,&n);
	ans=gcd(m,n);
	printf("最大公因数为%d\n",ans);
}
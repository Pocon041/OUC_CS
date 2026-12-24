#include<stdio.h>

int gcd(int a,int b){
	int x;
	while(1){
		x=a%b;
		a=b;
		b=x;
		if(b==0) 
			return a;
	}
}

int main(){
	int a,b,c,d,e;
	int ans;
	scanf("%d%d%d%d%d",&a,&b,&c,&d,&e);
	ans=a*b/gcd(a,b);
	ans=c*ans/gcd(c,ans);
	ans=d*ans/gcd(d,ans);
	ans=e*ans/gcd(e,ans);
	printf("%d\n",ans);
}
#include<stdio.h>

double P(int n,double x){
	if(n==0) return(1);
	else if(n==1) return(x);
	else if(n>=1) return(((2*n-1)*x*P(n-1,x)-(n-1)*P(n-2,x))/n);
	else return 0;
}

int main(){
	double x,ans;
	int n;
	printf("ÇëÊäÈëx , n = ");
	scanf("%lf%d",&x,&n);
	ans=P(n,x);
	printf("ans=%.6lf",ans);
	printf("\n");
}
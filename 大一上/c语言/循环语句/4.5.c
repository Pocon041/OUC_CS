#include<stdio.h>

int main(){
	int a,n,sum=0;
	scanf("%d%d",&a,&n);
	for(int i=0;i<n;i++){
		sum+=a+a*10*i;
	}
	printf("%d\n",sum);
}
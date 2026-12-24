#include<stdio.h>

int main(){
	int n;
	scanf("%d",&n);
	int a[8]={0};
	int i=0,count=1;
	while(n/2!=0){
		a[i]=n%2;
		n/=2;
		i++;
		count++;
	}
	a[i]=n;
	
	printf("%d",count);
	putchar(' ');
	for(int j=count-1;j>=0;j--){
		printf("%d",a[j]);
	}
	printf("\n");
	return 0;
}
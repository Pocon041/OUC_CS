//6.2
#include<stdio.h>
#define N 7
void bubble(int a[],int n){
	int i,j,t;
	for(j=0;j<n-1;j++){
		for(i=0;i<n-1-j;i++){
			if(a[i]>a[i+1]){
				t=a[i];
				a[i]=a[i+1];
				a[i+1]=t;
			}
		}
	}
}

int main(){
	int i,n=N;
	int a[n];
	printf("请输入%d个整数：",n);
	for(i=0;i<n;i++)
		scanf("%d",&a[i]);
	printf("正序为：");
	bubble(a,n);
	for(i=0;i<n;i++)
		printf("%d ",a[i]);
	printf("\n");
}
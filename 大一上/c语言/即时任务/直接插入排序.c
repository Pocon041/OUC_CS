#include<stdio.h>
#define N 5

void insert(int a[],int n){
	int temp,i,j;
	for(i=1;i<n;i++){
		temp=a[i];
		for(j=i-1;j>=0&&a[j]>temp;j--)
			a[j+1]=a[j];
		a[j+1]=temp;
	}
}

int main(){
	int a[N];
	int i;
	printf("请输入%d个正整数：",N);
	for(i=0;i<N;i++)
		scanf("%d",&a[i]);
	insert(a,N);
	printf("正序为：");
	for(i=0;i<N;i++)
		printf("%d ",a[i]);
	printf("\n");
}
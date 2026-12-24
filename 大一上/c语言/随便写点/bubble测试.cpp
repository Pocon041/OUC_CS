//冒泡排序法
#include<stdio.h>
#define N 5

void bubble(int a[],int n){
	int k,j,i,t;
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
	int i,t;
	int a[N];
	printf("请输入%d个数字:",N);
	for(i=0;i<N;i++)
		scanf("%d",&a[i]);
	bubble(a,N);
	printf("正序为：");
	for(i=0;i<N;i++)
		printf("%d ",a[i]);
	printf("\n");
	return 0;
}
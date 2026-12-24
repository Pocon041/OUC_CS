#include<stdio.h>

void InsertSort(int a[],int n){
	int temp,i,j;
	for(i=1;i<n;i++){
		if(a[i]<a[i-1]){
			temp=a[i];
			for(j=i-1;j>=0&&temp<a[j];j--)
				a[j+1]=a[j];
			a[j+1]=temp;
		}
	}
}

int main(){
	int n,i;
	printf("请输入一个整数：");
	scanf("%d",&n);
	int a[n];
	printf("请输入排序的数:");
	for(i=0;i<n;i++)
		scanf("%d",&a[i]);
	InsertSort(a,n);
	printf("排序结果为：");
	for(i=0;i<n;i++)
		printf("%d ",a[i]);
	printf("\n");
}

	
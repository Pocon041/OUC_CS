//6.2
#include<stdio.h>
#define N 6

void select(int a[],int n){
	int i,j,k,t;
	for(i=0;i<n-1;i++){
		k=i;
		for(j=i+1;j<n;j++){
			if(a[k]<a[j]) k=j;
			if(k!=i){
				t=a[k];
				a[k]=a[i];
				a[i]=t;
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
	select(a,n);
	printf("逆序为：");
	for(i=0;i<n;i++)
		printf("%d ",a[i]);
	printf("\n");
	return 0;
}
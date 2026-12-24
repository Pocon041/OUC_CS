#include<stdio.h>
#define N 7

void swap(int a[],int i,int j){
	int temp;
	temp=a[i];
	a[i]=a[j];
	a[j]=temp;
}

void quick(int a[],int left,int right){
	int i,last=left;
	if(left>=right) return;
	swap(a,left,(left+right)/2);
	for(i=left+1;i<=right;i++){
		if(a[i]<a[left]) swap(a,++last,i);
	if(left!=last) swap(a,left,last);
	quick(a,left,last-1);
	quick(a,last+1,right);
	}
}

int main(){
	int i,a[10];
	printf("Please input %d intergers£º",N);
	for(i=0;i<N;i++)
		scanf("%d",a+i);
	quick(a,0,N-1);
	printf("After sorted, the consequence is£º");
	for(i=0;i<N;i++)
		printf("%2d",a[i]);
	putchar('\n');
}

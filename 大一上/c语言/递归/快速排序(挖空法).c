#include<stdio.h>
#define N 7

int partition(int a[], int left, int right){
	int i=left, j=right, key=a[left];
	while(i<j){
		while(i<j&&a[j]>=key){
			j--;
		}
		a[i]=a[j];
		while(i<j&&a[i]<=key){
			i++;
		}
		a[j]=a[i];
	a[i]=key;
	return(i);
	}
}

void QuickSort(int a[],int l, int r){
	int q;
	if(l<r){
		q=partition(a,l,r);
		QuickSort(a,l,q-1);
		QuickSort(a,q+1,r);
	}
}

int main(){
	int i;
	int a[N]={4,3,6,9,7,1,2};
	printf("Before sort:");
	for(i=0;i<N;i++)
		printf("%3d",a[i]);
	QuickSort(a,0,N-1);
	printf("\nAfter sorted:");
	for(i=0;i<N;i++)
		printf("%3d",a[i]);
	printf("\n");
	return 0;
}
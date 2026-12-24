#include<stdio.h>

int main(){
	int a[8]={1,2,3,4,5,6,7,8};
	int i=2;
	int* p;
	p=a;
	//p=&a[0]
	printf("a[%d]=%d",i,a[i]);
	printf("\n*(a+%d)=%d",i,*(a+i));
	printf("\n*(p+%d)=%d\n",i,*(p+i));
	return 0;
}
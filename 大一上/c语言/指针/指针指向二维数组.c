#include<stdio.h>

int main(){
	int a[3][2]={1,2,3,4,5,6};
	int (*p)[2],*p1;
	int i,j;
	p=a;
	
	for(i=0;i<3;i++){
		for(j=0;j<2;j++){
			printf("%2d",*(*(p+i)+j));
		}
		printf("\n");
	}
	
	/*p1=*(p+3);
	printf("*(*p) = %d\n",*(*p));
	printf("*(*(p)+1) = %d\n",*(*(p)+1));
	printf("*(*(p+1)+1) = %d\n",*(*(p+1)+1));   //*(p+i)为第i行,*(*(p+i)+j)为第i行向后第j个
	printf("p1[-1] = %d\n",p1[-1]);*/
}
#include<stdio.h>
#define N 3
#define M 4

int main(){
	int a[N][M]={{1,2,3,4},{5,6,7,8},{9,10,11,12}};
	//int a[3][4]={{1,2,3,13},{5,6,8,7},{9,10,11,12}};
	int i,j,max,max1,k,flag;
	printf("原二维数组为：\n");
	for(i=0;i<N;i++){
		for(j=0;j<M;j++)
			printf("%-4d",a[i][j]);
		printf("\n");
	}
	for(i=0;i<N;i++){
		max=a[i][0];
		max1=0;
		for(j=0;j<M;j++){
			if (a[i][j]>max){
				max=a[i][j];
				max1=j;
			}
		}
		flag=1;
		for(k=0;k<N;k++){
			if(max>a[k][max1]){
				flag=0;
				break;
			}
		}
		if(flag){
			printf("鞍点的值为%d,在第%d行第%d列",max,i+1,max1+1);
		}
	}
	if(!flag)
		printf("鞍点不存在");
	return 0;
}
#include<stdio.h>

int main(){
	int a[3][5]={{1,2,9,4,5},{2,3,11,5,4},{3,4,13,6,1}};
	int i,j,m,n,g=0;
	for(i=0;i<3;i++){
		for(j=0;j<5;j++){
			printf("%4d",a[i][j]);
		}
	putchar('\n');
	}
	
	for(i=0;i<3;i++){
		n=0;
		for(j=1;j<5;j++){
			if(a[i][j]>a[i][n])   n=j;
		}
		m=0;
		for(j=1;j<3;j++){
			if(a[j][n]>a[m][n]) m=j;
		}
		if(i==m){
			printf("%d",a[m][n]);
			g=a[m][n];
		}
	}
	
	if(g==0){
		printf("error");
	}
}
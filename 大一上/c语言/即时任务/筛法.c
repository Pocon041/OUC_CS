//6.1
#include<stdio.h>
#include<stdbool.h>
#define N 1
//#define N 100000000

bool a[N+1]={false};

int main(){
	register int i,j;
	if(N==1||N==0){
	printf("0");
	return 0;
	}
	for(i=3;i*i<N;i+=2){
		if(!a[i]){
			for(j=i*i;j<N+1;j+=2*i)
			a[j]=true;
		}
	}
	for(i=3,j=1;i<N+1;i+=2){
		if(!a[i])
			j++;
	}
	printf("%d \n",j);
}

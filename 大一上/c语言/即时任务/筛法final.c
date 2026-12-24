//6.1
#include<stdio.h>
#include<stdbool.h>
#define N 100000000

bool a[N+1]={false};

int main(){
	int i,j;
	if(N<=1){
	printf("%d以内一共有0个素数\n",N);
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
	printf("%d以内一共有%d个素数\n",N,j);
}
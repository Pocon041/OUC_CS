//Çón!
#include<stdio.h>
#define N 10

int fact(int n){
	static int f=1;
	f=f*n;
	return(f);
}

int main(){
	int i;
	for(i=1;i<=N;i++){
		printf("%d!=%d\n",i,fact(i));
	}
}
#include<stdio.h>
#define N 1000000

int isperfect(int n){
	int i,sum=1;
	for(i=2;i*i<n;i++){
		if(n%i==0){
			if(n/i==i) sum+=i;
			else sum+=i+n/i;
		}
	}
	return (sum);
}

void printnum(int n){
	int i;
	printf("1");
	for(i=2;i<n;i++){
		if(n%i==0){
			printf(",%d",i);
		}
	}
	printf("\n");
}

int main(){
	int i;
	for(i=2;i<N;i+=2){
		if(i==isperfect(i)){
			printf("%-7d是完数",i);
			printf("因子是：");
			printnum(i);
		}
	}
}
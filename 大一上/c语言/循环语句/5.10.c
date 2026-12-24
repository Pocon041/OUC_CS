#include<stdio.h>

double f(int i){
	return (i+1.0)/i;
}

int main(){
	int i=1;
	double sum=0;
	for(i=1;i<=20;i++){
		sum+=f(i);
	}
	printf("%lf",sum);
}
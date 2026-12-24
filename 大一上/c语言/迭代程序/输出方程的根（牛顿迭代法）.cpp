//5.1
#include<stdio.h>
#include<math.h>

double f(double x){
	return(2*x*x*x-4*x*x+3*x-2);
}

double f1(double x){
	return(6*x*x-8*x+3);
}

int main(){
	double x1=1.5,x0;
	while(fabs(x1-x0)>=1e-7){
		x1=x0;
		x0=x0-f(x0)/f1(x0);
	}
	printf("root=%.6lf",x1);
	printf("\n");
}
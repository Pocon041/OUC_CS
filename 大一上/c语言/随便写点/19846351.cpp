#include<stdio.h>
#include<stdlib.h>
#include<math.h>
#define N 1000000

double fsin(double x){
	return(sin(x));
}

double fcos(double x){
	return(cos(x));
}

double fexp(double x){
	return(exp(x)+1);
}

double integral1(double(*p)(double), double a, double b){			 //矩形法
	int i;
	double x=a,h,sum=0;
	h=(b-a)/N;
	for(i=0;i<N;i++){
		x+=h;
		sum+=(*p)(x)*h;
	}
	return (sum);
}


double integral2(double(*p)(double), double a, double b){			//梯形法
	int i;
	double h=(b-a)/N;
	double sum=0.5*((*p)(a)+(*p)(b));
	for(int i=0;i<N;i++){
		sum+=(*p)(a+(i+0.5)*h);
	}
	return h*sum;
}

int main(){
	int choice;
	double a=0,b=0;
	double (*p)(double);
	printf("1.sin(x)		2.cos(x)		3.exp(x+1)		0.exit\n");
	printf("Please choose one: ");
	while (1){
		if (scanf("%d", &choice) != 1) {
			printf("Error! Please input a number.\n");
			while (getchar() != '\n');  // 清空输入缓冲区
			continue;
		}
		switch (choice){
			case 0:
				exit(0);
			case 1: 
				p=fsin;
				break;
			case 2:
				p=fcos;
				break;
			case 3:
				p=fexp;
				break;
			default:
				printf("Error! Please input again: ");
				continue;
		}
		printf("Please input the lower and upper: ");
		if (scanf("%lf %lf", &a, &b) != 2) {
			printf("Error! Please input two numbers.\n");
			while (getchar() != '\n');  // 清空输入缓冲区
			continue;
		}
		
		double result1 = integral1(p, a, b);      //矩形
		double result2 = integral2(p, a, b);	 //梯形
		
		printf("Result using rectangular method: %lf\n", result1);
		printf("Result using trapezoidal method: %lf\n", result2);
	}
}

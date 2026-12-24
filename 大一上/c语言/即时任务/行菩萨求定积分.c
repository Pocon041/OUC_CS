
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

double integral2(double a,double b,double (*p)(double)) {   //梯形法
    double h=(b-a)/N;
    double sum=0.5*(p(a)+p(b));
    for (int i=1;i<N;i++) {
        sum+=p(a+i*h);
    }
    return h*sum;
}


double integral1(double a,double b,double (*p)(double)) {     //矩形法
    double h=(b-a)/N;
    double sum=0;
    for (int i=0;i<N;i++) {
        sum+=p(a+(i+0.5)*h);
    }
    return h*sum;
}

int main(){
	int choice;
	double a=0,b=0;
	double (*p)(double);
	printf("1.sin(x)		2.cos(x)		3.exp(x+1)		0.exit");
	printf("\nPlease choose one:");
	while (1){
		if (scanf("%d",&choice)!=1){
			printf("Error! Please input again:");
		while(getchar()!='\n'); 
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
		scanf("%lf%lf",&a,&b);
		
		//double result=integral1(a,b,p);       //矩形
		double result=integral2(a,b,p);	 		//梯形
		
		//printf("Result=%.6lf",result);
		printf("Result=%.6lf",result);
		printf("\n");
		printf("\n1.sin(x)		2.cos(x)		3.exp(x+1)		0.exit");
		printf("\nPlease choose one:");
	}
}

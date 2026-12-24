//5.1
#include <stdio.h>
#include <math.h>

double f(double x){
	return (2 * x * x * x - 4 * x * x + 3 * x - 2);
}

int main(){
	double a = -10.0, b = 10.0, x;
	while (fabs(a - b) >= 1e-7){
		x = (a + b) / 2;
		if (f(a)*f(x) > 0) a=x;
		else b=x;	
	}
	printf("root=%.6lf",a);
	printf("\n");

}

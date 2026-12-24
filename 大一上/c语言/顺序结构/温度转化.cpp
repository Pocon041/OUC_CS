#include<stdio.h>
int main() {
	double c,f;
	printf("温度为多少摄氏度") ;
	scanf("%lf",&f);
	c=5.0/9.0*(f-32);
	printf("华氏度为%0.2lf",c);
	return 0;
}

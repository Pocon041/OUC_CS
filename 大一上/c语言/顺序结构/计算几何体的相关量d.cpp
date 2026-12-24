#include<stdio.h>
#include<math.h>
#define pai 3.1415926

int main()
{
	double r,h,c,s,sq,vq,v,i=1; 
	printf("圆半径是,圆柱的高是：");
	scanf("%lf%lf",&r,&h);
	c = 2 * pai * r;
	s = pai * r * r;
	sq = 4*pai*r;
	vq = 4/3*pai*r*r*r;
	v = s*h;
	printf("圆的周长是：%.2lf,",c);
	printf("\n圆的面积是：%.2lf,",s);
	printf("\n球的表面积是：%.2lf,",sq);
	printf("\n球的体积是：%.2lf,",vq);
	printf("\n圆柱的体积是：%.2lf\n",v);
	return 0;
}

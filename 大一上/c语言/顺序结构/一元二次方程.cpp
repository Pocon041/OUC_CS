#include<stdio.h>
#include<math.h>

int main()
{
    double a,b,c;
    double x1,x2,p,q,d;
    printf("请输入a,b,c:");
    scanf("%lf%lf%lf",&a,&b,&c);
    d=b*b-4*a*c;
    p=-b/(2*a);
    q=sqrt(d)/(2*a); 
    if (d<0)
        printf("该方程无解");
    else
    {
        x1=p+q;
        x2=p-q;
        printf("方程的两个根为%lf\t%lf",x1,x2);            
    } 
    return 0;
}

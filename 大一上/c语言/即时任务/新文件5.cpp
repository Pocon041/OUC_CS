#include <stdio.h>  
#include <math.h>  
  
double legendre(int n, double x) {  
    if (n == 0) {  
        return 1;  
    } else if (n == 1) {  
        return x;  
    } else {  
        return ((2 * n - 1) * x * legendre(n-1, x) - (n-1) * legendre(n-2, x)) / n;  
    }  
}  
  
int main() {  
    int n;  
    double x;  
    printf("ÇëÊäÈë n ºÍ x£º");  
    scanf("%d%lf", &n, &x);  
    printf("P%d(%g) = %g\n", n, x, legendre(n, x));  
    return 0;  
}
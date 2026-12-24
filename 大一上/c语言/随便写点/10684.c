#include <stdio.h>
#include <stdlib.h>
#include <math.h>

// 定义积分函数的指针类型
typedef double (*IntegrateFuncPtr)(double);

// 定义被积函数
double sinx(double x) {
    return sin(x);
}

double cosx(double x) {
    return cos(x);
}

double expx(double x) {
    return (exp(x)+1);
}

// 梯形法求定积分
double trapezoidalIntegrate(double a, double b, int n, double (*func)(double)) {
    double h = (b - a) / n;
    double sum = 0.5 * (func(a) + func(b));
    for (int i = 1; i < n; i++) {
        sum += func(a + i * h);
    }
    return h * sum;
}

// 矩形法求定积分
double rectangularIntegrate(double a, double b, int n, double (*func)(double)) {
    double h = (b - a) / n;
    double sum = 0;
    for (int i = 0; i < n; i++) {
        sum += func(a + (i + 0.5) * h);
    }
    return h * sum;
}

int main() {
    while (1) {
        int choice;
        printf("请选择要积分的函数：\n");
        printf("1. sin(x)\n");
        printf("2. cos(x)\n");
        printf("3. exp(x)\n");
        printf("0. 退出\n");
        scanf("%d", &choice);

        if (choice == 0) {
            exit(0);
        }

        IntegrateFuncPtr funcPtr;
        if (choice < 1 || choice > 3) {
            printf("输入不合法，请重新输入\n");
            continue;
        }

        switch (choice) {
            case 1:
                funcPtr = sinx;
                break;
            case 2:
                funcPtr = cosx;
                break;
            case 3:
                funcPtr = expx;
                break;
        }

        double a, b;
        int n;
        printf("请输入定积分的下限a、上限b和分割数n：\n");
        scanf("%lf %lf %d", &a, &b, &n);

        double result1 = trapezoidalIntegrate(a, b, n, funcPtr);
        double result2 = rectangularIntegrate(a, b, n, funcPtr);

        printf("使用梯形法求得的定积分结果为：%.10lf\n", result1);
        printf("使用矩形法求得的定积分结果为：%.10lf\n", result2);
    }

    return 0;
}

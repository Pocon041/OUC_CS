#include <stdio.h>
#include <time.h>

// 递归方式实现斐波那契数列
long long int fibonacci_recursive(int n) {
    if (n == 1 || n == 2) {
        return 1;
    }
    return fibonacci_recursive(n - 1) + fibonacci_recursive(n - 2);
}


int main() {
    clock_t start, end;
    double cpu_time_used;
    int i; 
    // 递归方式计算斐波那契数列
    start = clock();
    for (i = 1; i <= 50; i++) {
        printf("F(%d) = %lld\n", i, fibonacci_recursive(i));
    }
    end = clock();
    cpu_time_used = ((double) (end - start)) / CLOCKS_PER_SEC;
    printf("递归方式运行时间：%f 秒\n", cpu_time_used);

    return 0;
}

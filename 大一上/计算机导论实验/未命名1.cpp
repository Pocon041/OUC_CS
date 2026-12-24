#include <stdio.h>
#include <time.h>

// 迭代方式实现斐波那契数列
int fibonacci_iterative(int n) {
    int a = 1, b = 1;
    for (int i = 3; i <= n; i++) {
        int temp = a + b;
        a = b;
        b = temp;
    }
    return b;
}

int main() {
    clock_t start, end;
    double cpu_time_used;

    // 迭代方式计算斐波那契数列
    start = clock();
    for (int i = 1; i <= 50; i++) {
        printf("F(%d) = %d\n", i, fibonacci_iterative(i));
    }
    end = clock();
    cpu_time_used = ((double) (end - start)) / CLOCKS_PER_SEC;
    printf("迭代方式运行时间：%f 秒\n", cpu_time_used);

    return 0;
}

#include <stdio.h>
#define N 9

void swap(int *p, int *q) {
    int t;
    t = *p;
    *p = *q;
    *q = t;
}

void pull(int a[], int n, int m) {
    int k = m % N, i;
    for (i = 0; i < (N - k) / 2; i++)
        swap(&a[i], &a[N - 1 - k - i]);
    for (i = 0; i < k / 2; i++)
        swap(&a[N - k + i], &a[N - 1 - i]);
    for (i = 0; i < N / 2; i++)
        swap(&a[i], &a[N - 1 - i]);
}

int main() {
    int a[N] = {1, 2, 3, 4, 5, 6, 7, 8, 9}, i, n;
    printf("原数组为：");
    for (i = 0; i < N; i++)
        printf("%d ", a[i]);
    printf("\n");
    printf("请输入一个整数：");
    scanf("%d", &n);
    printf("变换后的数组为：");
    pull(a, N, n);
    for (i = 0; i < N; i++)
        printf("%d ", a[i]);
    printf("\n");
}

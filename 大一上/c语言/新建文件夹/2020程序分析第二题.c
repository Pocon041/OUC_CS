#include <stdio.h>

#define N 6
int count;

void print(int a[], int mk[], int n) {
    int i;
    printf("Case %d: ", count);
    for (i = 0; i < n; i++) {
        if (mk[i] != 0) {
            printf("%d ", a[i]);
        }
    }
    putchar('\n');
}

void load(int v, int start, int a[], int mk[], int n) {
    int i;
    if (v == 0) {
        count++;
        print(a, mk, n);
        return;
    }
    for (i = start; i < n; i++) {
        if (a[i] <= v) {
            mk[i] = 1;
            load(v - a[i], i + 1, a, mk, n);
            mk[i] = 0;
        }
    }
}

int main() {
    int a[N] = {1, 7, 4, 3, 5, 2}, mark[N] = {0}, v = 10;
    load(v, 0, a, mark, N);
    if (count) {
        printf("Total: %d\n", count);
    } else {
        printf("No solution!\n");
    }
    return 0;
}

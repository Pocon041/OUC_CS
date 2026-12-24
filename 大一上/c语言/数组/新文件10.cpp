#include<stdio.h>

int bi_search(int a[], int bot, int top, int num) {
    int mid;
    if (top < bot) return bot;
    mid = (bot + top) / 2;
    if (a[mid] == num) return mid;
    else if (a[mid] < num) return bi_search(a, mid + 1, top, num);
    else return bi_search(a, bot, mid - 1, num);
}

void insert(int a[], int num) {
    int i, n = sizeof(a) / sizeof(a[0]);
    int index = bi_search(a, 0, n - 1, num);
    for (i = n - 1; i >= index; i--) {
        a[i + 1] = a[i];
    }
    a[index] = num;
}

int main() {
    int num, i;
    int a[10] = {2, 3, 5, 7, 8, 9, 11};
    printf("原数组为：");
    for (i = 0; i < 7; i++) {
        printf("%d ", a[i]);
    }
    printf("\n请输入插入的数据：");
    scanf("%d", &num);
    insert(a, num);
    printf("插入后的数组为：");
    for (i = 0; i < 9; i++) {
        printf("%d ", a[i]);
    }
    return 0;
}

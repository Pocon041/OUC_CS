#include<stdio.h>
#include<math.h>
#define N 8

int c[N];
int b[92][8]; // 保存所有解决方案
int count = 0; // 解决方案计数器

int place(int r) {
    int i;
    for(i = 0; i < r; i++) {
        if(c[i] == c[r] || abs(c[i] - c[r]) == abs(i - r))
            return 0;
    }
    return 1;
}

void search(int r) {
    int i;
    if(r == N) {
        for(i = 0; i < N; i++) {
            b[count][i] = c[i];
        }
        count++;
    } else {
        for(i = 0; i < N; i++) {
            c[r] = i;
            if(place(r)) {
                search(r + 1);
            }
        }
    }
}

int main() {
    int n, b1;
    printf("请输入测试组数：");
    scanf("%d", &n);
    search(0); // 预先计算所有解决方案

    while(n--) {
        scanf("%d", &b1);
        for(int i = 0; i < N; i++) {
            printf("%d", b[b1 - 1][i]+1); // 输出第b个解决方案
        }
        printf("\n");
    }
    return 0;
}

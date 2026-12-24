#include <stdio.h>
#include <time.h>
#include <stdlib.h>

#define N 1000
#define M 3
int s[M] = {0, 0, 0};

//求出目前处理作业的时间和最小的机器号
int min(int m) {
    int min = 0;
    int i;
    for (i = 1; i < m; i++) {
        if (s[min] > s[i]) {
            min = i;
        }
    }
    return min;
}
//求最终结果（最长处理时间）
int max(int s[], int num) {
    int max = s[0];
    for (int i = 1; i < num; i++) {
        if (max < s[i])
            max = s[i];
    }
    return max;
}
//机器数大于待分配作业数
int setwork1(int t[], int n) {
    int i = 0;
    for (; i < n; i++) {
        s[i] = t[i];
    }
    int ma = max(s, N);
    return ma;
}
//机器数小于待分配作业数
int setwork2(int t[], int n) {
    int i;
    int mi = 0;
    for (i = 0; i < n; i++) {
        mi = min(M);
        printf("\n");
        printf("接下来由%d号机器处理任务%d\n", mi + 1, i + 1);
        s[mi] = s[mi] + t[i];
    }
    int ma = max(s, M);
    return ma;
}
int main() {
    //随机生成处理时间
    int i;
    int t[N];
    srand((unsigned)time(NULL));
    for (i = 0; i < N; i++) {
        t[i] = rand() % 100 + 1;
        printf("%d   ", t[i]);
    }

    int maxtime;
    if (M >= N)
        maxtime = setwork1(t, N);
    else
        maxtime = setwork2(t, N);
    printf("%d台机器中", M);
    printf("最多耗费时间为：%d\n", maxtime);
    printf("由%d台机器", M);
    printf("处理的最短时间为：%d\n", maxtime);

    return 0;
}

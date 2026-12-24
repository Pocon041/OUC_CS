#include<stdio.h>
#include<string.h>

int match(char s1[], int n, char s2[], int m) {
    int i;
    for (i = 0; i <= n - m; i++) {
        int j = 0;
        while (j < m) {
            if (s1[i + j] != s2[j]) break;
            j++;
        }
        if (j == m) return i;
    }
    return -1;
}

int main() {
    char s1[8] = {'a', 'b', 'a', 'b', 'b', 'a', 'b'};
    char s2[8];
    printf("目标串为：");
    puts(s1);
    printf("请输入模式串：");
    gets(s2);
    if (match(s1, 8, s2, 8) != -1) {
        printf("匹配成功，起始位置为 %d\n", match(s1, 8, s2, 8));
        return 0;
    } else {
        printf("匹配失败\n");
        return 0;
    }
}

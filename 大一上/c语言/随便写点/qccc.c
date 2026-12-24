#include <stdio.h>
#include <string.h>

int main()
{
    int a[26], i, j, len, flag, num, n, k, no = 0;
    char str[30];

    while (1)
    {
        scanf("%d", &n);
        if (n == 0) {
            break; // 当输入为0时结束循环
        }
        num = 0;
        for (k = 0; k < n; k++)
        {
            flag = 0;
            memset(a, 0, sizeof(a)); // 将数组a初始化为0
            scanf("%s", str);
            len = strlen(str);
            for (i = 0; i < len; i++)
                a[str[i] - 'a']++;
            if (a[str[0] - 'a'] == len) flag = 1;
            for (i = 0; i < 26; i++)
            {
                if (a[i] == 0) continue;
                for (j = i + 1; j < 26; j++)
                {
                    if (a[j] != 0 && a[j] == a[i]) flag = 1;
                }
            }
            if (flag == 0) num++;
        }
        no++;
        printf("Case %d: %d\n", no, num);
    }
    return 0;
}
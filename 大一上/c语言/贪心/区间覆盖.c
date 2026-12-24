#include <stdio.h>
#include <math.h>

#define MAX 10005

struct Sprinkler {
    int x; // 喷水装置的横坐标
    int r; // 喷水装置的半径
};

int main()
{
    int N;
    scanf("%d", &N);

    while (N--) {
        int n, w, h;
        scanf("%d%d%d", &n, &w, &h);

        struct Sprinkler sprinklers[MAX];
        for (int i = 0; i < n; i++) {
            scanf("%d%d", &sprinklers[i].x, &sprinklers[i].r);
        }

        // 选择排序，按照喷水装置的半径进行降序排序
        for (int i = 0; i < n - 1; i++) {
            int max_idx = i;
            for (int j = i + 1; j < n; j++) {
                if (sprinklers[j].r > sprinklers[max_idx].r) {
                    max_idx = j;
                }
            }
            // 交换位置
            struct Sprinkler temp = sprinklers[i];
            sprinklers[i] = sprinklers[max_idx];
            sprinklers[max_idx] = temp;
        }

        int count = 0; // 覆盖草坪所需的喷水装置数量
        double covered = 0; // 已覆盖的距离
        double position = 0; // 当前喷水装置的覆盖位置
        for (int i = 0; i < n; i++) {
            if (covered >= w) { // 如果已覆盖的距离大于等于草坪的宽度，则结束循环
                break;
            }
            if (sprinklers[i].x - sprinklers[i].r > covered) { // 如果当前喷水装置的左边界超出了已覆盖的距离，则需要增加喷水装置
                count++;
                covered = position; // 更新已覆盖的距离
            }
            position = sprinklers[i].x + sqrt(sprinklers[i].r * sprinklers[i].r - (h * h) / 4.0); // 更新当前喷水装置的覆盖位置
        }

        if (covered < w) {
            printf("0\n"); // 如果草坪未完全覆盖，则输出0
        } else {
            printf("%d\n", count); // 输出所需的喷水装置数量
        }
    }

    return 0;
}

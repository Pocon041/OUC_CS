#include<iostream>
#include <stdio.h>
#include <math.h>
#include <climits>

int main() {
    int nums[9];
    int sum, i, j, k, min_sum = INT_MAX;
    int found = 0;

    // 读取输入的9个数字
    for (i = 0; i < 9; i++) {
        scanf("%d", &nums[i]);
    }

    // 计算所有可能的三个数的组合
    for (i = 0; i < 9; i++) {
        for (j = i + 1; j < 9; j++) {
            for (k = j + 1; k < 9; k++) {
                sum = nums[i] * nums[i] * nums[i] + nums[j] * nums[j] * nums[j] + nums[k] * nums[k] * nums[k];

                // 检查是否这三个数都是完全平方数
                if (sum == (int)sqrt(sum) * (int)sqrt(sum)) {
                    found = 1;

                    // 如果已经找到了一个解，检查是否有其他组合也满足条件
                    if (found == 1) {
                        if (sum < min_sum) {
                            min_sum = sum;
                        }
                    }
                }
            }
        }
    }

    // 输出结果
    if (found) {
        for (i = 0; i < 9; i++) {
            for (j = i + 1; j < 9; j++) {
                for (k = j + 1; k < 9; k++) {
                    sum = nums[i] * nums[i] * nums[i] + nums[j] * nums[j] * nums[j] + nums[k] * nums[k] * nums[k];
                    if (sum == min_sum) {
                        printf("%d %d %d\n", nums[i], nums[j], nums[k]);
                        break;
                    }
                }
            }
        }
    } else {
        printf("No\n");
    }

    return 0;
}

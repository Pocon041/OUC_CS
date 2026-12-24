#include <stdio.h>
#include <stdbool.h>

// 定义一个函数，用于判断是否能正确找零
bool lemonadeChange(int* bills, int billsSize) {
    int five = 0; // 初始化手头5美元的数量为0
    int ten = 0;  // 初始化手头10美元的数量为0
    for (int i = 0; i < billsSize; i++) { // 遍历顾客的账单
        if (bills[i] == 5) { // 如果顾客支付5美元
            five++; // 5美元数量加一
        } else if (bills[i] == 10) { // 如果顾客支付10美元
            if (five == 0) { // 如果手头没有5美元的钞票
                return false; // 无法找零，返回false
            }
            five--; // 用掉一张5美元
            ten++;  // 得到一张10美元
        } else { // 如果顾客支付20美元
            if (ten > 0 && five > 0) { // 如果有10美元和5美元的钞票
                ten--; // 用掉一张10美元
                five--; // 用掉一张5美元
            } else if (five >= 3) { // 如果没有10美元的钞票，但有3张5美元的钞票
                five -= 3; // 用掉3张5美元
            } else {
                return false; // 无法找零，返回false
            }
        }
    }
    return true; // 能够正确找零，返回true
}

int main() {
    int n;
    printf("请输入顾客的数量：");
    scanf("%d", &n); // 输入顾客的数量
    int bills[n];
    printf("请输入每位顾客的账单：");
    for (int i = 0; i < n; i++) {
        scanf("%d", &bills[i]); // 输入每位顾客的账单
    }
    if (lemonadeChange(bills, n)) { // 调用函数判断是否能正确找零
        printf("true\n"); // 能正确找零，输出true
    } else {
        printf("false\n"); // 不能正确找零，输出false
    }
    return 0;
}

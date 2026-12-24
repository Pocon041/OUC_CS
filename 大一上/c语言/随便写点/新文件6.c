#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#define RMAX 35
#define RN 5
#define BMAX 12
#define BN 2

void initial(int a[], int n) {
    int i;
    for (i = 0; i < n; i++)
        a[i] = ++i;
}

#include <stdio.h>  
#include <stdlib.h>  
#include <time.h>  
  
#define MAX_RED_BALL 33  
#define MAX_BLUE_BALL 16  
#define RED_COUNT 6  
#define BLUE_COUNT 1  
  
int main() {  
    int red_balls[RED_COUNT], blue_balls[BLUE_COUNT];  
    int i, j, k;  
    unsigned seed;  
    srand(time(NULL)); // 用系统时间初始化随机数种子  
  
    // 随机生成红球  
    for (i = 0; i < RED_COUNT; i++) {  
        j = rand() % (MAX_RED_BALL - i); // 随机数范围是0到(MAX_RED_BALL - i) - 1  
        red_balls[i] = j + 1; // 红球号码从1开始  
        for (k = 0; k < i; k++) { // 去除重复的红球号码  
            if (red_balls[k] == red_balls[i]) {  
                i--; // 重置随机数范围，重新生成这个红球号码  
                break;  
            }  
        }  
    }  
  
    // 随机生成蓝球  
    for (i = 0; i < BLUE_COUNT; i++) {  
        j = rand() % (MAX_BLUE_BALL - i); // 随机数范围是0到(MAX_BLUE_BALL - i) - 1  
        blue_balls[i] = j + 1; // 蓝球号码从1开始  
        for (k = 0; k < i; k++) { // 去除重复的蓝球号码  
            if (blue_balls[k] == blue_balls[i]) {  
                i--; // 重置随机数范围，重新生成这个蓝球号码  
                break;  
            }  
        }  
    }  
  
    // 输出结果  
    printf("红球：");  
    for (i = 0; i < RED_COUNT; i++) {  
        printf("%d ", red_balls[i]);  
    }  
    printf("\n蓝球：%d\n", blue_balls[0]);  
  
    return 0;  
}
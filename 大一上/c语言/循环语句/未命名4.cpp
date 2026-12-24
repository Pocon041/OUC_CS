#include <stdio.h>  
  
int main() {  
    int i, j;  
    int n = 6; // 蛋糕的层数  
  
    // 画蛋糕的上部分  
    for (i = 0; i < n; i++) {  
        for (j = 0; j < n - i; j++)  
            printf(" ");  
        for (j = 0; j < 2 * i + 1; j++)  
            printf("*");  
        printf("\n");  
    }  
  
    // 画蛋糕的下部分（底座）  
    for (i = 0; i < n / 2; i++) {  
        for (j = 0; j < n; j++)  
            printf(" ");  
        for (j = 0; j < n + i; j++)  
            printf("*");  
        printf("\n");  
    }  
  
    return 0;  
}

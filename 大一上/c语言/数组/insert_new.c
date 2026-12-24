#include <stdio.h>  
  
int main() {  
    int arr[10] = {2, 3, 5, 7, 8, 9, 11}; // 已存在的数组  
    int n = 7; // 数组的实际大小  
    int num; // 要插入的数字  
    int i;  
  
    printf("原数组为：");  
    for (i = 0; i < n; i++) {  
        printf("%d ", arr[i]);  
    }  
    printf("\n");  
  
    printf("请输入你想要插入的数据：");  
    scanf("%d", &num);  
  
    // 在已存在的数组中插入数字  
    for (i = n - 1; i >= 2; i--) {  
        arr[i + 1] = arr[i];  
    }  
    arr[2] = num;  
    n++; // 更新数组大小  
  
    printf("插入后的数组为：");  
    for (i = 0; i < n; i++) {  
        printf("%d ", arr[i]);  
    }  
    printf("\n");  
  
    return 0;  
}
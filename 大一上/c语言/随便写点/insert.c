#include <stdio.h>

int Search(int arr[], int low, int high, int num) {
    if (low > high) 
		return low;
    int mid = (low + high) / 2;
    if (arr[mid] == num) 
		return mid;
    else if (arr[mid] > num) 
        return Search(arr, low, mid - 1, num);
    else 
        return Search(arr, mid + 1, high, num);
}


void insert(int arr[], int n, int num) {
    int Index = Search(arr, 0, n - 1, num);
    for (int i = n - 1; i >= Index; i--) 
        arr[i + 1] = arr[i];
    arr[Index] = num;
}

int main() {
    int arr[10] = {2, 3, 5, 7, 8, 9, 11};
    int n = 7;
    int num;
    printf("原数组：");
    for (int i = 0; i < n; i++) 
        printf("%d ", arr[i]);
    printf("\n");
    printf("请输入要插入的数字：");
    scanf("%d", &num);
    insert(arr, n, num);
    printf("插入后的数组：");
    for (int i = 0; i <= n; i++) 
        printf("%d ", arr[i]);
    printf("\n");
    return 0;
}

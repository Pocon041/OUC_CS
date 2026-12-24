//6.47
//二分查找算法的时间复杂度为O(log n)，
//其中n是数组的元素数量。这是因为每次迭代都会将搜索范围减半，
//所以需要进行的迭代次数大致为log n次。这也是二分查找算法在处理大规模数据时的高效性所在。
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
    printf("原数组为：");
    for (int i = 0; i < n; i++) 
        printf("%d ", arr[i]);
    printf("\n");
    printf("请输入你想要插入的数据：");
    scanf("%d", &num);
    insert(arr, n, num);
    printf("插入后的数组为：");
    for (int i = 0; i <= n; i++) 
        printf("%d ", arr[i]);
    printf("\n");
    return 0;
}

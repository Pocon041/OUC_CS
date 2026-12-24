#include <iostream>  
#include <vector>  

using namespace std;

int partition(vector<int>& arr, int low, int high) {
    int pivot = arr[high];  // 选择基准  
    int i = low - 1;        // 指向较大元素的索引  

    for (int j = low; j < high; j++) {
        // 如果当前元素大于等于基准  
        if (arr[j] >= pivot) {
            i++;  // 增加较大元素索引  
            swap(arr[i], arr[j]);  // 交换元素  
        }
    }
    swap(arr[i + 1], arr[high]);  // 把基准元素放到正确的位置  
    return i + 1;  // 返回基准的位置  
}

void quick_sort(vector<int>& arr, int low, int high) {
    if (low < high) {
        int pi = partition(arr, low, high);  // 获取分区索引  

        // 递归排序分区的两部分  
        quick_sort(arr, low, pi - 1);
        quick_sort(arr, pi + 1, high);
    }
}

int main() {
    int n;  // 向量长度  
    cout << "请输入点的个数：";
    cin >> n;

    vector<int> arr;     // 声明一个空的向量  
    cout << "请输入度数列：";

    // 直到向量填充数据  
    for (int i = 0; i < n; i++) {
        int value; // 本地变量来存储输入  
        cin >> value;
        arr.push_back(value); // 使用 push_back 添加元素  
    }
    cout << endl;

    quick_sort(arr, 0, n - 1); // 修正参数范围  

    // 输出排序结果  
    cout << "排序后的结果是：";
    for (int i = 0; i < n; i++) {
        cout << arr[i] << " "; // 添加空格以便于阅读  
    }
    cout << endl; // 额外换行  

    // 删除第一个元素并调整向量  
    if (n > 0) {
        // 创建新的向量，排除第一个元素  
        vector<int> newArr(arr.begin() + 1, arr.end());
        arr = move(newArr); // 将 newArr 中的内容移动到 arr 中  
        n--; // 更新新的长度  
    }

    // 输出调整后的结果  
    cout << "调整后的结果是：";
    for (int i = 0; i < n; i++) {
        cout << arr[i] << " "; // 添加空格以便于阅读  
    }
    cout << endl; // 额外换行  

    return 0;
}
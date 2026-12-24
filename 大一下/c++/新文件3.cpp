#include <iostream>

int main() {
    // 假设数组长度为10，您可以根据需要修改这个值
    const int length = 10;
    int array[length] = {1, 2, 3, 2, 1, 4, 5, 3, 2, 15}; // 示例数组
    int counts[length] = {0}; // 用于存储每个元素出现次数的数组
    bool found[length] = {false}; // 用于标记元素是否已经被统计过

    // 遍历数组，统计每个元素出现的次数
    for (int i = 0; i < length; ++i) {
        if (!found[array[i]]) { // 如果元素是第一次出现
            found[array[i]] = true; // 标记为已找到
            counts[array[i]]++; // 增加计数
            std::cout << "元素 " << array[i] << " 首次出现在下标 " << i << std::endl;
        } else {
            counts[array[i]]++; // 增加计数
        }
    }

    // 输出统计结果
    std::cout << "元素出现次数统计：" << std::endl;
    for (int i = 0; i < length; ++i) {
        if (counts[i] > 0) {
            std::cout << "元素 " << i << " 出现了 " << counts[i] << " 次。" << std::endl;
        }
    }

    return 0;
}
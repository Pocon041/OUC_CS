#include <iostream>

void findUniqueElements(int arr[], int size) {
    for (int i = 0; i < size; i++) {
        bool isUnique = true;
        for (int j = 0; j < i; j++) {
            if (arr[i] == arr[j]) {
                isUnique = false;
                break;
            }
        }
        if (isUnique) {
            int count = 0;
            std::cout << "Element '" << arr[i] << "' appears at indices: ";
            for (int j = 0; j < size; j++) {
                if (arr[i] == arr[j]) {
                    count++;
                    std::cout << j << " ";
                }
            }
            std::cout << "(" << count << " times)" << std::endl;
        }
    }
    std::cout << "Total number of occurrences: " << size << std::endl;
}

int main() {
    int arr[] = {1, 1, 1, 1, 1, 4, 5, 3};
    int size = sizeof(arr) / sizeof(arr[0]);
    findUniqueElements(arr, size);

    return 0;
}

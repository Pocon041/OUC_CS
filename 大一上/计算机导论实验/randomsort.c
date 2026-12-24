#include <stdio.h>
#include <stdlib.h>
#include <time.h>

void swap(int* a, int* b) {
    int temp = *a;
    *a = *b;
    *b = temp;
}

void bubbleSort(int arr[], int n) {
    for (int i = 0; i < n-1; i++) {
        for (int j = 0; j < n-i-1; j++) {
            if (arr[j] > arr[j+1]) {
                swap(&arr[j], &arr[j+1]);
            }
        }
    }
}

int partition(int arr[], int low, int high) {
    int pivot = arr[high];
    int i = (low - 1);
  
    for (int j = low; j <= high-1; j++) {
        if (arr[j] < pivot) {
            i++;
            swap(&arr[i], &arr[j]);
        }
    }
    swap(&arr[i+1], &arr[high]);
    return (i + 1);
}

void quickSort(int arr[], int low, int high) {
    if (low < high) {
        int pi = partition(arr, low, high);
        quickSort(arr, low, pi - 1);
        quickSort(arr, pi + 1, high);
    }
}

int main() {
    int n = 100000;
    int arr[n];
    
    // Generate random numbers
    srand(time(0));
    for (int i = 0; i < n; i++) {
        arr[i] = rand();
    }
    
    // Bubble sort
    clock_t bubble_start = clock();
    bubbleSort(arr, n);
    clock_t bubble_end = clock();
    double bubble_time = (double)(bubble_end - bubble_start) / CLOCKS_PER_SEC;
    printf("Bubble Sort Time: %f seconds\n", bubble_time);
    
    // Generate random numbers again
    srand(time(0));
    for (int i = 0; i < n; i++) {
        arr[i] = rand();
    }
    
    // Quick sort
    clock_t quick_start = clock();
    quickSort(arr, 0, n-1);
    clock_t quick_end = clock();
    double quick_time = (double)(quick_end - quick_start) / CLOCKS_PER_SEC;
    printf("Quick Sort Time: %f seconds\n", quick_time);
    
    return 0;
}

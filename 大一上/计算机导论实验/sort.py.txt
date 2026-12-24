import random
import time

def bubbleSort(arr):
    n = len(arr)
    for i in range(n-1):
        for j in range(n-i-1):
            if arr[j] > arr[j+1]:
                arr[j], arr[j+1] = arr[j+1], arr[j]

def partition(arr, low, high):
    pivot = arr[high]
    i = low - 1
    for j in range(low, high):
        if arr[j] < pivot:
            i += 1
            arr[i], arr[j] = arr[j], arr[i]
    arr[i+1], arr[high] = arr[high], arr[i+1]
    return i + 1

def quickSort(arr, low, high):
    if low < high:
        pi = partition(arr, low, high)
        quickSort(arr, low, pi-1)
        quickSort(arr, pi+1, high)

n = 100000
arr = [random.randint(0, n) for _ in range(n)]

# Bubble sort
bubble_start = time.time()
bubbleSort(arr)
bubble_end = time.time()
bubble_time = bubble_end - bubble_start
print("Bubble Sort Time: {} seconds".format(bubble_time))

# Generate random numbers again
arr = [random.randint(0, n) for _ in range(n)]

# Quick sort
quick_start = time.time()
quickSort(arr, 0, n-1)
quick_end = time.time()
quick_time = quick_end - quick_start
print("Quick Sort Time: {} seconds".format(quick_time))

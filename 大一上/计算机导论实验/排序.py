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
    return i+1

def quickSort(arr, low, high):
    if low < high:
        pi = partition(arr, low, high)
        quickSort(arr, low, pi-1)
        quickSort(arr, pi+1, high)

n = 100000
arr = [random.randint(1, n) for _ in range(n)]


start = time.time()
quickSort(arr, 0, n-1)
end = time.time()
print("快速排序执行时间:", end - start, "秒")

start = time.time()
bubbleSort(arr)
end = time.time()
print("冒泡排序执行时间:", end - start, "秒")

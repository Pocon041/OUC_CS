#include<stdio.h>

int code(int n, int k) {
    int left = 1;
    int right = n;
    int result = 0;
    while (left <= right) {
        int mid = left + (right - left) / 2;
        int lines_written = 0;
        int current_v = mid;
        while (current_v > 0) {
            lines_written += current_v;
            current_v /= k;
        }
        if (lines_written >= n) {
            result = mid;
            right = mid - 1;
        } else {
            left = mid + 1;
        }
    }
    return result;
}

int main() {
    int n, k;
    scanf("%d%d", &n, &k);
    int v = code(n, k);
    printf("%d", v);
    return 0;
}

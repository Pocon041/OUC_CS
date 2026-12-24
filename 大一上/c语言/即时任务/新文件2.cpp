#include <stdio.h>
#include <stdbool.h>
#include <math.h>

#define MAX 100000000

void segmented_sieve() {
    int segment_size = (int)sqrt(MAX) + 1;
    int total_segments = (MAX-1) / segment_size + 1;

    bool isPrime[segment_size];
    for (int i = 0; i < segment_size; i++) {
        isPrime[i] = true;
    }

    for (int segment = 0; segment < total_segments; segment++) {
        int start = segment * segment_size;
        int max;
        int end = (segment + 1) * segment_size - 1;
        if (end >= MAX) {
            end = MAX - 1;
        }

        for (int i = 2; i * i <= end; i++) {
            if (isPrime[i]) {
                for (int j = max(i * i, (start + i - 1) / i * i); j <= end; j += i) {
                    isPrime[j - start] = false;
                }
            }
        }

        if (start == 0) {
            isPrime[0] = isPrime[1] = false;
        }

        for (int i = start; i <= end; i++) {
            if (isPrime[i - start]) {
                printf("%d ", i);
            }
        }
    }
}

int main() {
    segmented_sieve();
    return 0;
}

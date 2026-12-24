#include <stdio.h>
#include <time.h>

long long fibonacci(int n) {
	static long long a = 0, b = 1;
	if (n <= 1) {
		return n;
	} else {
		long long temp = a;
		a = b;
		b = temp + b;
		return b;
	}
}

int main() {
	int i, n = 50;
	clock_t start, end; // 记录程序开始和结束时间

	start = clock(); // 记录开始时间
	for (i = 1; i <= n; i++) {
		printf("F(%d) = %lld\n", i, fibonacci(i));
	}
	printf("\n");
	end = clock(); // 记录结束时间

	printf("程序运行时间：%f秒\n", (double)(end - start) / CLOCKS_PER_SEC);

	return 0;
}

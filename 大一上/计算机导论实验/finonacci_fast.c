#include <stdio.h>
#include <time.h>

typedef struct {
	long long a[2][2];
} Matrix;

Matrix matrix_multiply(Matrix a, Matrix b) {
	Matrix c = {0};
	int i, j, k;
	for (i = 0; i < 2; i++) {
		for (j = 0; j < 2; j++) {
			for (k = 0; k < 2; k++) {
				c.a[i][j] += a.a[i][k] * b.a[k][j];
			}
		}
	}
	return c;
}

Matrix matrix_power(Matrix a, int n) {
	Matrix result = {1, 0, 0, 1}; // 单位矩阵
	while (n > 0) {
		if (n % 2 == 1) {
			result = matrix_multiply(result, a);
		}
		a = matrix_multiply(a, a);
		n /= 2;
	}
	return result;
}

Matrix fibonacci(int n) {
	if (n == 1 || n == 2) {
		return {{1, 1}, {1, 0}};
	}
	Matrix m = {{1, 1}, {1, 0}};
	Matrix result = matrix_power(m, n - 1);
	return result;
}

int main() {
	clock_t start, end;
	double cpu_time_used;
	start = clock();
	int i; // 将变量声明提到循环外部
	for (i = 1; i <= 50; i++) {
		printf("F(%d) = %lld\n", i, fibonacci(i).a[0][0]);
	}
	end = clock();
	cpu_time_used = ((double) (end - start)) / CLOCKS_PER_SEC;
	printf("运行时间：%f 秒\n", cpu_time_used);
	return 0;
}

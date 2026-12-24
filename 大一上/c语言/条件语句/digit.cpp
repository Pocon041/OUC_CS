#include <stdio.h>

void printDigits(int num) {
	if (num == 0)
		return;
	int digit = num % 10;
	printDigits(num / 10);
	printf("%d ", digit);
}

int main() {
	int d1, d2, m, n, bit = 0, w, i;
	printf("请输入一个非零整数：");
	scanf("%d", &d1);
	printf("逆序为：");
	d2 = d1;
	while (d2 > 0) {
		m = d2 % 10;
		d2 /= 10;
		bit++;
		printf("%d", m);
	}
	printf("\n它是%d位数", bit);
	printf("\n各个数字是：");
	printDigits(d1);
	printf("\n");
	return 0;
}

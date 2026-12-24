#include <stdio.h>

int main() {
//	int a[3][4] = {{1, 2, 3, 4}, {5, 6, 7, 8}, {9, 10, 11, 12}};
	int a[3][4]={{1,2,3,15},{5,6,8,14},{9,10,11,15}};
	int i, j, m, n, g = 0;
	printf("原二维数组为:\n");
	for (i = 0; i < 3; i++) {
		for (j = 0; j < 4; j++)
			printf("%-3d", a[i][j]);
		putchar('\n');
	}

	for (i = 0; i < 3; i++) {
		n = 0;
		for (j = 1; j < 4; j++)
			if (a[i][j] > a[i][n])
				n = j;
		m = 0;
		for (j = 1; j < 3; j++)
			if (a[j][n] < a[m][n])
				m = j;
		if (i == m) {
			printf("鞍点为%d，在第%d行，第%d列。\n", a[m][n], m + 1, n + 1);
			g = a[m][n];
		}
	}
	if (g == 0)
		printf("无鞍点\n");
}
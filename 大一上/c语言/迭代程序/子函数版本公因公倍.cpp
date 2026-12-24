//5.3
#include <stdio.h>

void printnumber(int a,int b){
	int  a1, b1, p, q;
	a1 = a;
	b1 = b;
	while (b1 != 0) {
		p = a1 % b1;
		a1 = b1;
		b1 = p;
	}
	printf("最大公因数为：%d\n", a1);
	q = a * b / a1;
	printf("最小公倍数为：%d", q);	
}

int main()
{
	int a, b;
	printf("请输入两个整数：");
	scanf("%d%d", &a, &b);
	printnumber(a,b);
	printf("\n");
	return 0;
}
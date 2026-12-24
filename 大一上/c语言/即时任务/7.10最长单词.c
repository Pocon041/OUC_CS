#include<stdio.h>
#include<string.h>

int main()
{
	char a[100], b[100], c[100];
	c[0] = '\0';
	printf("请输入一行文本：");
	gets(a);
	int i;
	for (i = 0; a[i] != '\0'; i++) {
		int j = 0;
		while (a[i] >= 'a'&&a[i] <= 'z' || a[i] >= 'A'&&a[i] <= 'Z')
			b[j++] = a[i++];
		b[j] = '\0';
		if (strlen(b) > strlen(c))
			strcpy(c, b);
	}
	printf("最长的单词是：");
	puts(c);
	return 0;
}

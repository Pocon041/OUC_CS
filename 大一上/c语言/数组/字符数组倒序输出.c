#include <stdio.h>
#include <string.h>

int main()  
{
	char s[1000] = {0};
	gets(s); 				//¶ÁÈ¡×Ö·û´® 
	for (int i = strlen(s)-1; i >= 0; i--)
	{
		printf("%c",s[i]); 	//µ¹ĞòÊä³ö
	}
	printf("\n");
	return 0;
}
#include<stdio.h>

int main()
{
	char grade;
	printf("请输入你的等级：");
	scanf("%c",&grade);
	printf("你的分数为：");
	switch(grade)
	{
		case'A':printf("80-90");break;
		case'B':printf("70-80");break;
		case'C':printf("60-70");break;
		case'D':printf("50-60");break;
		default:printf("差不多得了"); 
	}
	return 0; 
}

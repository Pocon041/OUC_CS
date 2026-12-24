#include<stdio.h>

int isleap(int year){
	if (year%4==0&&year%100!=0||year%400==0) return 1;
	return 0;
}

int all_days(int fy,int fm,int fd,int s){
								
}
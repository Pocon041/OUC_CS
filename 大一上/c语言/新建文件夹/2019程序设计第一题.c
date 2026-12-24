#include<stdio.h>

int isleap(int year){
	return (year%4==0&&year%100!=0||year%400==0);
}

int count_all_days(int sy,int sm,int sd,int fy){
	int month[11]={31,28,31,30,31,30,31,31,30,31,30};
	int days=(fy-sy)*365;
	
	for(int i=0;i<sm-1;i++){
		days+=month[i];
	}
	days+=sd;
	return days;
}

int main(){
	int fy=2022,fm=2,fd=3;
	int sy,sm,sd,days=0;
	scanf("%d-%d-%d",&sy,&sm,&sd);
	days+=count_all_days(fy,fm,fd,fy)-count_all_days(sy,sm,sd,fy);
	printf("%d\n",days+1);
}
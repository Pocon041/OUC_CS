#include<stdio.h>

int isleap(int year){
	return((year%4==0&&year%100!=0)||year%400==0);
}

int all_days(int fy, int fm, int fd,int sy){
	int days=(fy-sy)*365,month[]={0,31,28,31,30,31,30,31,31,30,31,30},i;
	for(i=0;i<fm;i++)
		days+=month[i];
	for(i=sy;i<fy;i++)
		days+=isleap(i);
	days+=fd-1;
	if(fm>2) 
		days+=isleap(fy);
	return days;
}

int main(){
	int sy=2022,sm=2,sd=3,fy,fm,fd,days;
	printf("起始日期为：%d-%d-%d\n",sy,sm,sd);
	printf("起始日期为：");
	scanf("%d-%d-%d",&fy,&fm,&fd);
	days=all_days(fy,fm,fd,sy)-all_days(sy,sm,sd,sy);
	printf("间隔了%d天\n",days);
}
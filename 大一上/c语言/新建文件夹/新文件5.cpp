#include<stdio.h>

int isleap(int year){
    return (year%4==0&&year%100!=0||year%400==0);
}

int count_all_days(int sy,int sm,int sd,int ey){
    int month[12]={31,28,31,30,31,30,31,31,30,31,30,31};
    int days=(ey-sy)*365;
    for(int i=sy;i<ey;i++){
        if(isleap(i)) days++;
    }
    for(int i=0;i<sm-1;i++){
        days+=month[i];
    }
    days+=sd;
    return days;
}

int main(){
    int ey=2022,em=2,ed=3;
    int sy,sm,sd,days=0;
    scanf("%d-%d-%d",&sy,&sm,&sd);
    days=count_all_days(sy,sm,sd,ey)-count_all_days(sy,sm,sd,sy);
    printf("%d\n",days);
}

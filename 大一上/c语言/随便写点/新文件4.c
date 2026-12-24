#include<stdio.h>

int isleap(int year){
    return ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0);
}

int all_days(int fy, int fm, int fd, int sy){
    int days = (fy - sy) * 365 + fd, month[] = {0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30}, i;
    for(i = 0; i < fm; i++)
        days += month[i];
    for(i = sy; i < fy; i++)
        days += isleap(i);
    if(fm > 2) 
        days += isleap(fy);
    return days;
}

int main(){
    int sy = 2000, sm = 3, sd = 1, fy, fm, fd, days;
    printf("起始日期为：%d-%d-%d\n", sy, sm, sd);
    printf("结束日期为：");
    scanf("%d-%d-%d", &fy, &fm, &fd);
    days = all_days(fy, fm, fd, sy);
    printf("间隔了%d天\n", days);
}

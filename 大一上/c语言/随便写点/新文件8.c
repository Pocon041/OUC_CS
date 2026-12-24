#include<stdio.h>

int isleap(int year){
    return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
}

int all_days(int fy, int fm, int fd, int sy){
    int days = 0, month[] = {0,31,28,31,30,31,30,31,31,30,31,30}, i;
    for(i = sy; i < fy; i++){
        if(isleap(i))
            days += 366; // 如果是闰年，加366天
        else
            days += 365; // 如果不是闰年，加365天
    }
    for(i = 1; i < fm; i++){
        days += month[i]; // 加上月份的天数
    }
    days += fd - 1; // 加上日的天数
    if(fm > 2 && isleap(fy)) // 如果是闰年并且月份大于2月，则多加一天
        days += 1;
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

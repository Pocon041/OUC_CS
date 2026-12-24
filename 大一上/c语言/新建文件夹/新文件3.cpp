#include<stdio.h>

int isleap(int year){
    return (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
}

int count_all_days(int fy, int fm, int fd){
    int i, month[12]={31,28,31,30,31,30,31,31,30,31,30,31}, days=0;
    for(i=0; i<fm-1; i++){
        days += month[i];
    }
    days += fd;
    if(isleap(fy) && fm > 2)
        days++;
    return days;
}

int main(){
    int fy=0, fm=0, fd=0;
    scanf("%d-%d-%d",&fy,&fm,&fd);
    printf("%d年%d月%d日是%d年的第%d天\n",fy,fm,fd,fy,count_all_days(fy,fm,fd));
    return 0;
}

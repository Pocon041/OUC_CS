//输入某年某月某日，输出这是这年的第几天
#include<stdio.h>
/// 
int main(){
	int year,month,day,n=0;
	printf("请输入____年__月__日:");
	scanf("%d%d%d",&year,&month,&day);
	n=day;
	if(year%4==0&&year%100!=0||year%400==0){
		switch(month){
		case 12: n=day+31+29+31+30+31+30+31+31+30+31+30; break;
		case 11: n=day+31+29+31+30+31+30+31+31+30+31; break;
		case 10: n=day+31+29+31+30+31+30+31+31+30;break;
		case 9: n=day+31+29+31+30+31+30+31+31;break;
		case 8: n=day+31+29+31+30+31+30+31;break;
		case 7: n=day+31+29+31+30+31+30;break;
		case 6: n=day+31+29+31+30+31;break;
		case 5: n=day+31+29+31+30;break;
		case 4: n=day+31+29+30;break;
		case 3: n=day+31+29;break;
		case 2: n=day+31;break;
		case 1: n=day;break;
		}	
	}
	else{
		switch(month){
		case 12: n=day+31+28+31+30+31+30+31+31+30+31+30; break;
		case 11: n=day+31+28+31+30+31+30+31+31+30+31; break;
		case 10: n=day+31+28+31+30+31+30+31+31+30;break;
		case 9: n=day+31+28+31+30+31+30+31+31;break;
		case 8: n=day+31+28+31+30+31+30+31;break;
		case 7: n=day+31+28+31+30+31+30;break;
		case 6: n=day+31+28+31+30+31;break;
		case 5: n=day+31+28+31+30;break;
		case 4: n=day+31+28+30;break;
		case 3: n=day+31+28;break;
		case 2: n=day+31;break;
		case 1: n=day;break;
		}	
	}
	printf("这是%d年中的第%d天",year,n);
	return 0;
}
///



#include <stdio.h>

int main() {
    int year, month, day, n = 0;
    int daysOfMonth[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    
    printf("请输入____年__月__日:");
    scanf("%d%d%d", &year, &month, &day);

    // 判断是否为闰年，如果是，将二月的天数改为29
    if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0) {
        daysOfMonth[1] = 29;
    }

    for (int i = 0; i < month - 1; i++) {
        n += daysOfMonth[i];
    }
    n += day;
    
    printf("这是%d年中的第%d天\n", year, n);
    
    return 0;
}
///




#include <stdio.h>

int main() {
    int year, month, day, n = 0;
    int totalDays = 0;
    
    printf("请输入____年__月__日:");
    scanf("%d%d%d", &year, &month, &day);

    // 判断是否为闰年，如果是，将二月的天数改为29
    if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0) {
        totalDays += 29;
    } else {
        totalDays += 28;
    }

    for (int i = 1; i < month; i++) {
        if (i == 1 || i == 3 || i == 5 || i == 7 || i == 8 || i == 10 || i == 12) {
            totalDays += 31;
        } else if (i == 4 || i == 6 || i == 9 || i == 11) {
            totalDays += 30;
        } else {
            totalDays += 28;
        }
    }
    
    totalDays += day;
    
    printf("这是%d年中的第%d天\n", year, totalDays);
    
    return 0;
}

///
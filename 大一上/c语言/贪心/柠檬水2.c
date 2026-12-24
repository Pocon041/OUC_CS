#include <stdio.h>
#include <stdlib.h>
#include <string.h>

int lemonadeChange(int bills[], int billsSize) {
    int five=0,ten=0;
    for(int i=0;i<billsSize;i++){
        if(bills[i]==5){
            five++;
        }
        else if(bills[i]==10){
            if(five==0){
                return 0;
            }
            five--;
            ten++;
        }
        else{
            if(ten>0&&five>0){
                ten--;
                five--;
            }
            else if(five>=3){
                five-=3;
            }
            else{
                return 0;
            }
        }
    }
    return 1;
}

int main() {
    char test_str[100];
    gets(test_str);
    int bills[10]; // 假设最多有10个账单
    int billsSize = 0;

    // 使用strtok函数将字符串分割为整数并存储到整数数组中
    char *token = strtok(test_str, " ");
    while (token != NULL) {
        bills[billsSize++] = atoi(token);
        token = strtok(NULL, " ");
    }

    if (lemonadeChange(bills, billsSize)) {
        printf("True\n");
    } else {
        printf("False\n");
    }
    return 0;
}

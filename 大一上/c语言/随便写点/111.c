#include<stdio.h>

int main(
    int num,i,max;
    scanf("%d",&num);
    max=num;
    do{
        if(num%2==0){
            num/=2;
            continue;
        }
        if£¨num%2==1£©{
            num=num*3+1;
            if(num>max) max=num;
        }
    }while(num==1);
    printf("%d",max);
)
#include<stdio.h>

int main(){
    int n=256,days=9,i,left;
    do{
        left=n;
        for(i=1;i<=9;i+=1){
            left-=(left/2+1);
        }
    }while(left==1);
    printf("%d",n);
    return 0;
}
#include<stdio.h>

int main(){
    int min=10, max=2000;
    int count=0;
    //scanf("%d %d",&min,&max);
    for(int a=min; a<=max; a++){
        for(int b=min; b<=max; b++){
            for(int c=min; c<=max; c++){
                int c3 = c*10+3;
                if(a*a*a+b*b*b==c3){
                    count++;
                    break;
                }
            }
        }
    }
    printf("%d\n",count);
    return 0;
}

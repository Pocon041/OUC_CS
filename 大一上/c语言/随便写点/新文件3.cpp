#include<stdio.h>

int main(){
    int min, max;
    int count=0;
    scanf("%d %d",&min,&max);
    for(int a=min; a<=max; a++){
        int a3 = a*a*a;
        for(int b=min; b<=max; b++){
            int b3 = b*b*b;
            int c_min = (a3 + b3 - 3) / 10; // 根据条件 c*10+3=c^3 推导出的最小值
            int c_max = (a3 + b3 + 7) / 10; // 根据条件 c*10+3=c^3 推导出的最大值
            for(int c=c_min; c<=c_max; c++){
                if(a3 + b3 == c*10+3){
                    count++;
                }
            }
        }
    }
    printf("%d\n",count);
    return 0;
}

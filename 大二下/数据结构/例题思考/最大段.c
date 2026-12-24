#include<stdio.h>
#include<stdlib.h>

int main(){
    int a[]= {-10,-10,-5,15,-1,3};   
    int n = 6;
    int begin=0;//子段的起点
    int end=0;//子段的终点
    int len=1;//字段的长度
    int maxsum=a[0];//最大字段和

    //暴力
    /*
    for(int i=0;i<n;i++){
        int templen = 1;
        int tempsum = a[i];
        for(int j=i+1;j<n;j++){
            tempsum+=a[j];
            templen++;
            if(tempsum>=maxsum){
                begin = i;
                end = j;
                maxsum = tempsum;
                len = templen;
            }
        }
    }
    */

    //TODO:改善后的暴力

    //TODO:分治法

    //在线法
    //int a[]= {-1,1,0,-5,10,3};
    int tempsum = 0;
    int tempbegin = 0;
    for(int i=0;i<n;i++){

        /* 
        tempsum = (tempsum + a[i] > a[i]) ? tempsum + a[i] : a[i]; // 选择当前元素或当前元素加上温和  
        if (tempsum > maxsum) {  
            maxsum = tempsum; // 更新最大和  
        }   
        */

        tempsum += a[i];
        if(tempsum>maxsum){
            maxsum = tempsum;
            begin = tempbegin;
            end = i;
            len = i - tempbegin + 1;
        }
        if(tempsum<=0){
            tempsum = 0;
            tempbegin = i+1;
            len = 1;
        }
    }

    printf("%d\n%d\n%d\n%d",maxsum,begin,end,len);
}
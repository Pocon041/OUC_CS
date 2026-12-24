#include<bits/stdc++.h>

int main(){
    int number;
    int miu,sig,n;
    int col,raw;
    double z;
    int p;
    scanf("%d",&number);
    for(int i=0;i<number;i++){
        scanf("%d %d %d",&miu,&sig,&n);
        p = ((n-miu)*100)/sig;
        //p = (int)z*100;
        if(p%10 == 0) raw = 1;
        else{
            raw = p%10+1;
        }
        p = p/10;
        col = p + 1;
        printf("%d %d\n",col,raw);         
    }
    return 0;
}
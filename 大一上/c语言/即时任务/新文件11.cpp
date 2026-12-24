#include<stdio.h>

int main(){
    int n;
    scanf("%d",&n);
    int a[n]={0};
    int kill=0,i=0,count=1;
    while(1){
        if(kill==n-1) break;
        if(a[i]==1) i++;
        else{
            if(count==3){
                a[i]=1;
                count=1;
                kill++;
                i++;
            }
            else{
                i++;
                count++;
            }
        }
        if(i==n) i=0;
    }
    for(i=0;i<n;i++){
        if(a[i]!=1){
            printf("%d",i+1);
        }
    }
}
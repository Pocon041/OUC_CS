#include<bits/stdc++.h>
using namespace std;

int func(int x, int b, int c){
    return (x*x+b*x+c);
}

int main(){
    int b,c,l,r;
    int sum = 0;
    scanf("%d %d %d %d",&b,&c,&l,&r);
    if(l%2 != 0) l++;
    for(int i=l; i<=r; i+=2){
        sum += func(i,b,c);
    }
    sum *= 2;   
    printf("%d",sum);
    return 0;
}
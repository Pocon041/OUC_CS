#include<stdio.h>
#include<math.h>

int main(){
    int n1,n2;
    int i,j,sum=0,count=0;
    scanf("%d%d",&n1,&n2);
    for(i=n1;i<=n2;i++){
        sum=1;
        for(j=2;j<=sqrt(i);j++){
            if(i%j==0){
            	if(j==i/j) sum+=j;
            	else sum+=j+i/j;
            }
        }
        if(sum==i) count++;
    }
    printf("%d",count);
}
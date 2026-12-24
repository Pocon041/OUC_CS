#include<stdio.h>

int main(){
    int n,tar;
    scanf("%d %d",&n,&tar);
    int nums[n];
    for(int i=0;i<n;i++){
        scanf("%d",&nums[i]);
    }
    int flag=0;
    for(int i=0;i<n;i++){
        if(nums[i]==tar){
        	printf("%d",i);
            flag=1;
		}
    }
    if(flag==0) printf("%d",-1);
}
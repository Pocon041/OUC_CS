#include<stdio.h>

int main(){
	int n,q,count=1,flag=0,i=0;
	printf("请输入报数的人数：");
	scanf("%d",&n);
	int a[n];
	for(i=0;i<n;i++){
		a[i]=0;
	}
	printf("请输入要杀死第几个人：");
	scanf("%d",&q);
	
	printf("杀死顺序：\n");
	while(1){
		if(flag==n-1) break;
		if(a[i]==1)  i++;
		else{
			if(count==q){
				printf("%d ",i);
				flag++;
				count=1;
				a[i]=1;
			}
			else{
				i++;
				count++;
			}
		}
		if(i==n)  i=0;
	}
}
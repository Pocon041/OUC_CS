#include<stdio.h>

int main(){
	int n, q, i = 0, count = 1, flag = 0;
	printf("人数：");
	scanf("%d", &n);//输入人数
	//getchar();
	printf("报到哪个数被杀死：");
	scanf("%d", &q);//输入报到哪个数死
	int a[n];
	for (i = 0; i < n; i++) {//给每个人设置“生”的状态
		a[i] = 0;
	}
	i = 0;
	printf("杀死顺序：");
	
	while(1){
		if(flag==n-1)  break;
		if(a[i]==1)   i++;
		else{
			if(count==q){
				a[i]=1;
				flag++;
				printf("%d ",i+1);
				count=1;
				i++;
			}
			else{
				i++;
				count++;
			}
		}
		if(i==n)   i=0;
	}
		printf("\n存活：");
	for (i = 0;; i++) {
		if (a[i] != 1) {//输出最后存活的人
			printf("%d", i+1);
			break;
		}
	}
	return 0;
}
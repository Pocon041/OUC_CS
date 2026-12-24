#include<stdio.h>

int lemon(int bill[],int n){
	int five=0,ten=0;
	for(int i=0;i<n;i++){
		if(bill[i]==5){
			five++;
		}
		else if(bill[i]==10){
			if(five==0){
				return 0;
			}
			else if(five>0){
				five--;
				ten++;
			}
		}
		else{
			if(five>0&&ten>0){
				five--;
				ten--;
			}
			else if(five>=3){
				five-=3;
			}
			else{
				return 0;
			}
		}
	}
	return 1;
}

int main(){
	int n;
	scanf("%d",&n);
	int bill[n];
	for(int i=0;i<n;i++){
		scanf("%d",&bill[i]);
	}
	int result;
	result=lemon(bill,n);
	if(result==1){
		printf("True");
	}else{
		printf("False");
	}
	printf("\n");
	return 0;
}
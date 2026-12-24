#include<stdio.h>
#include<math.h>

int main(){
	int a[9];
	int s[10]={0};
	int i,j,k,k1,j1;
	int n=0;
	int count=0,flag=0;
	for(i=0;i<9;i++){
		scanf("%d",&a[i]);
	}
	for(i=0;i<9;i++){
		for(j=0;j<8;j++){
			j1=j;
			if(j1==i)  j1++;
			for(k=0;k<7;k++){
				k1=k;
				if(k1==i||k1==j1) k1++;
				n=100*a[i]+10*a[j1]+a[k1];
				if(n==sqrt(n)*sqrt(n)){
					s[count++]=n;
					flag=1;
				} 
			}
		}
	}
	if(flag==1){
		for(i=0;i<9;i++){
			if(s[i]!=0){
				printf("%d",s[i]);
			}
		}
		printf("\n");
	}
	else{
		printf("No\n");
	}
}
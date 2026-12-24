//5.9
#include<stdio.h>
#define N 1e6

int isperfect1(int n){   
	int i,sum=1;   //需要算上1
	for(i=2;i*i<=n;i+=2){
		//if(i%2==0){    
			if(n%i==0){
				if(n/i==i) sum+=i;
				if(n/i!=i) sum+=i+n/i;
				}
		//}
	}
	return(sum);
}

void isperfect2(int n){
	int i;
	printf("1");
	for(i=2;i<n;i++){ 
		if(n%i==0)
			printf(",%d",i);
	}
	printf("\n");
}

int main(){
	register int n,start,end=N;
	printf("1(含)以内的完数有：\n");
	for(start=4;start<=end;start+=2){
		if(start==isperfect1(start)){
			printf("%-7d它的因子有：",start);
			isperfect2(start);
			n++;
		}
	}
	printf("共有%d个完数!",n);
	printf("\n");
}
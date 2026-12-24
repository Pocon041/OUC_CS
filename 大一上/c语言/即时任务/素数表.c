#include<stdio.h> 
#include<math.h> 
#define N 10684
#define M 2000 

int len=2,a[M]={2,3} ;
//store the primes within 10000 

int isprime(int n) {   //ËØÊı·µ»Ø1
	int i,up;
	if(n==2) return(1); 
	if(n<2||n%2==0) return(0); 
	up=(int)sqrt(n)+1; 
	for(i=1;i<len && a[i]<=up;i++){
		if(n%a[i]==0){
			return(0);
		}
	}
	return(1); 
}
 
int main() {
	int i,num,bound; 
	if(N==1) num=0; 
	else if(N==2) num=1; 
	else {
		num=2;
		bound=(int)sqrt(N)+1; 
		for(i=5;i<=N;i+=2) 
			if(isprime(i)) {
				num++; 
				if (i<=bound) a[len++]=i; 
		}
	}
	printf("The mumbers of primes between 1 and %d are: %d\n",N,num);
}
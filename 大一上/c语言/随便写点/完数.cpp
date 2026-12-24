#include<stdio.h>
#include<math.h>
#define N 1e6

int isprime(int n)
{
	int i,up;
	if(n==2)
		return(1);
	else if(n<2 || n%2==0)
		return(0);
	else
    {
        up=(int)sqrt(n)+1;
		for(i=3;i<=up;i+=2)
			if(n%i==0) return(0);
    }
	return(1);
}

int main()
{
	int a,b,i=1,n;
	while(i<=N){
		if(isprime(i)!=1){
			
		}
	}
}
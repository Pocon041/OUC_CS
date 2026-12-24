#include<stdio.h>

int code(int n,int k){
	int finish,v=n/k,v1;
	while(1){
		finish=0;
		v1=v;
		while(v1>0){
			finish+=v1;
			v1/=k;
		}
		if(finish>=n)
			return v;
		v++;
	}
}

int main(){
	int n,v,k;
	scanf("%d%d",&n,&k);
	v=code(n,k);
	printf("%d",v);
}
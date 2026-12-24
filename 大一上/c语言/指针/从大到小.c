#include<Stdio.h>

int main(){
	int a,b,*p1=&a,*p2=&b;
	scanf("%d%d",&a,&b);
	if(a<b){
		p1=&b;
		p2=&a;
	}
	printf("%d %d",*p1,*p2);
	printf("\n");
}
#include<stdio.h>
#include<stdbool.h>

int main() {
	printf("input:");
	int a;
	int j=1;
	int k=7;
	bool flag=true;  //前面有0就是true 
	scanf("%d",&a);
	printf("16进制 is %x\n",a);
	printf("8进制 is %o\n",a);
	printf("2进制 is ");
	for (k = 7; k >= 0; k--) {  
        int n = (a >> k) & 0x01; 
		if(n==1) flag=false;
		if(!flag) printf("%d",n); 
    } 
    if(flag) printf("0");
	return 0;
}

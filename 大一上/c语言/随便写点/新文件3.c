#include<stdio.h>  
  
int main(){  
 int n,num[100],i=0,m,k=0,quit=0;  
 printf("请输入人数（1-100）：");  
 scanf("%d",&n);  
 int *p = &num[0];  
 printf("请输入报数（1-10）：");  
 scanf("%d",&m);  
 for(i=0;i<n;i++)  
 *(p+i)=i+1;  
 printf("离开顺序为：\n");  
 while(quit<n){  
 if(*(p+i)!=0) k++;  
 if(k==m){  
 printf("%5d",*(p+i));  
 *(p+i)=0;  
 k=0;  
 quit++;  
 }  
 i++;  
 if(i==n) i=0;  
 }  
 while(*p==0) p++;  
 return 0;  
}

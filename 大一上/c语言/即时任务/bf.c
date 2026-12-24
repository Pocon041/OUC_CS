#include<stdio.h>
#include<string.h>

int bf(char a[],int n,char b[],int m){
   for(int i = 0;i <= n-m;i++){
      int j = 0;
      while(j < m){
         if(a[i+j] != b[j]){
            break;
         }
         j++;
      }
      if(j == m){
         return i;
      }
  
   }
   return -1;
}


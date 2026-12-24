#include<stdio.h>
#include<string.h>
#include<stdlib.h>
#define N 100

int max(int a,int b){
    if(a>b) return a;
    else return b;
}

char * mergeAlternately(char * word1, char * word2){
    int len1,len2;
	len1=strlen(word1);
    len2=strlen(word2);
    char *ans=(char*)malloc(sizeof(char)*(len1+len2+1));
    int i,j=0;
    for(i=0;i<max(len1,len2);i++){
        if(i<len1){
            ans[j++]=word1[i];
        }
        if(i<len2){
            ans[j++]=word2[i];
        }
    }
    ans[j]='\0';
    return ans;
}

int main(){
    char a[N], b[N];
    char* ans;
    gets(a);
    gets(b);
    ans=mergeAlternately(a,  b);
    puts(ans);
}
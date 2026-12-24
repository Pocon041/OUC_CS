#include<stdio.h>
#include<string.h>
#define N 100

char findTheDifference(char* s, char* t) {
    int tSum = 0;
    for (int i = 0; i < strlen(t); i++) {
        tSum += t[i];
    }

    int sSum = 0;
    for (int i = 0; i < strlen(s); i++) {
        sSum += s[i];
    }

    return tSum - sSum;
}

int main(){
	char s[N],t[N];
	gets(s);
	gets(t);
	char c=findTheDifference(s, t);
	printf("%c\n",c);
}
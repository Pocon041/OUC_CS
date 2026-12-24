#include <stdio.h>
#include <string.h>

void insertsort(char s1[][20],int n) {
    int i,j;
    char high[20];
    for (i=1;i<n;i++) {
        strcpy(high,s1[i]);
        j = i-1;
        while (j>=0&&strcmp(s1[j],high)<0){
            strcpy(s1[j+1],s1[j]);
            j--;
        }
        strcpy(s1[j+1],high);
    }
}

int main() {
    char names[][20] = {"Zhao", "Qian", "Sun", "Li"};
    int n = 4; 
    printf("原数据为:");
    for (int i = 0; i < n; i ++){
        printf("%\n%s", names[i]);
    }
    printf("\n");
    insertsort(names, n);
    printf("逆序结果为:\n");
    for (int i = 0; i < n; i ++){
        printf("%s\n", names[i]);
    }
    return 0;
}
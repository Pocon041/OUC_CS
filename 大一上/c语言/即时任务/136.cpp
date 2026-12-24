#include<stdio.h>
#include<string.h>

void SelectSort(char* name[], int n){
    int i,j;
    for(i=0;i<n-1;i++){
        int k=i;
        for(j=i+1;j<n;j++){
            if(strcmp(*(name+k),*(name+j))>0)
                k=j;
        }
        if(k!=i){
            char* temp = *(name+k);
            *(name+k) = *(name+i);
            *(name+i) = temp;
        }
    }
}

int main(){
    char* name[]={"CHN","CAN","USA","AUS","RUS","KRN","JPN"};
    int size = sizeof(name)/sizeof(name[0]);
    printf("Before sorted£º\n");
    for(int i=0;i<size;i++){
        printf("%s ",*(name+i));
    }
    putchar('\n');
    SelectSort(name, size);
    printf("After sorted£º\n");
    for(int i=0;i<size;i++){
        printf("%s ",*(name+i));
    }
    return 0;
}

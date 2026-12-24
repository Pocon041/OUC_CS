#include<stdio.h>
#include<string.h>

void InsertSort(char** p, int n){   //ÕýÐò
    int i,j;
    char* temp;
    for (i=1;i<n;i++) {
        temp=*(p+i);
        j=i-1;
        while(j>=0&&strcmp(temp,*(p+j)) < 0) {
            *(p+j+1)=*(p+j);
            j--;
        }
        *(p+j+1)=temp;
    }
}

void SelectSort(char* name[], int n){   //ÄæÐò
	int i,j;
	for(i=0;i<n-1;i++){
		int k=i;
		for(j=i+1;j<n;j++){
			if(strcmp(*(name+k),*(name+j)) < 0)
				k=j;
			}
			if(k!=i){
				char *temp=*(name+k);
				*(name+k)=*(name+i);
				*(name+i)=temp;
			}
	}
}


int main(){
	char* name[]={"CHN","CAN","USA","AUS","RUS","KRN","JPN"};
	int i,size;
	size=sizeof(name)/sizeof(name[0]);
	printf("Before sorted£º\n");
	for(i=0;i<size;i++){
		printf("%s ",*(name+i));
	}
	putchar('\n');
	SelectSort(name,size);
	//InsertSort((char**)name,size);
	printf("After sorted£º\n");
	for(i=0;i<size;i++){
		printf("%s ",*(name+i));
	}
	printf("\n");
}

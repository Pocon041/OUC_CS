#include <stdio.h>
#include <string.h>
#include <ctype.h>

int main(){
    int T, n, place = 0;
    char left[] = "LEFT";
    char right[] = "RIGHT";
    scanf("%d",&T);
    char step[20];
    int result[T];
    getchar();
    
    int i,j,k=0;
    int daystep[50];
    int sameAs;
    for (i=0;i<T;i++){
    	place=0;
        scanf("%d", &n);
        for (j=0; j<n; j++){
        	step[20];
            scanf("%s", step);
            if (strcmp(step,left)==0){
                place--;
                daystep[j]=-1;
            }
            else if (strcmp(step,right)==0){
                place++;
                daystep[j]=1;
            }
            else{
            	char temp[5];
                scanf("%s",temp);
                scanf("%d",k);
                place+=daystep[k-1];
                daystep[i]=daystep[k-1];
            }
        }
        result[i]=place;
    }
    for(i=0;i<T;i++){
    	printf("%d",result[i]);
	}
    return 0;
}

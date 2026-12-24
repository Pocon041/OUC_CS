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
    
    int i,j,k;
    int daystep[50];
    int sameAs;
    for (i=0;i<T;i++){
    	place=0;
        scanf("%d", &n);
        for (j=0; j<n; j++){
        	step[20]="\0";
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
                for(k=0;isdigit(step[k]);k++){
                	sameAs=step[k]-'0';
				}
				place+=daystep[sameAs];
				daystep[j]==daystep[sameAs];
            }
        }
        result[i]=place;
    }
    for(i=0;i<T;i++){
    	printf("%d",result[i]);
	}
    return 0;
}

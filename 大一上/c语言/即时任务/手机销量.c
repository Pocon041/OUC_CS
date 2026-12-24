#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<time.h>
#define MAX_SCORE 3000 //手机单月最大销量   单位：万部
#define MIN_SCORE 1000 //手机单月最小销量   单位：万部
#define N 4            //手机厂商数

struct data{
	char name[20];     //手机厂商名称
	int sales[13];     //sales[0]，全年累计销量，当i！=0时，sale[i]表示i月份的销量
};

void bubble(int a[]){
	int i,j,t;
	for(j=0;j<N-1;j++){
		for(i=0;i<N-1-j;i++){
			if(a[i]>a[i+1]){
				t=a[i];
				a[i]=a[i+1];
				a[i+1]=t;
			}
		}
	}
}

int main(){
	struct data company[N];
	strcpy(company[0].name,"华为");
	strcpy(company[1].name,"vivo");
	strcpy(company[2].name,"oppo");
	strcpy(company[3].name,"小米");
	srand((unsigned)time(NULL));
	for(int i=0;i<N;i++){
		int sum=0;
		for(int j=1;j<13;j++){
			company[i].sales[j]=rand()%(MAX_SCORE-MIN_SCORE+1)+MIN_SCORE;
			sum+=company[i].sales[j];
		}
		company[i].sales[0]=sum;
	}
	for(int i=0;i<N;i++){
		printf("%d  ",i+1);
		printf("%s\t",company[i].name);
		for(int j=1;j<13;j++)
			printf("%8d",company[i].sales[j]);
		printf("%8d",company[i].sales[0]);
		printf("\n");
	}
	
	int m=0;
	while(1){
		printf("\nPlease input m(-1<=m<=12,  -1 for exit): ");
		scanf("%d",&m);
		if(m==-1){
			exit (0);
		}
		else if(m>=13){
			printf("error, please input again\n");
			continue;
		}
		else{
			int sales[N],p=1;
    		for(int i=0;i<N;i++){
       			sales[i] = company[i].sales[m];
    		}
			bubble(sales);
			if(m!=0){
				printf("\n\t ***第%d月销量排名***\n", m);
			}
    		else{
    				printf("\t***总销量销量排名***\n");
			}
    		for(int i=N-1;i>=0;i--){
        		for(int j=0;j<N;j++){
            		if(company[j].sales[m] == sales[i]){
            			printf("%2d\t\t",p++);
                		printf("%s\t\t  %d\t\n", company[j].name, company[j].sales[m]);
                	break;
            		}
        		}
    		}		
		}
	}
}

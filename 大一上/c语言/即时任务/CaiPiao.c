#include<stdio.h>
#include<stdlib.h>
#include<time.h>

#define RMAX 35		
#define RN 5		
#define BMAX 12		
#define BN 2		

void init(int a[], int n)
{
	int i;
	for(i=0;i<n;i++)
		a[i]=i+1;
}

void swap(int a[], int i, int j)
{
	int t;
	t=a[i];
	a[i]=a[j];
	a[j]=t;
}

int myrand(int a[], int n, int m)
{
	int k;
	k=rand()%(n-m+1);
	swap(a,k,n-m);
	return(a[n-m]);
}

void sort(int a[], int n)
{
	int i,j,k;
	for(i=0;i<n-1;i++)
	{
		k=i;
		for(j=i+1;j<n;j++)
			if(a[j]<a[k]) k=j;
		if(k!=i) swap(a,i,k);
	}
}

void print(int a[], int n)
{
	int i;
	for(i=0;i<n;i++)
		printf("%02d ",a[i]);
}

int main()
{
	int i, j, num, flag, rball[RMAX];
	int bball[BMAX], rblock[RN], bblock[BN];
	srand((unsigned)time(NULL));
	printf("How many lotteries do you want to buy (1--9): ");
	while((flag=scanf("%d",&num))!=1 || num<1 || num>9)
	{
		if(flag!=EOF)
            while(getchar()!='\n');
		printf("Error! Please input again: ");
	}
	printf("They are:\n");
	for(i=1;i<=num;i++)
	{
		init(rball,RMAX);
		init(bball,BMAX);
		printf("(%d)  ",i);
		for(j=0;j<RN;j++)
			rblock[j]=myrand(rball,RMAX,j+1);
		sort(rblock,RN);
		print(rblock,RN);
		printf("-- ");
		for(j=0;j<BN;j++)
			bblock[j]=myrand(bball,BMAX,j+1);
		sort(bblock,BN);
		print(bblock,BN);
		printf("\n");
	}
	return(0);
}

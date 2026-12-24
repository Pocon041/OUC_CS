#include<stdio.h>
#include<math.h>
#define N 13

int c[N];   //c[i]表示第i行皇后放置的位置(下标）
int count=0;

void print(){
	int i,j;
	for(i=0;i<N;i++){
		for(j=0;j<N;j++)
			printf("%3d",c[i]==j?1:0);	
		printf("\n");
	}
	printf("\n");
}	

int place(int r){ //用来判断在r行的c[r]位置上放置皇后的合法性
	int i;
	for(i=0;i<r;i++){
		if(c[i]==c[r]||abs(r-i)==abs(c[r]-c[i]))//在同一列或对角线上
			return 0;
	}
	return 1;	

//递归方法
void search(int r){
	int i;
	if(r==N){
		count++;
		//print();
	}
	else 
		for(i=0;i<N;i++){//依次试探r行上的每一个位置
			c[r]=i;
			if(place(r)) search(r+1);
		}
}

int main(){
	printf("\n**%d皇后问题**\n\n",N);
	search(0);
	printf("共%d种方案！\n",count);
	return 0;
}
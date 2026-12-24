#include<stdio.h>
#include<math.h>

#define N 13
int c[N];
int count=0;

int place(int r){
	int i;
	for(i=0;i<r;i++){
		if(c[i]==c[r]||abs(i-r)==abs(c[i]-c[r])){
			return 0;
		}
	}
	return 1;
}

void search(int r){
	int i;
	if(r==N){
		count++;
	}
	else{
		for(i=0;i<N;i++){
			c[r]=i;
			if(place(r)) search(r+1);
		}
	}
}	

int main(){
	search(0);
	printf("%d",count);
}
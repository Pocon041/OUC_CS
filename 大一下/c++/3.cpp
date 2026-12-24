#include<iostream>
using namespace std;

int a[5]={1,3,5,7,9};
int arr[3]={0};
int n=3; 
int m=5;
int sum=0;
int K=17;

void dfs(int x,int start){
	if(x>n){
		for(int i=0;i<3;i++){
			if(arr[i]>K) return;
			sum+=arr[i];
			if(sum>=K) return;
		}
		cout<<sum<<endl;
		return;
	}
	
	for(int i=start;i<=5;i++){
		arr[x]=a[i];
		dfs(x+1,i+1);
		arr[x]=0;
	}
}


int main(){
	dfs(1,1);
	return 0;
}
#include<iostream>
using namespace std;

int n,m;
const int N=20;
int arr[N]={0};

void dfs(int x,int start){
	if(x>n){
		for(int i=1;i<=n;i++){
			cout << arr[i] <<" ";
		}
		cout << endl;
		return ;
	}
	
	for(int i=start;i<=m;i++){
		arr[x]=i;
		dfs(x+1,i+1);
		arr[x]=0;
	}
}

int main(){
	cin >> n >> m;
	dfs(1,1);
	return 0;
}
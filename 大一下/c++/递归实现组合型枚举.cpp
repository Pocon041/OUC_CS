#include<iostream>
#include<iomanip>
using namespace std;

int n=0,m=0;    //n代表有多少次位置，m代表有多少数
const int N=20;
int arr[N]={0};

void dfs(int x,int start){
	if(x>n){
		for(int i=1;i<=n;i++){
			cout << setw(3)<<arr[i];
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
#include<iostream>
#include<cstring>
using namespace std;

int n;
const int N=20;
bool st[N];  //Ĭ�ϳ�ʼΪfalse
int arr[N]={0};

void dfs(int x){
	if(x>n){
		for(int i=1;i<=n;i++){
			cout << arr[i] << " ";
		}
		cout << endl;
		return;
	}
	
	for(int i=1;i<=n;i++){
		if(!st[i]){
			st[i]=true;
			arr[x]=i;
			dfs(x+1);
			st[i]=false;
			arr[x]=0;
		}
	}
}

int main(){
	cin >> n;
	dfs(1);
	return 0;
}
#include<iostream>
#include<cstring>
#include<algorithm>

using namespace std;

const int N=20;

int st[N]={0};  //1是选，2是不选，0是未知
int n;

void dfs(int x){
	if(x>n){
		for(int i=1;i<=n;i++){
			if(st[i]==1){
				cout << i << " ";
			}
		}
		cout << endl;
		return;
	}

	//选
	st[x]=1;
	dfs(x+1);
	st[x]=0;

	//不选
	st[x]=2;
	dfs(x+1);
	st[x]=0;
}

int main(){
	cin >> n;
	dfs(1);
	return 0;
}
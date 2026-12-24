#include<iostream>
#include<vector>
using namespace std;

int main(){
	int n;
	cin>>n;
	vector<int> a(n);
	for(int i=0;i<n;i++){
		cin>>a[i];
	}
	int r,t;
	cin>>r>>t;
	if(r>t){
		int key=a[r-1];
		for(int i=r-1;i>=r-t;i--){
			a[i]=a[i-1];
		}
		a[t-1]=key;
		for(int i=0;i<n;i++){
			cout<<a[i]<<" ";
		}
		cout<<endl;
	}
	if(r<t){
		int key=a[r-1];
		for(int i=r-1;i<= t-r;i++){
			a[i]=a[i+1];
		}
		a[t-1]=key;
		for(int i=0;i<n;i++){
			cout<<a[i]<<" ";
		}
		cout<<endl;
	}
	else{
		for(int i=0;i<n;i++){
			cout<<a[i]<<" ";
		}
		cout<<endl;
	}
}
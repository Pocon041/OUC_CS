#include<iostream>
#include<vector>
using namespace std;

int main(){
	int n;
	cin>>n;
	vector<int> a(n);
	for(int i=0;i<n;i++)
		cout<<a[i]<<" ";
	cout<<endl;
	cout<<a.size()<<endl;
}
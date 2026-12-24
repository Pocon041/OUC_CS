#include<iostream>
#include<vector>
#include<iterator>
#include<algorithm>
#include<functional>
using namespace std;

int main(){
	vector<int> s(5);
	for(int i=0;i<5;i++){
		cin>>s[i];
	}
	transform(s.begin(),s.end(),ostream_iterator<int>(cout," "),negate<int>());
	cout<<endl;
	return 0;
}
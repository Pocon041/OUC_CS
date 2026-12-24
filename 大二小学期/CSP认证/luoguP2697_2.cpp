#include<iostream>
using namespace std;
string s;
int ans,p[2000005],last=1000000;
int main()
{
	cin>>s;
	for(int i=1;i<=s.length();i++){
		if(s[i-1]=='R')last++;
		else last--;
		if(!p[last])p[last]=i;
		else ans=max(ans,i-p[last]);
		if(last==1000000)ans=i;
	}
	cout<<ans<<endl;
}
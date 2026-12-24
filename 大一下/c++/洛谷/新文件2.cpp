#include<iostream>
using namespace std;

int main(){
	int a;
	cin>>a;
	int k;
	cin>>k;
	int temp=a;
	int wight=1000;
	int res,ans;
	int count=count;
	for(int i=0;i<4;i++){
		res=temp/wight;
		ans=res%k;
		if(ans!=0){
			cout<<res%k;
			count++;
		}
		temp%=wight;
		wight/=10;
	}
	if(count==0)  cout<<0;
}
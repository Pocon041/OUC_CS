#include<iostream>
#include<iomanip>
using namespace std;

const int N=20;

void search(int a[],int len){
	for(int i=0;i<len;i++){
		int count=0;
		bool exist=false;
		for(int j=0;j<i;j++){
			if(a[j]==a[i]){
				exist=true;
				break;
			}
		}
		if(!exist){
			for(int j=0;j<len;j++){
				if(a[i]==a[j]) count++;
			}
			cout << "\""<<a[i] <<"\""<<"出现的次数为:"<< count ;//<<endl;
			cout << "\t索引为:";
			for(int j=0;j<len;j++){
				if(a[i]==a[j])
					cout << setw(3) << j;
			}
			cout << endl;
		}
	}
}

int main(){
	cout<<"请输入数组长度：";
	int len;
	cin >> len;
	cout << "请输入数组：";
	int a[N];
	for(int i=0;i<len;i++){
		cin >> a[i];
	}
	search(a,len);
	return 0;
}
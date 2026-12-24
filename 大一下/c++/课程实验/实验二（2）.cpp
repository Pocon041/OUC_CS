#include<iostream>
using namespace std;

int max(int x,int y,int z=0){
	int max;
	if(x>y){
		if(y>z)	max=x;
		else max=z; 
	}
	else{
		if(y>z)	max=y;
		else max=z;
	}
	return max;
}

int main(){
	int a,b,c,n;
	cout << "请输入需要比较多少数字(2/3)：";
	cin >> n;
	if(n==2){
		cout << "请输入两个正整数：";
		cin >> a >> b;
		cout << "两数中的最大数为：" << max(a,b) << endl;
	}
	else if(n==3){
		cout << "请输入三个正整数：";
		cin >> a >> b >> c;
		cout << "三数中的最大数为：" << max(a,b,c) << endl;
	}
	return 0;
}
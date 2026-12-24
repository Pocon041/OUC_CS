#include<iostream>
using namespace std;

void GetRating(){
	while(1){
		char grade;
		cout << "请输入代表成绩的字母(输入0退出)：" ;
		cin >> grade;
		while(cin.fail()||grade!='E'&&grade!='G'&&grade!='A'&&grade!='P'&&grade!='0'){
			while(getchar()!='\n');
			cout << "输入出错，请重新输入：";
			cin >> grade;
		}
		if(grade=='0') return;
	}
}

int main(){
	GetRating();
	return 0;
}
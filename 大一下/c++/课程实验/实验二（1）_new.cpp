#include<iostream>
using namespace std;

char GetRating(){
	char grade;
	cout << "请输入代表成绩的字母：" ;
	cin >> grade;
	switch(grade){
		case 'E': return 'E'; break;
		case 'G': return 'G'; break;
		case 'A': return 'A'; break;
		case 'P': return 'P'; break;
		default : cout << "输入出错，请重新输入!" << endl ;
				  while(getchar()!='\n');
				  return GetRating();
	}
}

int main(){
	char grade;
	grade=GetRating();
	return 0;
}
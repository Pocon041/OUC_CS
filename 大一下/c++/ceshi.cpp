#include<iostream>
#include<Windows.h>

using namespace std;

int main(){
	system("color 01");
	cout<<"the world is a buggy game."<<endl<<endl;
	system("pause");
	system("CLS"); 
	
	system("color 24");
	cout<<"?"<<endl<<endl ;
	system("pause");
	system("CLS");
	
	system("color 07");
	cout<<"Now I come back"<<endl;
	SetConsoleTextAttribute(GetStdHandle(STD_OUTPUT_HANDLE),FOREGROUND_INTENSITY | FOREGROUND_GREEN | FOREGROUND_BLUE);
	cout<<"What can U do"<<endl<<endl;
	system("pause");
	
	return 0;
}
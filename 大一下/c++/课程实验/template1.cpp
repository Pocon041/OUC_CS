#include<iostream>
using namespace std;

const int size=6;

template<typename T>
void display(const T* arr){
	for(int i=0;i<size;i++){
		cout<<*(arr+i)<<" ";
	}
	cout<<endl;
}

int main(){
	int a[size]={0,1,2,3,4,5};
	float b[size]={1.1,1.2,1.3,1.4,1.5,1.6};
	display(a);
	display(b);
}
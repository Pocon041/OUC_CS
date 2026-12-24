#include<iostream>
#include<cstring>
using namespace std;

const int N=20;

class Element{
	public:
		Element(int newV,int newC,int newI);
		Element(Element &number);
	private:
		int value;  //数值
		int count;  //出现次数
		int index;  //下标
};

Element::Element(Element &number){
	value=number.value;
	count=number.count;
	index=number.index;
}
Element::Element(int newV,int newC,int newI){
	value=newV;
	count=newC;
	index=newI;
}

void search(int a[],int n){
	for(int i=0;i<n;i++){
		;
	}
}

int main(){
	/*int n;
	cin >> n;
	int a[N];
	for(int i=0;i<n;i++){
		cin >> a[i]; 
	}*/
	int a[N]={1,1,2,3,4,5,6,7,8,9};
	int n=10;
}
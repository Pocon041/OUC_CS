#include<iostream>
#include<iomanip>
using namespace std;

const double PI=3.1415926;

int main(){
	cout << "1.圆形\t\t2.长方形\t3.正方形\t0.退出"  << endl;
	int choice=0;
	while(1){
		cout << "请输入你要选择的图形：" ;
		cin >> choice;
		switch (choice){
		case 1: cout << "请输入圆的半径：";
				double r;
				cin >> r;
				cout << "圆的面积是：" << fixed << setprecision(2) << PI*r*r << endl;
				break;
		case 2: cout << "请分别输入长方形的长和宽：";
				double a,b;
				cin >> a >> b;
				cout << "长方形的面积是：" << fixed << setprecision(2) << a*b << endl;
				break;
		case 3: cout << "请输入正方形的边长：";
				double l;
				cin >> l;
				cout << "正方形的面积是：" << fixed << setprecision(2) << l*l << endl;
				break;
		case 0: exit(0);
		default: cout << "输入错误" << endl;
		}
	}
	
	return 0;
}
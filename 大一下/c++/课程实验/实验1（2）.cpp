#include <iostream>
#include <iomanip>
//#include <climit>
using namespace std;

const double PI = 3.1415926;

int main() {
	cout << "1.圆形\t\t2.长方形\t3.正方形\t0.退出"  << endl;
	int choice = 0;
	while (1) {
		cout << "请输入你要选择的图形：" ;
		cin >> choice;
		while (cin.fail()) {
			cout << "输入出错，请输入1，2，3，0中一个数" << endl << "请输入你要选择的图形：";
			cin.clear();
			//cin.ignore(numeric_limits<streamsize>::max(), '\n'); // 清空输入缓冲区
			while (getchar() != '\n');
			cin >> choice;
		}
		switch (choice) {
			case 1:
				cout << "请输入圆的半径：";
				double r;
				cin >> r;
				while (cin.fail() || r <= 0) {
					cout << "请输入正数" << endl << "请输入圆的半径：";
					cin.clear();
					while (getchar() != '\n');
					cin >> r;
				}
				cout << "圆的面积是：" << fixed << setprecision(2) << PI *r *r << endl;
				break;
			case 2:
				cout << "请分别输入长方形的长和宽：";
				double a, b;
				cin >> a >> b;
				while (cin.fail() || a <= 0 || b <= 0) {
					cout << "请输入正数" << endl << "请输入长方形的长和宽：";
					cin.clear();
					while (getchar() != '\n');
					cin >> a >> b;
				}
				cout << "长方形的面积是：" << fixed << setprecision(2) << a *b << endl;
				break;
			case 3:
				cout << "请输入正方形的边长：";
				double l;
				cin >> l;
				while (cin.fail() || l <= 0) {
					cout << "请输入正数" << endl << "请输入正方形边长：";
					cin.clear();
					while (getchar() != '\n');
					cin >> l;
				}
				cout << "正方形的面积是：" << fixed << setprecision(2) << l *l << endl;
				break;
			case 0:
				exit(0);
			default:
				cout << "输入出错，请输入1，2，3，0中一个数" << endl;
		}
	}
	return 0;
}
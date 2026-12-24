#include <iostream>
#include <iomanip>

using namespace std;

/*long long int fibonacci(int n){
	if(n==1) return 1;
	else if(n==2) return 2;
	else return(fibonacci(n-1)+fibonacci(n-2));
}*/

long long int fibonacci(int n){
	int a=1,b=2,ans=0;
	if(n==1) return 1;
	else if(n==2) return 2;
	else{
		for(int i=0;i<n-2;i++){
			ans=a+b;
			a=b;
			b=ans;
		}
	}
	return ans;
}

int main(){
	cout << "请输入梯子的阶数：" ;
	int n;
	cin >> n;
	while(cin.fail()||n<=0){
		cin.clear();
		while (getchar()!='\n');
		cout << "请输入有效数据"  << endl << "请输入梯子的阶数：";
		cin >> n;
	}
	long long int ans;
	ans=fibonacci(n);
	cout << "一共有" << ans << "种上台阶的方式" << endl;
	return 0;
}
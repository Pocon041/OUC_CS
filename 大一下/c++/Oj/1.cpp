#include<iostream>
#include<map>
#include<cstring>
using namespace std;

int main(){
	string str;
	cin>>str;
	map<char ,int> table;
	for(char c: str){
		table[c]++;
	}
	for(const auto& pair:table){
		std::cout << "Character '" << pair.first << "' appeared " << pair.second << " time(s)" << std::endl;
	}
}
/*#include<iostream>
#include<cstring>
#include<vector>
using namespace std;

const int N=100000;
int count=0;

int main(){
	char s[N];
	cin>>s;
	for(int i=0;i<(int)strlen(s);i++){
		bool exist=false;
		for(int j=i+1;j<(int)strlen(s);j++){
			if(s[i]==s[j]){
				exist=true;
				break;
			}
		}
		if(!exist){
			cout<<s[i]<<" ";
			count++;
		}
	}
	if(count==0) cout<<"no";
}*/

#include <iostream>
#include<cstring>
#include <map>

int main() {
    std::string str;
    std::map<char, int> charCount;

    std::getline(std::cin, str);

	/*for(int i=0;i<str.size();i++){
		char c=str[i];
		charCount[c]++;
	}*/
	
    for (char c : str) {  //对字符串str中的每个字符c进行遍历操作
        charCount[c]++;
    }

    for (const auto &pair : charCount) {
    	if(pair.second==1){
    		std::cout<<pair.first<<" ";
		}
       // std::cout << "Character '" << pair.first << "' appeared " << pair.second << " time(s)" << std::endl;
    }

    return 0;
}
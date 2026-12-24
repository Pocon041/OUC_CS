#include<bits/stdc++.h>
using namespace std;


#define N 100

bool underThree(char* a, int len){
    for(int i=0; i<len; i++){
        int count=0;
        for(int j=0; j<len; j++){
            if(a[i] == a[j]){
                count++;
            }
        }
        if(count >= 3) return false; 
    }
    return true;
}

int countTypeNum(char* a, int len){
    int isCapital = 0;
    int isChar = 0;
    int isNumber = 0;
    int isSymbol = 0;
    for(int i=0; i<len; i++){
        if(48<=a[i] && a[i]<=57){
            isNumber = 1;
        }
        else if(65<=a[i] && a[i]<=90){
            isChar = 1;
        }
        else if(97<=a[i] && a[i]<=122){
            isChar = 1;
        }
        else{
            isSymbol = 1;
        }
    }
    int count = isChar + isNumber + isSymbol;
    return count;
}

int main(){
    // char a[N];
    // cin>>a;
    // int len = strlen(a);
    //if(!underThree(a,len)) cout<<"0"<<endl;
    //cout << countTypeNum(a,len) <<endl;
    int n;
    cin>>n;
    char a[100];
    for(int i=0;i<n;i++){
        cin >> a;
        int len = strlen(a);
        if(len>=6 && underThree(a,len) && countTypeNum(a,len)>=3){
            cout<<"2"<<endl;
        }
        else if(len>=6 &&  countTypeNum(a,len)>=3){
            cout<<"1"<<endl;
        }
        else{
            cout<<"0"<<endl;
        }
    }

    return 0;
}
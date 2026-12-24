#include<bits/stdc++.h>

using namespace std;

#define N 8

map<string,int> table;


int main(){
    int n;
    cin>>n;


    for(int i=0;i<n;i++){
        string s,t;
        for(int i=0;i<8;i++){
            cin>>t;
            s+=t;
        }
        cout<<++table[s]<<endl;
    }
    return 0;
}
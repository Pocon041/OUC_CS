#include<bits/stdc++.h>
using namespace std;

map<char,char> f;


string mapping(string p, int time){
    for(int n=0; n<time; n++){
        for(int i=0; i<p.size(); i++){
            for(auto pair : f){
                if(p[i] == pair.first){
                  p[i] = pair.second;
                  break;
                }
            }
        }
    }
    return p;
}

int main(){
    string s;
    getline(cin,s);

    int n;
    cin>>n;
    while(getchar()!='\n');
    

    for(int i=0; i<n; i++){
        getchar();
        char a = getchar();
        char b = getchar();
        while(getchar()!='\n');

        f.insert(pair<char,char>(a,b));
    }



    string p = s.substr(1,s.size()-2);


    int qNum;
    cin>>qNum;
    int q[qNum];
    for(int i=0;i<qNum;i++){
        cin>>q[i];
    }
    

    for(int i=0;i<qNum;i++){
        cout<<"#"<<mapping(p,q[i])<<"#"<<endl;
    }

    return 0;
}
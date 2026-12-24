#include<bits/stdc++.h>
using namespace std;

map<string,int> passage_emerge;

int main(){
    int n,m;
    cin>>n>>m;
    while(getchar()!='\n');
    for(int i=0;i<n;i++){
        string s;
        cin>>s;
        for(char& c : s){
            c = tolower(c);
        }
        if(passage_emerge[s] < 1){
            passage_emerge[s]++;
        }
    }
    for(int i=0;i<m;i++){
        string s;
        cin>>s;
        for(char& c : s){
            c = tolower(c);
        }
        if(passage_emerge[s] < 2){
            passage_emerge[s]++;
        }
    }

    int count_bing = 0;
    int count_jiao = 0;

    for(auto pair : passage_emerge){
        count_bing++;
        if(pair.second == 2){
            count_jiao++;
        }
    }
    cout<<count_jiao<<endl<<count_bing<<endl;



    for(auto pair : passage_emerge){
        cout<<pair.first<<" "<<pair.second<<endl;
    }
}
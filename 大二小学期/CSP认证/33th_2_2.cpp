#include<bits/stdc++.h>
using namespace std;

map<string,int> word_in_pass_A;
map<string,int> word_in_pass_B;
map<string,int> word_in_pass_A_n_B;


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
        word_in_pass_A[s]++;
        word_in_pass_A_n_B[s]++;
    }

    for(int i=0;i<m;i++){   
        string s;
        cin>>s;
        for(char& c : s){
            c = tolower(c);
        }
        word_in_pass_B[s]++;
        word_in_pass_A_n_B[s]++;
    }

    int bing = word_in_pass_A_n_B.size();
    int jiao = word_in_pass_A.size() + word_in_pass_B.size() - word_in_pass_A_n_B.size();
    cout<<jiao<<endl<<bing<<endl;

    // for(auto pair : word_in_pass_A){
    //     cout<<pair.first<<" "<<pair.second<<endl;
    // }
}
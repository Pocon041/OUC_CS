#include<bits/stdc++.h>
using namespace std;

typedef struct
{
    /* data */
    int time = 0;
    int passage = 0;
    bool added = false;
} Word;


int main(){
    int n,m;
    cin>>n>>m;
    vector<Word> w(m);

    vector<int> a(101,0);

    for(int i=0;i<n;i++){
        cin>>a[i];
        for(int j=0;j<a.size();j++){
            w[a[j]].time++;
            w[a[j]].added = true;
        }
        for(int j=0; j<m; j++){
            if(w[j].added == true){
                w[j].passage++;
                w[j].added = false;
            }
        }
    }
    for(int i=0;i<m;i++){
        cout<<w[i].time<<" "<<w[i].passage<<endl;

    }
    return 0;

}
#include<bits/stdc++.h>
using namespace std;


typedef struct{
    int word_count;
    int passage_count;
}Word;

int main(){
    int n,m;
    cin>>n>>m;

    vector<Word> ans(m+1);

    for(int i=0;i<n;i++){
        int len;
        cin>>len;
        vector<bool> appeared_in_this_pass(m+1,false);
        for(int j=0;j<len;j++){
            int word;
            cin>>word;
            ans[word].word_count++;
            if(!appeared_in_this_pass[word]){
                ans[word].passage_count++;
                appeared_in_this_pass[word] = true;
            }
        }
    }
    for(int i=0;i<=m;i++){
        if(ans[i].word_count > 0) {
            cout<<ans[i].passage_count<<" "<<ans[i].word_count<<endl;
        }
    }
    return 0;
}
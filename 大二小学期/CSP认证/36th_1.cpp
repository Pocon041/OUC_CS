#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,k;
    cin>>n>>k;

    int x,y;
    pair<int,int> loc;
    string trace;
    for(int i=0;i<k;i++){
        cin>>x>>y;
        loc.first = x;
        loc.second = y;

        cin>>trace;

        for(int j=0; j<trace.size();j++){
            if(trace[j] == 'f' && loc.second+1<=n){
                loc.second += 1;
            }
            else if(trace[j] == 'b' && loc.second-1>=1){ 
                loc.second -= 1;
            }
            else if(trace[j] == 'l' && loc.first-1>=1){
                loc.first -= 1;
            }
            else if(trace[j]  == 'r' && loc.first+1<=n){ 
                loc.first += 1;
            }
        }
        cout<<loc.first<<" "<<loc.second<<endl;
    }

    return 0;
}
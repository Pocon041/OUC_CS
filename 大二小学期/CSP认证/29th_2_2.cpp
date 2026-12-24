#include<bits/stdc++.h>
using namespace std;


priority_queue< pair<int,int> > q;
int min_day = 0;

int main(){
    int n,m,k;
    cin>>n>>m>>k;
    while(n--){
        int t,c;
        cin>>t>>c;
        q.push({t,c});
        min_day = max(min_day,t);
    }
    
    while(m>0 && min_day > k){
        auto p = q.top();   q.pop();

        if(p.first <= k) {
            min_day = k;
            break;
        }

        if(p.second > m){
            min_day = p.first;
            break;
        }

        p.first--;
        m -= p.second;
        
        q.push(p);
        //min_day = p.first;
        min_day = q.top().first;
    }

    cout<<min_day<<endl;

}
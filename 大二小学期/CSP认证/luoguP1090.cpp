#include<bits/stdc++.h>
using namespace std;

priority_queue<int, vector<int>, greater<int> > q;

int main(){
    int n;
    cin>>n;
    while(n--){
        int a;
        cin>>a;
        q.push(a);
    }

    long long sum = 0;

    while(!q.empty()){

        if(q.size() == 1) break;

        auto a = q.top(); q.pop();
        auto b = q.top(); q.pop();
        sum = sum + a + b;
        q.push(a+b);
    }

    cout<<sum<<endl;
    return 0;
}
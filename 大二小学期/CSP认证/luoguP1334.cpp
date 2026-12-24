#include<bits/stdc++.h>
using namespace std;

priority_queue<int, vector<int>, greater<int> > q;

int main(){
    int n;
    cin>>n;
    long long sum = 0;
    while(n--){
        int l;
        cin>>l;
        q.push(l);
    }

    while(!q.empty()){   
       auto a = q.top();    q.pop();
       auto b = q.top();    q.pop();

       sum = sum + a + b;
       q.push(a+b);

       if(q.size() == 1) break;

    }

    cout<<sum<<endl;
    return 0;
}
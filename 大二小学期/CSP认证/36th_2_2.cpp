#include<bits/stdc++.h>
using namespace std;

int main(){
    int n;
    cin >> n;

    vector<int> a(n + 2);
    vector<int> b(n + 2, 0); 
    vector<int> c(n + 2);
    vector<int> premax(n + 2);
    vector<int> sufmax(n + 3); 
    vector<int> ans(n + 1);

    for(int i = 1; i <= n + 1; i++){
        cin >> a[i];
    }
    for(int i = 1; i <= n; i++){
        cin >> b[i];
    }

    const int INF = 1e9;
    premax[0] = -INF;
    sufmax[n + 2] = -INF;
    c[0] = 0;

    for(int i = 1; i <= n + 1; i++){
        c[i] = c[i - 1] + a[i] - b[i - 1];
        premax[i] = max(premax[i - 1], c[i]);
    }

    for(int i = n + 1; i >= 1; --i){
        sufmax[i] = max(sufmax[i + 1], c[i]);
    }

    for(int i = 1; i <= n; ++i){
        ans[i] = max(premax[i], sufmax[i + 1] + b[i]);
        cout << max(ans[i], 0) << " ";
    }
    cout << endl;

    return 0;
}
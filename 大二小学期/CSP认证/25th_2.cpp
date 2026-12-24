#include<bits/stdc++.h>
using namespace std;

int t[10000000] = {};
int c[10000000] = {};

int main(){
    int n,m,k;
    cin>>n>>m>>k;

    

    for(int i=0;i<n;i++){
        cin>>t[i];
        cin>>c[i];
    }

    int q;
    
    for(int i=0;i<m;i++){
        int count = 0;
        cin>>q;
        int start = q+k;
        for(int j=0;j<n;j++){
            if(t[j]<start)  continue;
            else{
                if(c[j] + start > t[j]){
                    count++;
                }
            }
        }
        cout<<count<<endl;
    }

    return 0;
}

/*
* 这么大的数组要在堆里，所以要么使用vector，要么定义为全局变量
*/
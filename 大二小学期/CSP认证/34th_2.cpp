#include<bits/stdc++.h>
using namespace std;


int n,m,t;



vector<vector<int>> Reshape(vector<vector<int>> M,int p,int q){
    int n = M.size();
    int m = M[0].size();
    vector<vector<int>> ret(p,vector<int>(q));
    vector<int> A(n*m,0);
    int k=0;
    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            A[k++]= M[i][j];
        }
    }
    k=0;
    for(int i=0;i<p;i++){
        for(int j=0;j<q;j++){
            ret[i][j] = A[k++];
        }
    }
    return ret;
}

vector<vector<int>> Transpose(vector<vector<int>> M){
    vector<vector<int>> ret(m,vector<int> (n));
    for(int i=0;i<m;i++){
        for(int j=0;j<n;j++){
            ret[i][j] = M[j][i];
        }
    }
    return ret;
}

int main(){
    cin>>n>>m>>t;
    vector<vector<int>> M(n,vector<int>(m));

    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            cin>>M[i][j];
        }
    }

    for(int i=0;i<t;i++){
        int op,a,b;
        cin>>op>>a>>b;
        if(op == 1){
            M = Reshape(M,a,b);
            n = a;
            m = b;
        }
        else if(op == 2){
            M = Transpose(M);
            int k = 0;
            swap(n,m);
        }
        else if(op == 3){
            cout<<M[a][b]<<endl;
        }
    }
    return 0;
}

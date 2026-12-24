#include<bits/stdc++.h>
using namespace std;


vector<int> A;

void reshape(vector<vector<int>>& M,int p,int q){
    int n = M.size();
    int m = M[0].size();
    
    //M.resize(p,vector<int>(q));

    M.resize(p);
    for(auto& vec : M){
        vec.resize(q);
    }
    
    int k = 0;
    for(int i=0;i<p;i++){
        for(int j=0;j<q;j++){
            M[i][j] = A[k++];
        }
    }
}

void transposed(vector<vector<int>>& M){
    vector<vector<int>> N = M;
    int n = M.size();
    int m = M[0].size();

    M.resize(m);
    for(auto& vec : M){
        vec.resize(n);
    }

    for(int i=0;i<m;i++){
        for(int j=0;j<n;j++){
            M[i][j] = N[j][i];
        }
    }
    int k=0;
    for(int i=0;i<m;i++){
        for(int j=0;j<n;j++){
            A[k++] = M[i][j];
        }
    }

}

int main(){
    int n,m,t;
    cin>>n>>m>>t;

    vector<vector<int>> M(n,vector<int>(m));
    
    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            cin>>M[i][j];
        }
    }

    A.resize(n*m);
    int k=0;
    for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            A[k++] = M[i][j];
        }
    }
    
    while(t--){
        int op,a,b;
        cin>>op>>a>>b;
        if(op == 1){
            reshape(M,a,b);
        }
        else if(op == 2){
            transposed(M);
        }
        else if(op == 3){
            cout<<M[a][b]<<endl;
        }

    }

    // for(int i=0;i<M.size();i++){
    //     for(int j=0;j<M[0].size();j++){
    //         cout<<M[i][j]<<" ";
    //     }
    //     cout<<endl;
    // }
}
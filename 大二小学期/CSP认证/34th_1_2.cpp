#include<bits/stdc++.h>
using namespace std;


int n,m,p,q;
int t;


int M[100][100];
int A[10000];
int N[100][100];

int main(){
    
    cin>>n>>m>>t;
    p = n;
    q = m;

    for(int i=0; i<n; i++){
        for(int j=0; j<m; j++){
            scanf("%d",&M[i][j]);
        }
    }

    for(int i=0;i<t;i++){
        int op,a,b;
        cin>>op>>a>>b;
        if(op == 1){
            int k=0;
            p = a;
            q = b;
            //cout<<p<<" "<<q<<endl;
            for(int i=0; i<n; i++){
                for(int j=0; j<m; j++){
                    A[k] = M[i][j];
                    k++;
                }
            }
            
            k = 0;
            for(int i=0; i<p; i++){
                for(int j=0; j<q; j++){
                    N[i][j] = A[k];
                    k++;
                }
            }

            n = a;
            m = b;
            k = 0;
            for(int i=0; i<n; i++){
                for(int j=0; j<m; j++){
                    M[i][j] = A[k];
                    k++;
                }
            }
        }
        if(op == 2){
            int old_n = n;
            int old_m = m;

        for(int i=0; i<old_m; i++){
            for(int j=0; j<old_n; j++){
                N[i][j] = M[j][i];
        }   
        swap(n,m);
        for(int i=0; i<n; i++){
            for(int j=0; j<m; j++){
                M[i][j] = N[i][j];
            }
        }
    }
        }
        if(op == 3){
            cout<<M[a][b]<<endl;

        }
    }
    return 0;
}
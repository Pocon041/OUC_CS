//https://blog.csdn.net/qq_45123552/article/details/140524046
#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,m,p,q;
    scanf("%d %d %d %d",&n,&m,&p,&q);

    if(n*m != p*q)  return 0;

    int M[n][m];
    int A[n*m];
    int N[p][q];

    //Build Matrix M
    for(int i=0; i<n; i++){
        for(int j=0; j<m; j++){
            scanf("%d",&M[i][j]);
        }
    }

    //Linearization to Array
    int k=0;
    for(int i=0; i<n; i++){
        for(int j=0; j<m; j++){
            A[k++] = M[i][j];
        }
    }
    
    //Rebuild to Matrix N
    k = 0;
    for(int i=0; i<p; i++){
        for(int j=0; j<q; j++){
            N[i][j] = A[k++];
        }
    }

    for(int i=0; i<p; i++){
        for(int j=0; j<q; j++){
            printf("%d ",N[i][j]);
        }
        printf("\n");
    }
    return 0;
}
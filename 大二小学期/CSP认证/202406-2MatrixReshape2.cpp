//https://blog.csdn.net/qq_45123552/article/details/140524591
#include<bits/stdc++.h>
using namespace std;

int main(){
    int n,m,num;
    scanf("%d %d %d",&n,&m,&num);
    int M[n][m];
    int k = 0;
    int A[m*n];
    for(int i=0;i<n;i++){
        for(int j=0; j<m; j++){
            scanf("%d",&M[i][j]);
            A[k++] = M[i][j];
        }
    }
    for(int n=0 ; n<num; n++){
        int choice, p , q;
        scanf("%d %d %d",&choice,&p,&q);
        if(choice == 1){
            
        }
    }
}
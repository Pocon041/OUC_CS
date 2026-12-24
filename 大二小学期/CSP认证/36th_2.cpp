#include<bits/stdc++.h>
using namespace std;

int n;
int a[10000] = {};
int b[10000] = {};

int step(){
    int k = 0;
    int w = 0;
    for(int i=0;i<n+1;i++){
        k += b[i];
        if(k-a[i] < 0){
            w += a[i] - k;
            k = 0;
        }
        else{
            k -= a[i];
        } 
    }
    return w;
}


int main(){

    cin>>n;

    for(int i=0; i<n+1;i++){
        cin>>a[i];
    }

    for(int j=1; j<=n; j++){
        cin>>b[j];       
    }

    int w=0;
    
    for(int i=1; i<=n; i++){
        int temp = b[i];
        b[i] = 0;
        cout<<step()<<" ";
        b[i] = temp;
    }

    return 0;


}
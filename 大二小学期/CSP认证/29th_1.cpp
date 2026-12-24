#include<bits/stdc++.h>
using namespace std;

int n,a,b;

int checkX(int x){
    if(x<0) return 0;
    if(x>a) return a;
    return x;
}

int checkY(int y){
    if(y<0) return 0;
    if(y>b) return b;
    return y;
}

int main(){
    int count = 0;
    cin>>n>>a>>b;

    for(int i=0;i<n;i++){
        int x1,y1,x2,y2;
        cin>>x1>>y1>>x2>>y2;

        int nx1 = checkX(x1);
        int nx2 = checkX(x2);
        int ny1 = checkY(y1);
        int ny2 = checkY(y2);


        count += (nx2-nx1) * (ny2- ny1);
    }
    cout<<count<<endl;
    return 0;
}
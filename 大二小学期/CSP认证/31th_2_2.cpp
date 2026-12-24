#include<bits/stdc++.h>
using namespace std;

double stretch(double x,double n){
    return x*n;
}

double rotate_x(double x,double y ,double k){
    return x*cos(k) - y*sin(k);
}

double rotate_y(double x,double y,double k){
    return x*sin(k) + y*cos(k);
}

vector<double> vec_stretch;
vector<double> vec_rotate;

int main(){
    int n,m;
    cin>>n>>m;
    vec_stretch.resize(n+1);
    vec_stretch[0] = 1;
    vec_rotate.resize(n+1);
    for(int i=1;i<=n;i++){
        int choice;
        cin>>choice;
        double k;
        cin>>k;
        if(choice == 1){
            vec_stretch[i] = vec_stretch[i-1] *  k;
            vec_rotate[i] = vec_rotate[i-1];
        }
        if(choice == 2){
            vec_rotate[i] = vec_rotate[i-1] + k;
            vec_stretch[i] = vec_stretch[i-1];
        }
    }



    while(m--){
        int i,j;
        double x,y;
        cin>>i>>j>>x>>y;
        x = stretch(x,vec_stretch[j] / vec_stretch[i-1]);
        y = stretch(y,vec_stretch[j] / vec_stretch[i-1]);

        double temp = x;
        x = rotate_x(x,y,vec_rotate[j] - vec_rotate[i-1]);
        y = rotate_y(temp,y,vec_rotate[j] - vec_rotate[i-1]);

        cout<<fixed<<setprecision(3)<<x<<" "<<y<<endl;
        
    }

    return 0;

    // for(auto pair : t){
    //     cout<<pair.first<<" "<<pair.second<<endl;
    // }
}
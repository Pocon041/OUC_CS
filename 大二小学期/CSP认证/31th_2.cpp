#include<bits/stdc++.h>

using namespace std;

double stretch(double a,double k){
    return k*a;
}

double rotateX(double x, double y ,double d){
    x = x*cos(d) - y * sin(d);
    return x;
}

double rotateY(double x, double y ,double d){
    y = x*sin(d) + y * cos(d);
    return y;
}

int main(){
    int n,m;
    cin>>n>>m;
    map<int,pair<int,double>> ins;
    for(int i=1;i<=n;i++){
        int order;
        double number;
        cin>>order>>number;
        ins.insert({i,{order,number}});
    }
    int a,b;
    double x,y;
    for(int i=0;i<m;i++){
        cin>>a>>b;
        int orderA = ins.at(a).first;
        double numberA = ins.at(a).second;
        cin>>x>>y;
        if(a==b){
            if(orderA == 1){
                x = stretch(x,numberA);
                y = stretch(y,numberA);
            }
            else if(orderA == 2){
                double temp = x;
                x = rotateX(x,y,numberA);
                y = rotateY(temp,y,numberA);
            }
            cout<<x<<" "<<y<<endl;
            continue;
        }    

        int orderB = ins.at(b).first;
        double numberB = ins.at(b).second;
        
        for(int i=a; i<=b; i++){
            int order = ins.at(i).first;
            double number = ins.at(i).second;
            if(order == 1){
                x = stretch(x,number);
                y = stretch(y,number);
            }
            else if(order == 2){
                double temp = x;
                x = rotateX(x,y,number);
                y = rotateY(temp,y,number);
            }

        }

        cout<< fixed << setprecision(3) <<x<<" "<<y<<endl;
    }

    // for(auto entry : ins){
    //     cout<<entry.first<<" "<<entry.second.first<<" "<<entry.second.second<<endl;
    // }
    // cout<<ins.at(2).first<<endl;

    return 0;
    
}




/*
* 更新x,y的时候，x要存一个副本。如果不想存副本的话，xy以pair存储
* map.at(i)取得是键为 i 的值
* 注意范围
* 注意如何规定小数点精度
*/
#include<bits/stdc++.h>

using namespace std;

int n,m,k;
vector<int> t(100000,0);
vector<int> c(100000,0);

int indexOfMax(vector<int> arr){
    int max = 0;
    int index = 0;
    for(int i=0; i<n; i++){
        if(arr[i] > max){
            max = arr[i];
            index = i;
        }
    }
    return index;
}

bool allLeastDays(vector<int> time){
    for(int i=0;i<n;i++){
        if(time[i]>k)   return false;
    }
    return true;
}

int main(){
    cin>>n>>m>>k;
    for(int i=0;i<n;i++){
        cin>>t[i];
        cin>>c[i];
    }

    while(m>0 && !allLeastDays(t)){
        int index = indexOfMax(t);
        if(t[index] == k){
            cout<<k<<endl;
            return 0;
        }
        
        if(m - c[index] < 0){
            cout<<t[index]<<endl;
            return 0;
        }

        m -= c[index];
        t[index]--;
    }
    int index = indexOfMax(t);
    cout<<t[index]<<endl;
    return 0;
}
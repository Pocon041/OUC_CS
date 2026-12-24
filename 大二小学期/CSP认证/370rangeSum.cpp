#include<bits/stdc++.h>
using namespace std;

vector<int> nums;
vector<int> diff;

int main(){
    int n;
    cin>>n;
    nums.resize(n);
    diff.resize(n);

    int k;
    cin>>k;
    while(k--){
        int start,end,inc;
        cin>>start>>end>>inc;

        diff[start] += inc;
        if(end+1 < n){
            diff[end+1] -= inc;
        } 
    }

    nums[0] = diff[0];

    for(int i=1; i<n; i++){
        nums[i] = diff[i] + nums[i-1];
    }

    for(auto num : nums){
        cout<<num<<" ";
    }
    cout<<endl;
    return 0;

}
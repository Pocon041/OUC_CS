#include<bits/stdc++.h>
using namespace std;

vector<int> nums = {1,2,3,4};
vector<int> path;
vector<vector<int>> res;

void backTrack(int n, int k, int startIndex){
    if(path.size() == k){
        res.push_back(path);
        return;
    }

    for(int i=startIndex; i<n-(k-path.size())+1; i++){
        path.push_back(nums[i]);
        backTrack(n,k,i+1);
        path.pop_back();
    }
}

int main(){
    int n=nums.size();
    int k = 2;
    backTrack(n,k,0);
    for(auto vec : res){
        for(auto num : vec){
            cout<<num<<" ";
        }
        cout<<endl;
    }

}
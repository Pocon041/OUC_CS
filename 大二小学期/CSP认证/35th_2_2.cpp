#include <iostream>
#include <vector>
#include <map>
#include <algorithm>
#include <string>

using namespace std;

map<char, char> word;

string trans(string s)
{
    for (int i = 1; i < s.size() - 1; i++)
    {
        auto it = word.find(s[i]);
        if (it != word.end())
        {
            s[i] = it->second;
        }
    }
    return s;
}

int main()
{
    string s;
    getline(cin, s);
    int n, m;
    cin >> n;
    cin.ignore();
    for (int i = 0; i < n; i++)
    {
        string t;
        getline(cin, t);
        word[t[1]] = t[2];
    }
    vector<string> ans;
    ans.push_back(s);
    int cycle = 0;
    bool found_cycle = false;
    int max_attempts = 10000;
    for (int i = 1; i < max_attempts; i++)
    {
        ans.push_back(trans(ans[i - 1]));
        if (ans[i] == s)
        {
            break;
        }
    }
    cycle = ans.size() - 1;
    
    cin >> m;
    while (m--)
    {
        int t;
        cin >> t;
        cout << ans[t % cycle] << endl;
    }
    return 0;
}

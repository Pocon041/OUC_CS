#include <iostream>
#include <vector>
#include <unordered_set>
#include <algorithm> // 用于std::find
#include <set>

using namespace std;

vector<vector<int>> c;
vector<vector<int>> Mfg;
int N = 0;//点的数量-1
int M = 0;//边的数量
int sum = 0;
int index = 0;
vector<int> IndexOfOne;//记录一个生成树的边
vector<vector<int>> IndexOfEvery;//记录所有的生成树的边
vector<vector<int>> point;//记录每个点所连的边(生成树中的边）
vector<int> re_edge;//记录基本回路
vector<int> pointset1, pointset2, pointset;

//由边知道对应的相邻矩阵
static vector<vector<int>> ConvertToAdjacencyMatrix(const vector<int>& t, const vector<vector<int>>& b) {
    vector<vector<int>> a(N + 1, vector<int>(N + 1));
    for (int x : t) {
        int k[2] = { 0,0 }, i = 0;
        for (int j = 0; j <= N; j++) {
            if (b[j][x]) {
                k[i++] = j;
            }
        }
        a[k[0]][k[1]] = 1;
        a[k[1]][k[0]] = 1;
    }
    return a;
}

bool judeg(int i, const vector<int>& t) {
    for (int j : t) {
        if (j == i) return 1;
    }
    return 0;
}

void find(int begin, int last, vector<vector<int>>& edge) {
    pointset[index] = begin;
    index++;
    for (int i : point[begin]) {
        if (i != last) {
            if (begin == edge[i][0]) {
                find(edge[i][1], i, edge);
            }
            else {
                find(edge[i][0], i, edge);
            }
        }
    }
}

bool connected(int p1, int p2) {
    bool inSet1 = std::find(pointset1.begin(), pointset1.end(), p1) != pointset1.end();
    bool inSet2 = std::find(pointset2.begin(), pointset2.end(), p2) != pointset2.end();

    // 检查p1和p2是否都在pointset1中，或者都在pointset2中
    return (inSet1 && inSet2) || (!inSet1 && !inSet2);
}

void ConnectedComponent(int e, vector<vector<int>>& edge) {
    index = 0;
    pointset.clear();
    pointset.resize(M, -1);
    find(edge[e][0], e, edge);
    pointset1 = pointset;
    index = 0;
    pointset.clear();
    pointset.resize(M, -1);
    find(edge[e][1], e, edge);
    pointset2 = pointset;
}

//返回补集
vector<int> findComplement(const vector<int>& subset, const vector<int>& universe) {
    vector<int> complement;

    // 遍历全集中的每个元素
    for (int element : universe) {
        // 如果子集中没有当前元素，则将其添加到补集中
        if (std::find(subset.begin(), subset.end(), element) == subset.end()) {
            complement.push_back(element);
        }
    }

    return complement;
}

//对称差
vector<int> Xor(const vector<int>& _1, const vector<int>& _2) {
    unordered_set<int> elementsIn_1(_1.begin(), _1.end());
    unordered_set<int> elementsIn_2(_2.begin(), _2.end());
    vector<int> result;
    // 添加在 _1 中但不在 _2 中的元素
    for (int element : _1) {
        if (elementsIn_2.find(element) == elementsIn_2.end()) {
            result.push_back(element);
        }
    }
    // 添加在 _2 中但不在 _1 中的元素
    for (int element : _2) {
        if (elementsIn_1.find(element) == elementsIn_1.end()) {
            result.push_back(element);
        }
    }
    return result;
}


//找出这个弦对应的回路，输入起点，终点
bool cycle(int begin, int end, int last_edge, int index, vector<vector<int>>& edge) {
    if (begin == end) return 1;
    for (int i : point[begin]) {
        if (i != last_edge) {
            re_edge[index] = i;
            if (edge[i][0] == begin) {
                if (cycle(edge[i][1], end, i, index + 1, edge)) return 1;
            }
            else {
                if (cycle(edge[i][0], end, i, index + 1, edge)) return 1;
            }
        }
    }
    return 0;
}

// 函数用于执行矩阵减法
vector<vector<int>> matrixSubtraction(const vector<vector<int>>& matrixA, const vector<vector<int>>& matrixB) {
    int rows = matrixA.size();
    int cols = matrixA[0].size();
    vector<vector<int>> result(rows, vector<int>(cols, 0));
    if (matrixA.size() != matrixB.size() || matrixA[0].size() != matrixB[0].size()) {
        cerr << "Error: Matrices dimensions do not match for subtraction." << std::endl;
        return result;
    }
    for (int i = 0; i < rows; ++i) {
        for (int j = 0; j < cols; ++j) {
            result[i][j] = matrixA[i][j] - matrixB[i][j];
        }
    }
    return result;
}

static int valueOfMatrix(int n, vector<vector<int> >a)
{
    // 使用递归算法计算行列式的值
    if (n == 1)
    {
        return a[0][0];
    }
    else if (n == 2)
        return a[0][0] * a[1][1] - a[0][1] * a[1][0];
    else
    {
        int sum = 0;
        for (int k = 0; k < n; k++)
        {
            vector<vector<int> > b;
            for (int i = 1; i < n; i++)
            {
                vector<int>c;
                for (int j = 0; j < n; j++)
                {
                    if (j == k)
                        continue;
                    c.push_back(a[i][j]);
                }
                b.push_back(c);
            }
            sum = k % 2 == 0 ? sum + a[0][k] * valueOfMatrix(n - 1, b) : sum - a[0][k] * valueOfMatrix(n - 1, b);
        }
        return sum;
    }
}

//Laplacian 拉普拉斯矩阵
//传入相邻矩阵，输出他的生成树个数
int Laplacian(vector<vector<int>>& t)
{
    vector<vector<int>> temp(N + 1, vector<int>(N + 1));
    for (int i = 0; i <= N; i++) {
        int sum_ = 0;
        for (int j = 0; j <= N; j++) {
            sum_ += t[j][i];
        }
        temp[i][i] = sum_;
    }
    temp = matrixSubtraction(temp, t);
    temp.erase(temp.begin());
    for (vector<int> _1 : temp) {
        _1.erase(_1.end() - 1);
    }
    int _4 = valueOfMatrix(N, temp);
    return _4 > 0 ? _4 : -_4;
}

//生成树DFS算法求个数和具体的方案
void spanning_tree(int indexOfMgf, int indexOfc) {
    if (indexOfc >= N) return;
    if (indexOfMgf > M - N + indexOfc) {
        return;
    }
    for (int i = 0; i < N; i++) {
        c[i][indexOfc] = Mfg[i][indexOfMgf];
    }
    IndexOfOne[indexOfc] = indexOfMgf;
    if (indexOfc == N - 1) {
        if (valueOfMatrix(c.size(), c)) {
            IndexOfEvery.push_back(IndexOfOne);
            sum++;
        }
    }
    spanning_tree(indexOfMgf + 1, indexOfc + 1);
    spanning_tree(indexOfMgf + 1, indexOfc);
}

int main() {
    vector<vector<int>> a; // 邻接矩阵
    int num;
    cout << "请输入端点数：";
    cin >> num;
    for (int i = 0; i < num; ++i) {
        vector<int> temp1(num, 0); // 初始化行向量
        for (int j = 0; j < num; ++j) {
            int temp;
            cin >> temp;
            temp1[j] = temp;
        }
        a.push_back(temp1);
    }
    int num_edge = 0;
    for (int i = 0; i < num; ++i) {
        for (int j = i; j < num; ++j) {
            if (a[i][j] == 1) {
                num_edge++;
            }
        }
    }
    cout << "num_edge=" << num_edge << endl;

    vector<vector<int>> b(num, vector<int>(num_edge, 0)); // 关联矩阵
    vector<vector<int>> edge(num_edge, vector<int>(2));//记录边的两个端点
    point.resize(num);//记录每个点和那些边相连
    int edge_index = 0;
    for (int i = 0; i < num; ++i) {
        for (int j = i; j < num; ++j) {
            if (a[i][j] == 1) {
                b[i][edge_index] = 1; // 边连接顶点i
                b[j][edge_index] = 1; // 边连接顶点j
                edge[edge_index][0] = i;
                edge[edge_index][1] = j;
                point[i].push_back(edge_index);
                point[j].push_back(edge_index);
                edge_index++;
            }
        }
    }
    M = edge_index;
    cout << "关联矩阵：" << endl << "   ";
    for (int i = 0; i < num_edge; i++) {
        cout << 'E' << i + 1 << ' ';
    }
    putchar('\n');
    int m = 1;
    for (const auto& row : b) {
        cout << 'V' << m << ' ';
        m++;
        for (int val : row) {
            cout << val << "  ";
        }
        cout << endl;
    }
    Mfg = b;
    Mfg.erase(Mfg.begin());
    for (auto& i : Mfg) {
        for (int j : i) {
            cout << j << " ";
        }
        putchar('\n');
    }
    N = num - 1;
    c.resize(N);
    for (auto& t : c) {
        t.resize(N);
    }
    IndexOfOne.resize(N);
    spanning_tree(0, 0);
    cout << "生成方案的数量(DFS):" << sum << endl;
    cout << "生成方案的数量(拉普拉斯矩阵):" << Laplacian(a) << endl;
    vector<vector<int>> tree(num, vector<int>(num));
    {
        int _3 = 1;
        for (auto& temp : IndexOfEvery) {
            cout << "方案" << _3++ << endl;
            tree = ConvertToAdjacencyMatrix(temp, b);
            for (auto& _1 : tree) {
                for (int _2 : _1) {
                    cout << _2 << "  ";
                }
                putchar('\n');
            }
            putchar('\n');
        }
    }
    vector<int> chord;//代表弦
    IndexOfOne = IndexOfEvery[sum - 1];//树枝
    tree.clear();
    //找出弦
    int last = -1;
    for (int i = 0; i < N; i++) {
        if (IndexOfOne[i] - last != 1) {
            for (int j = last + 1; j < IndexOfOne[i]; j++) {
                chord.push_back(j);
            }
        }
        last = IndexOfOne[i];
    }
    putchar('\n');
    for (auto& vec : point) {
        for (auto it = vec.begin(); it != vec.end(); ) {
            if (judeg(*it, chord)) {
                it = vec.erase(it); // erase 返回指向下一个元素的迭代器
            }
            else {
                ++it;
            }
        }
    }
    re_edge.resize(num - 1, -1);
    vector<vector<int>> Cycle;//基本回路
    cout << "基本回路空间：{Φ";
    for (int i : chord) {
        cycle(edge[i][0], edge[i][1], -1, 0, edge);
        vector<int> temp;
        putchar(',');
        for (int& t : re_edge) {
            if (t != -1) {
                temp.push_back(t);
                cout << 'E' << t + 1;
                t = -1;
            }
        }
        cout << 'E' << i + 1;
        temp.push_back(i);
        Cycle.push_back(temp);
    }
    cout << "}" << endl;
    vector<vector<int>> MoreCycle;//回路空间
    {
        int _1 = Cycle.size();
        for (int i = 0; i < _1; i++) {
            MoreCycle.push_back(Cycle[i]);
            for (int j = i + 1; j < _1; j++) {
                vector<int>temp = Xor(MoreCycle[MoreCycle.size() - 1], Cycle[j]);
                MoreCycle.push_back(temp);
            }
        }
    }
    set<vector<int>> moreCycle(MoreCycle.begin(), MoreCycle.end());//回路空间
    cout << "环路空间：{Φ";
    for (auto& i : moreCycle) {
        putchar(',');
        for (int j : i) {
            cout << 'E' << j + 1;
        }
    }
    cout << "}" << endl;
    pointset1.resize(M, -1);
    pointset2.resize(M, -1);
    vector<vector<int>> Cut;//基本割集
    for (int i : IndexOfOne) {
        vector<int> _1;
        _1.push_back(i);
        ConnectedComponent(i, edge);
        for (int j : chord) {
            if (connected(edge[j][0], edge[j][1]))
                _1.push_back(j);
        }
        Cut.push_back(_1);
    }
    cout << "基本割集：{";
    for (auto& i : Cut) {
        cout << "{E" << i[0] + 1;
        for (int j = 1; j < i.size(); j++) {
            cout << ",E" << i[j] + 1;
        }
        cout << "} ";
    }
    cout << "}\n";
    vector<vector<int>> MoreCut;//割集空间
    {
        int _1 = Cut.size();
        for (int i = 0; i < _1; i++) {
            MoreCut.push_back(Cut[i]);
            for (int j = i + 1; j < _1; j++) {
                vector<int>temp = Xor(MoreCut[MoreCut.size() - 1], Cut[j]);
                MoreCut.push_back(temp);
            }
        }
    }
    set<vector<int>> moreCut(MoreCut.begin(), MoreCut.end());//割集空间
    cout << "割集空间：{";
    for (auto& i : moreCut) {
        cout << "{E" << i[0] + 1;
        for (int j = 1; j < i.size(); j++) {
            cout << ",E" << i[j] + 1;
        }
        cout << "} ";
    }
    cout << "}\n";
}




/*int size;
    cout << "请输入矩阵大小" << endl;
    if (cin >> size) { ; }
    else { return 0; }

    vector<vector<int>> adjMatrix;
    cout << "请输入矩阵" << endl;
    cinMatrix(size, adjMatrix);

    vector<vector<int>> corMatrix = adjToCor(adjMatrix);
    coutCorMatrix(corMatrix);


    cout << "\n一共有" << treeNum(adjMatrix) << "种方案" << endl;

    vector<vector<int>> tree_corMatrix;
    vector<vector<int>> tree_adjMatrix;
    vector<unsigned int> column;

    tree(corMatrix, tree_adjMatrix, tree_corMatrix, column);

    cout << "生成树的";
    coutCorMatrix(tree_corMatrix);

    cout << "基本回路系统为：" << endl;
    vector<vector<int>> circle = loop(tree_adjMatrix, tree_corMatrix, column);
    for (int i = 0; i < circle.size(); i++) {
        for (int j = 0; j < circle[i].size(); j++) {
            cout << "e" << circle[i][j];
            if (j == circle[0].size() - 1 && i != circle.size() - 1) cout << ", ";
        }
    }*/

void coutCorMatrix(vector<vector<int>> matrix) {
    cout << "关联矩阵为：" << endl << "\t";
    for (int i = 0; i < matrix.size(); i++) {
        cout << "e" << i << "\t";
    }
    cout << endl;
    for (int i = 0; i < matrix[0].size(); i++) {
        cout << "v" << i << "\t";
        for (auto& j : matrix) {
            cout << j[i] << "\t";
        }
        cout << endl;
    }
}
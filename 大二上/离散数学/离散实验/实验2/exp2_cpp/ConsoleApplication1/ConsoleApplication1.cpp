#include<iostream>
#include<vector>
#include<queue>

using namespace std;

//相邻矩阵：adjMatrix
//关联矩阵：corMatrix

//生成关联矩阵
vector<vector<int>> adjToCor(vector<vector<int>> adjMatrix) {
	vector<vector<int>> corMatrix;
	for (int i = 0; i < adjMatrix.size(); i++) {
		for (int j = 0; j < adjMatrix.size(); j++) {
			if (adjMatrix[i][j] > 0) {
				for (int k = 0; k < adjMatrix[i][j]; k++) {
					vector<int> line;
					line.assign(adjMatrix.size(), 0);
					line[i] = 1;
					line[j] = 1;
					corMatrix.push_back(line);
					adjMatrix[i][j]--;
					adjMatrix[j][i]--;
				}
			}
		}
	}
	return corMatrix;
}

//输入矩阵
void cinMatrix(int size, vector<vector<int>>& corMatrix) {
	int t;
	for (int i = 0; i < size; i++) {
		vector<int> temp;
		for (int j = 0; j < size; j++) {
			cin >> t;
			temp.push_back(t);
		}
		corMatrix.push_back(temp);
	}
}

//输出相邻矩阵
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

//使用递归算法计算行列式的值
int valueOfMatrix(int n, vector<vector<int> >a)
{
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

//传入的参数为行列式的阶数和行列式数组，返回值为矩阵的秩
int rankOfDeterminant(int n, vector<vector<int> > matrix)
{
	// 求二进制矩阵的秩，即消元，最后看斜对角线上有几个1
	int row = 0;
	for (int col = 0; col < n && row < n; col++, row++)  // 从每一列开始，将每一列消到只有 1 个 1 或者全 0
	{
		int i = 0;
		for (i = row; i < n; ++i)  // 寻找这一列第一个非 0 的行
		{
			if (matrix[i][col] != 0)
				break;
		}
		if (n == i)
			--row;
		else
		{
			swap(matrix[row], matrix[i]);
			for (int k = i + 1; k < n; k++)
			{
				if (0 != matrix[k][col])
				{
					for (int j = col; j < n; j++)
					{
						matrix[k][j] ^= matrix[row][j];// 用第 r 行的 1 消除这一列上其余全部行的 1
					}
				}
			}
		}
	}
	return row;
}

//得到代数余子矩阵，i和j是对应展开数的行和列
vector<vector<int>> getMinorMatrix(vector<vector<int>> adjMatrix, int i, int j) {
	int n = adjMatrix.size();
	vector<vector<int>> minor(n - 1);
	for (int k = 0; k < n - 1; k++) {
		for (int r = 0; r < n - 1; r++) {
			minor[k].push_back(adjMatrix[k < i ? k : k + 1][r < j ? r : r + 1]);
		}
	}
	return minor;
}

//计算行列式的值
int Det(vector<vector<int>> det) {
	int ans = 0;
	int n = det.size(), m = det[0].size();//n为det的行，m为det的列；
	if (n != m) {
		exit(1);
	}
	if (det.size() == 1)
		return det[0][0];

	for (int i = 0; i < m; i++) {
		ans += det[0][i] * pow(-1, i) * Det(getMinorMatrix(det, 0, i));
	}
	return ans;
}

//得到生成树的数量
int treeNum(vector<vector<int>> adjMatrix) {
	vector<vector<int>> m;
	for (int i = 1; i < adjMatrix.size(); i++) {
		vector<int> t;
		for (int j = 1; j < adjMatrix.size(); j++) {
			if (i == j) {
				int sum = 0;
				for (int k : adjMatrix[j]) {
					sum += k;
				}
				t.push_back(sum);
			}
			else {
				t.push_back(-adjMatrix[i][j]);
			}
		}
		m.push_back(t);
	}
	return Det(m);
}

//得到树
void tree(vector<vector<int>> l, vector<vector<int>>& xianglin, vector<vector<int>>& guanlian, vector<unsigned int>& bian) {
	for (int i = 1; i < 1 << l.size(); i++) {
		bian.clear();
		int n = 0;
		unsigned int x = i, place = 0;
		while (x) {
			if (x & 0x1) {
				bian.push_back(place);
				n++;
			}
			x >>= 1;
			place++;
		}
		if (n == l[0].size() - 1) {
			//去除第一行判断矩阵是否满秩
			vector<vector<int>> matrix;
			for (auto j : bian) {
				vector<int> t;
				for (int k = 1; k < l[j].size(); k++) {
					t.push_back(l[j][k]);
				}
				matrix.push_back(t);
			}
			if (Det(matrix) != 0) break;
		}
	}
	//计算关联矩阵
	for (auto x : bian) {
		guanlian.push_back(l[x]);
	}
	for (int i = 0; i < l[0].size(); i++) {
		vector<int> t;
		t.assign(l[0].size(), 0);
		xianglin.push_back(t);
	}
	//计算相邻矩阵
	for (auto i : guanlian) {
		vector<int> e;
		for (int j = 0; j < i.size(); j++) {
			if (i[j] == 1) e.push_back(j);
			if (e.size() == 2) break;
		}
		xianglin[e[0]][e[1]] = 1;
		xianglin[e[1]][e[0]] = 1;
	}
}

struct Node {
	Node* parent;	//父节点
	int num;		//该节点的编号
};

//运用广度有限搜索遍历树，得到两点间路径（走树枝）
vector<unsigned int> bfs_loop(const vector<vector<int>>& tree, int start, int end) {
	vector<bool> visited;
	visited.assign(tree.size(), false);
	visited[start] = true;
	vector<Node> points;
	for (int i = 0; i < tree.size(); i++) {
		Node t{ nullptr, i };
		points.push_back(t);
	}
	queue<int> q;
	q.push(start);
	while (!q.empty()) {
		int now = q.front();
		q.pop();
		for (int i = 0; i < tree.size(); i++) {
			if (tree[now][i] == 1 && !visited[i]) {
				points[i].parent = &points[now];
				q.push(i);
				visited[i] = true;
			}
		}
		if (now == end) break;
	}
	vector<unsigned int> road;
	//回溯
	road.push_back(end);
	while (points[end].parent) {
		//cout << points[end].parent->num;
		end = points[end].parent->num;
		road.insert(road.begin(), end);

	}
	return road;
}

typedef struct node
{
	int after;
	int before;
	bool visited;

};

typedef struct edge {
	string b;
	int a[2];
	int num;
};
vector<edge> edges;
typedef struct closedge
{
	int adjvex;     //最小边在集合U（最小边在当前子树顶点集合中的那个顶点的下标）
	int lowcost;    //最小边上的权值
};

// 深度优先搜索找回路的核心函数
void dfs(int vertex, vector<node>& nodes, const vector<vector<int>>& adjMatrix, vector<int>& path, int& flag) {
	if (flag = 0) return;
	nodes[vertex].visited = true;
	// 遍历当前顶点的所有邻接顶点
	for (int i = 0; i < adjMatrix[vertex].size(); ++i) {
		if (adjMatrix[vertex][i] == 1) {
			if (!nodes[i].visited) {
				nodes[vertex].after = i;
				nodes[i].before = vertex;
				dfs(i, nodes, adjMatrix, path, flag);
			}
			else if (i != nodes[vertex].before) {
				int begin = i;
				int start = i;
				int end = vertex;
				nodes[vertex].after = i;
				nodes[i].before = vertex;
				// 发现回路，提取回路中的顶点
				path.push_back(i);
				while (start != end) {
					path.push_back(nodes[i].after);
					i = nodes[i].after;
					start = i;
				}
				path.push_back(begin);
				flag = 0; break;
			}
		}
	}
}



// 查找邻接矩阵表示的图中的所有回路
void findhuilu(const vector<vector<int>>& adjMatrix, vector<vector<edge>>& cycles) {
	int n = adjMatrix.size();
	int flag = 1;
	vector<bool> visited(n, false);
	vector<int> path;
	vector<node> nodes(n);
	vector<edge> cycle;
	for (int i = 0; i < n; ++i) {
		nodes[i].visited = false;
	}

	// 从每个未访问的顶点开始进行深度优先搜索
	for (int i = 0; i < n; ++i) {
		if (!nodes[i].visited) {
			dfs(i, nodes, adjMatrix, path, flag);
			if (flag == 0) break;
		}
	}
	for (int i = 0; i < path.size() - 1; i++)
	{
		int h;
		edge temp;
		temp.a[0] = path[i];
		temp.a[1] = path[i + 1];
		for (int j = 0; j < edges.size(); j++)
		{
			if ((temp.a[0] == edges[j].a[0]) && (temp.a[1] == edges[j].a[1]) || (temp.a[0] == edges[j].a[1]) && (temp.a[1] == edges[j].a[0]))
				cycle.push_back(edges[j]);
		}
	}
	cycles.push_back(cycle);
}


vector<vector<edge>>huilu(vector<vector<int>> a, vector<vector<int>> b, int n)
{
	vector<vector<edge>>cycles;
	vector<vector<int>> temp(n, vector<int>(n, 0));
	cout << endl;
	for (int i = 0; i < n; i++) {
		for (int j = 0; j < n; j++)
		{
			temp[i][j] = a[i][j] - b[i][j];
		}
	}
	for (int i = 0; i < n; i++) {
		for (int j = i + 1; j < n; j++)
		{
			if (temp[i][j] > 0) {
				b[i][j] = b[j][i] = 1;
				findhuilu(b, cycles);
				b[i][j] = b[j][i] = 0;

			}
		}
	}
	return cycles;
}




//得到基本回路系统
vector<vector<int>> loop(const vector<vector<int>>& xianglin, vector<vector<int>> guanlian, vector<unsigned int> bian) {
	vector<unsigned int> xian;
	for (int i = 0; i < guanlian.size(); i++) {
		if (!count(bian.begin(), bian.end(), i)) {
			xian.push_back(i);
		}
	}
	vector<vector<unsigned int>> points;
	for (auto x : xian) {
		vector<unsigned int> e;
		for (int i = 0; i < guanlian[0].size(); i++) {
			if (guanlian[x][i] == 1) {
				e.push_back(i);
			}
		}
		vector<unsigned int> t = bfs_loop(xianglin, e[0], e[1]);
		t.push_back(e[0]);
		points.push_back(t);
	}
	vector<vector<int>> result;
	for (auto x : points) {
		int n = 1;
		vector<int> t;
		while (n < x.size()) {
			vector<int> m;
			m.assign(guanlian[0].size(), 0);
			m[x[n - 1]] = 1;
			m[x[n]] = 1;
			for (int i = 0; i < guanlian.size(); i++) {
				if (guanlian[i] == m) {
					t.push_back(i);
					break;
				}
			}
			n++;
		}
		result.push_back(t);
	}
	return result;
}

vector<vector<int>> Xor(const vector<vector<int>>& circles) {
	vector<unsigned int> selected;
	vector<vector<int>> result;
	for (int i = 1; i < 1 << circles.size(); i++) {
		selected.clear();
		unsigned int x = i, place = 0;
		while (x) {
			if (x & 0x1) {
				selected.push_back(place);
			}
			x >>= 1;
			place++;
		}
		vector<int> t(circles[selected[0]].begin(), circles[selected[0]].end());
		selected.erase(selected.begin());
		for (auto e : selected) {
			for (auto each : circles[e]) {
				if (count(t.begin(), t.end(), each)) {
					for (auto it = t.begin(); it != t.end();) {
						if (*it == each) {
							it = t.erase(it);
						}
						else {
							it++;
						}
					}
				}
				else {
					t.push_back(each);
				}
			}
		}
		result.push_back(t);
	}
	return result;
}

bool liantong(vector<vector<int>> matrix) {
	vector<bool> visited;
	visited.assign(matrix.size(), false);
	visited[0] = true;
	queue<int> q;
	q.push(0);
	while (!q.empty()) {
		int now = q.front();
		q.pop();
		for (int i = 0; i < matrix.size(); i++) {
			if (matrix[now][i] == 1 && !visited[i]) {
				q.push(i);
				visited[i] = true;
			}
		}
	}
	for (auto x : visited) {
		if (!x) return false;
	}
	return true;
}

vector<vector<int>> geji(vector<vector<int>> xianglin, vector<vector<int>> guanlian, vector<unsigned int> bian) {
	vector<unsigned int> xian;
	for (int i = 0; i < guanlian.size(); i++) {
		if (!count(bian.begin(), bian.end(), i)) {
			xian.push_back(i);
		}
	}
	vector<vector<int>> result;
	for (auto x : bian) {
		vector<vector<int>> t(xianglin.begin(), xianglin.end());
		vector<int> e;
		for (int i = 0; i < guanlian[0].size(); i++) {
			if (guanlian[x][i] == 1) {
				e.push_back(i);
			}
		}
		t[e[0]][e[1]] = 0;
		t[e[1]][e[0]] = 0;
		vector<int> edge;
		edge.push_back(x);
		for (auto y : xian) {
			// 添加一条弦
			e.clear();
			for (int i = 0; i < guanlian[0].size(); i++) {
				if (guanlian[y][i] == 1) {
					e.push_back(i);
				}
			}
			t[e[0]][e[1]] = 1;
			t[e[1]][e[0]] = 1;
			if (liantong(t)) {
				edge.push_back(y);
				t[e[0]][e[1]] = 0;
				t[e[1]][e[0]] = 0;
			}
		}
		result.push_back(edge);
	}
	return result;
}

int main() {
	int n, t;
	cout << "请输入点的个数:" << endl;
	cin >> n;
	cout << "请输入矩阵" << endl;
	vector<vector<int>> m;
	for (int i = 0; i < n; i++) {
		vector<int> temp;
		for (int j = 0; j < n; j++) {
			cin >> t;
			temp.push_back(t);
		}
		m.push_back(temp);
	}

	vector<vector<int>> g = adjToCor(m);
	cout << "\n关联矩阵为：" << endl << "\t";
	for (int i = 0; i < g.size(); i++) {
		cout << "e" << i << "\t";
	}
	cout << endl;

	for (int i = 0; i < g[0].size(); i++) {
		cout << "v" << i << "\t";
		for (auto& j : g) {
			cout << j[i] << "\t";
		}
		cout << endl;
	}

	cout << "\n共有" << treeNum(m) << "颗树" << endl;

	vector<vector<int>> xianglin, guanlian;
	vector<unsigned int> bian;
	tree(g, xianglin, guanlian, bian);
	cout << "\n生成树的相邻矩阵为：" << endl << "\t";
	for (int i = 0; i < xianglin.size(); i++) {
		cout << "v" << i << "\t";
	}
	cout << endl;
	for (int i = 0; i < xianglin[0].size(); i++) {
		cout << "v" << i << "\t";
		for (auto& j : xianglin) {
			cout << j[i] << "\t";
		}
		cout << endl;
	}
	cout << "\n生成树关联矩阵为：" << endl << "\t";
	for (auto x : bian) {
		cout << "e" << x << "\t";
	}
	cout << endl;
	for (int i = 0; i < guanlian[0].size(); i++) {
		cout << "v" << i << "\t";
		for (auto& j : guanlian) {
			cout << j[i] << "\t";
		}
		cout << endl;
	}
	
	
	cout << "\n基本回路系统为：" << endl << "{ ";
	vector<vector<int>> circle = loop(xianglin, g, bian);
	for (int i = 0; i < circle.size(); i++) {
		for (int j = 0; j < circle[i].size(); j++) {
			cout << "e" << circle[i][j];
			if (j == circle[0].size() - 1 && i != circle.size() - 1) cout << ", ";
		}
	}
	cout << " }" << endl;


	cout << "基本回路系统：";
	vector<vector<edge>> huicycles = huilu(m, guanlian, n);
	cout << "{ ";
	for (const auto& cycle : huicycles) {
		cout << "{";
		for (int i = 0; i < cycle.size(); ++i) {
			cout << cycle[i].b;
			if (i < cycle.size() - 1) {
				cout << ", ";
			}
		}
		cout << "}";
	}
	cout << " }" << endl;


	vector<vector<int>> huanlu = Xor(circle);
	cout << "\n环路空间为：" << endl << "{ Φ ,";
	for (int i = 0; i < huanlu.size(); i++) {
		for (int j = 0; j < huanlu[0].size(); j++) {
			cout << "e" << huanlu[i][j];
			if (j == huanlu[0].size() - 1 && i != huanlu.size() - 1) cout << ", ";
		}
	}
	cout << " }" << endl;

	cout << "\n基本割集系统为：" << endl << "{ ";
	vector<vector<int>> gj = geji(xianglin, g, bian);
	for (int i = 0; i < gj.size(); i++) {
		cout << "{ ";
		for (int j = 0; j < gj[i].size(); j++) {
			if (j == gj[i].size() - 1) {
				cout << "e" << gj[i][j] << " } ";
				if (i != gj.size() - 1) cout << ",";
			}
			else {
				cout << "e" << gj[i][j] << ",";
			}
		}
	}
	cout << " }" << endl;

	cout << "\n断集空间为：" << endl << "{ Φ ,";
	vector<vector<int>> dj = Xor(gj);
	for (int i = 0; i < dj.size(); i++) {
		cout << "{ ";
		for (int j = 0; j < dj[i].size(); j++) {
			if (j == dj[i].size() - 1) {
				cout << "e" << dj[i][j] << " } ";
				if (i != dj.size() - 1) cout << ",";
			}
			else {
				cout << "e" << dj[i][j] << ",";
			}
		}
	}
	cout << " }" << endl;

	return 0;
}

/*
5
0 1 1 0 1
1 0 1 0 1
1 1 0 1 0
0 0 1 0 1
1 1 0 1 0

4
0 1 1 1
1 0 0 1
1 0 0 1
1 1 1 0


*/
import numpy as np
import copy
import itertools


# 关联矩阵
def Incidence_matrix(l: list) -> list:
    ll = copy.deepcopy(l)
    m = []
    for i in range(len(l)):
        for j in range(len(l)):
            if ll[i][j] > 0:
                for k in range(ll[i][j]):
                    t = [0] * len(l)
                    t[i], t[j] = 1, 1
                    m.append(t)
                    ll[i][j] -= 1
                    ll[j][i] -= 1
    return m


# 生成树
def tree(l: list) -> tuple:
    x = list(itertools.combinations(range(len(l)), len(l[0]) - 1))
    side = []
    for each in x:
        matrix = [l[i][1:] for i in each]
        if np.linalg.det(matrix) != 0:
            side = each
            break
    adj_tree = [[0] * len(l[0]) for _ in range(len(l[0]))]
    inc_tree = [l[i] for i in side]
    for i in inc_tree:
        e = [j for j in range(len(i)) if i[j] == 1]
        adj_tree[e[0]][e[1]], adj_tree[e[1]][e[0]] = 1, 1
    return adj_tree, inc_tree, side


# 计算生成树的个数
def tree_number(l: list) -> int:
    m = []
    for i in range(1, len(l)):
        t = []
        for j in range(1, len(l)):
            if i == j:
                t.append(sum(l[i]))
            else:
                t.append(-l[i][j])
        m.append(t)
    return int(round(np.linalg.det(np.array(m)), 0))


# 定义节点类
class Node:
    def __init__(self, value, pre=None):
        self.pre = pre
        self.value = value
        self.succ = []


# 广度优先搜索
def BFS_loop(adj_tree: list, start: int, end: int):
    nodes = [Node(i) for i in range(len(adj_tree))]
    visited = [False] * len(adj_tree)
    visited[start] = True
    queue = [start]
    # BFS搜索
    while queue:
        now = queue.pop(0)
        if now == end:
            break
        for i in range(len(adj_tree)):
            if adj_tree[now][i] == 1 and visited[i] == False:
                nodes[now].succ.append(nodes[i])
                queue.append(i)
                visited[i] = True
    # 为所有后继节点的pre赋值，方便找到父节点
    for node in nodes:
        for i in node.succ:
            i.pre = node
    path = [end]
    # 从终点向回找，找到根节点结束
    while nodes[end].pre:
        end = nodes[end].pre.value
        path.insert(0, end)
    return path


# 基本回路系统
def Basic_loop_system(adj_tree: list, inc: list, side: list):
    chord = list(set(range(len(inc))) - set(side))
    loop_point = []
    # 计算每条弦的回路中的点
    for each in chord:
        e = [i for i in range(len(inc[0])) if inc[each][i] == 1]
        path = BFS_loop(adj_tree, e[0], e[1])
        path.append(e[0])
        loop_point.append(path)
    loop_side = []
    # 根据回路中的点求出对应的边
    for each in loop_point:
        index = 1
        x = []
        while index < len(each):
            t = [0] * len(inc[0])
            t[each[index - 1]], t[each[index]] = 1, 1
            for i in range(len(inc)):
                if inc[i] == t:
                    x.append('e' + str(i) + ' ')
                    break
            index += 1
        loop_side.append(x)
    return loop_side


# 判断是否连通
def Connected(m: list) -> bool:
    visited = [False] * len(m)
    visited[0] = True
    queue = [0]
    # BFS搜索
    while queue:
        now = queue.pop(0)
        for i in range(len(m)):
            if m[now][i] == 1 and visited[i] == False:
                queue.append(i)
                visited[i] = True
    return all(visited)


# 基本割集系统
def Basic_cutset_system(adj_tree: list, side: list, inc: list):
    chord = list(set(range(len(inc))) - set(side))
    cutset_side = []

    for i in range(len(side)):
        adj_tree_copy = copy.deepcopy(adj_tree)
        # 删除树枝
        e = [_ for _ in range(len(inc[0])) if inc[side[i]][_] == 1]
        adj_tree_copy[e[0]][e[1]], adj_tree_copy[e[1]][e[0]] = 0, 0
        x = ['e' + str(side[i])]
        for each in chord:
            # 加上一条弦
            e = [_ for _ in range(len(inc[0])) if inc[each][_] == 1]
            adj_tree_copy[e[0]][e[1]], adj_tree_copy[e[1]][e[0]] = 1, 1
            if Connected(adj_tree_copy):
                # 如果连通则去除该弦，并加入割集
                x.append('e' + str(each))
                e = [_ for _ in range(len(inc[0])) if inc[each][_] == 1]
                adj_tree_copy[e[0]][e[1]], adj_tree_copy[e[1]][e[0]] = 0, 0
        cutset_side.append(x)
    return cutset_side


# 环路空间和断集空间
def space(side: list):
    rep = copy.deepcopy(side)
    for i in range(2, len(side) + 1):
        x = itertools.combinations(range(len(side)), i)
        for e in x:
            t = copy.deepcopy(side[e[0]])
            for j in e[1:]:
                for each in side[j]:
                    if each in t:
                        t.remove(each)
                    else:
                        t.append(each)
            if t not in rep:
                rep.append(t)
    return rep




#主函数
while True:
    print("请输入相邻矩阵：（输入‘0’退出）")
    adj = []
    cin = input()

    if cin == "0":
        break

    while cin:
        adj.append(list(map(int, cin.split())))
        cin = input()

    inc = Incidence_matrix(adj)
    adj_tree, inc_tree, side = tree(inc)

    print("生成树的关联矩阵：")
    print("   ", end="")
    for i in side:
        print('e' + str(i), end=" ")
    print()
    for i in range(len(inc_tree[0])):
        print("v" + str(i), end="  ")
        for j in range(len(inc_tree)):
            print(inc_tree[j][i], end="  ")
        print()

    tree_num = tree_number(adj)
    print(f"\n有 {tree_num} 种实现方案\n")

    loop_side = Basic_loop_system(adj_tree, inc, side)
    print("基本回路系统：")
    print("{ ", end="")
    for i in range(len(loop_side)):
        if i != len(loop_side) - 1:
            print(''.join(loop_side[i]), end=", ")
        else:
            print(''.join(loop_side[i]), end="")
    print("}")

    beltway = space(loop_side)
    print("环路空间：")
    print("{ Φ, ", end="")
    for i in range(len(beltway)):
        if i != len(beltway) - 1:
            print(''.join(beltway[i]), end=", ")
        else:
            print(''.join(beltway[i]), end="")
    print("}")

    print()

    cutset_side = Basic_cutset_system(adj_tree, side, inc)
    print("基本割集系统：")
    print("{ ", end="")
    for i in range(len(cutset_side)):
        print("{ ", end="")
        if i != len(cutset_side) - 1:
            print(','.join(cutset_side[i]), end=" }, ")
        else:
            print(','.join(cutset_side[i]), end=" }")
    print(" }")

    breakset = space(cutset_side)
    print("断集空间：")
    print("{ Φ, ", end="")
    for i in range(len(breakset)):
        print("{ ", end="")
        if i != len(breakset) - 1:
            print(','.join(breakset[i]), end=" }, ")
        else:
            print(','.join(breakset[i]), end=" }")
    print(" }")

    print()

'''
测试数据：
0 1 1 1
1 0 0 1
1 0 0 1
1 1 1 0

0 1 1 0 1
1 0 1 0 1
1 1 0 1 0
0 0 1 0 1
1 1 0 1 0

0 2 1 0
2 0 1 1
1 1 0 0
0 1 0 0


教师测试数据：
0 1 1 0 1
1 0 1 0 1
1 1 0 1 0
0 0 1 0 1
1 1 0 1 0

0 1 1 0 0 0
1 0 1 0 0 0
1 1 0 1 0 0
0 0 1 0 1 1
0 0 0 1 0 1
0 0 0 1 1 0
'''


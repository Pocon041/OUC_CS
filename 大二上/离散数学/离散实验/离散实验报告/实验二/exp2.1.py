import numpy as np
import copy
import itertools

# 将邻接矩阵转化为关联矩阵
def Incidence_matrix(l: list)  -> list:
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
def tree(l: list) -> tuple:         #传入的是关联矩阵
    x = list(itertools.combinations(range(len(l)), len(l[0]) - 1)) # 排列组合（行数-1）
    side = []
    for each in x:
        matrix = [l[i][1:] for i in each]   # 拉普拉斯矩阵
        if np.linalg.det(matrix) != 0:
            side = each
            break
    adj_tree = [[0] * len(l[0]) for _ in range(len(l[0]))] # 初始化邻接矩阵
    inc_tree = [l[i] for i in side]         # 将拉普拉斯矩阵作为树的邻接矩阵，side为生成树的树枝
    for i in inc_tree:                      # 遍历inc_tree的每一列
        e = [j for j in range(len(i)) if i[j] == 1]     # e是一个列表，找出该边的两个端点
        adj_tree[e[0]][e[1]], adj_tree[e[1]][e[0]] = 1, 1       #对两个断点进行连边
    return adj_tree, inc_tree, side


# 利用矩阵树定理计算生成树的个数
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
    def __init__ (self, value, pre=None):
        self.pre = pre          # 前驱节点
        self.value = value      # 节点的编号
        self.succ = []          # 后继节点


# 广度优先搜索
def BFS_loop(adj_tree: list, start: int, end: int):
    nodes = [Node(i) for i in range(len(adj_tree))]         # 初始化节点列表
    visited = [False] * len(adj_tree)       # 记录该节点是否被访问过
    visited[start] = True       # 起点记录为已访问
    queue = [start]             # 加入起点，表示从这个节点开始进行遍历
    # BFS搜索
    while queue:
        now = queue.pop(0)          # 队列中头节点出列，赋值给now
        if now == end:
            break               # 退出条件，当前节点是终点
        for i in range(len(adj_tree)):
            if adj_tree[now][i] == 1 and visited[i] == False:
                nodes[now].succ.append(nodes[i])            # 设置相邻节点的前驱节点为now
                queue.append(i)                             # 将相邻节点加入队列中
                visited[i] = True                           # 相邻节点标记为已访问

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
    chord = list(set(range(len(inc))) - set(side))          # 不在邻接矩阵中的边
    loop_point = []                                         # 储存所有回路
    for each in chord:
        e = [i for i in range(len(inc[0])) if inc[each][i] == 1]            # 找到弦的两个端点
        path = BFS_loop(adj_tree, e[0], e[1])                               # 构建两端点间路径（走树枝）
        path.append(e[0])                                                   # 加入起始点，构成回路
        loop_point.append(path)                                             # 将回路储存
    loop_side = []                                                          # 成员为列表的列表，用于储存所有基本回路
    # 根据回路中的点求出对应的边
    for each in loop_point:
        index = 1
        x = []
        while index < len(each):
            t = [0] * len(inc[0])
            t[each[index - 1]], t[each[index]] = 1, 1                       # 边即为第index个点和第index-1个点连成的边
            for i in range(len(inc)):
                if inc[i] == t:                                             # 在原矩阵匹配边
                    x.append('e' + str(i) + ' ')
                    break
            index += 1
        loop_side.append(x)
    return loop_side                                                        # 返回所有基本回路，每个基本回路为一组边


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
    chord = list(set(range(len(inc))) - set(side))                          # 得到弦
    cutset_side = []                                                        # 存储所有割集

    for i in range(len(side)):                                              # 遍历所有树枝
        adj_tree_copy = copy.deepcopy(adj_tree)                             # 备份，防止原数据被篡改

        # 删除树枝
        e = [_ for _ in range(len(inc[0]))  if inc[side[i]][_] == 1]        # 遍历所有树枝
        adj_tree_copy[e[0]][e[1]], adj_tree_copy[e[1]][e[0]] = 0, 0         # 删除树枝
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

    # 获取生成树的关联矩阵
    inc = Incidence_matrix(adj)
    adj_tree, inc_tree, side = tree(inc)

    # 输出生成树的关联矩阵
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

    # 计算生成树的个数
    tree_num = tree_number(adj)
    print(f"\n有 {tree_num} 种实现方案\n")

    # 获取基本回路系统
    loop_side = Basic_loop_system(adj_tree, inc, side)
    print("基本回路系统（按边数分类）：")
    loop_dict = {}
    for loop in loop_side:
        loop_len = len(loop)  # 回路中的边数
        if loop_len not in loop_dict:
            loop_dict[loop_len] = []
        loop_dict[loop_len].append(''.join(loop))

    for length in sorted(loop_dict.keys()):
        print(f"边数 {length}: {{", end=" ")
        print(", ".join(loop_dict[length]), end=" ")
        print("}")

    # 获取环路空间
    beltway = space(loop_side)
    print("环路空间（按边数分类）：")
    print("没有边：{ Ø }")
    beltway_dict = {}
    for belt in beltway:
        belt_len = len(belt)  # 环路空间中每个元素的边数
        if belt_len not in beltway_dict:
            beltway_dict[belt_len] = []
        beltway_dict[belt_len].append(''.join(belt))

    for length in sorted(beltway_dict.keys()):
        print(f"边数 {length}: {{", end=" ")
        print(", ".join(beltway_dict[length]), end=" ")
        print("}")

    print()

    # 获取基本割集系统
    cutset_side = Basic_cutset_system(adj_tree, side, inc)
    print("基本割集系统（按边数分类）：")
    cutset_dict = {}
    for cutset in cutset_side:
        cutset_len = len(cutset)  # 割集中的边数
        if cutset_len not in cutset_dict:
            cutset_dict[cutset_len] = []
        cutset_dict[cutset_len].append("{ " + ','.join(cutset) + " }")

    for length in sorted(cutset_dict.keys()):
        print(f"边数 {length}: {{", end=" ")
        print(", ".join(cutset_dict[length]), end=" ")
        print("}")

    # 获取断集空间
    breakset = space(cutset_side)
    print("断集空间（按边数分类）：")
    print("边数 0: { Ø }")
    breakset_dict = {}
    for breakset_item in breakset:
        breakset_len = len(breakset_item)  # 断集空间中每个元素的边数
        if breakset_len not in breakset_dict:
            breakset_dict[breakset_len] = []
        breakset_dict[breakset_len].append("{ " + ','.join(breakset_item) + " }")

    for length in sorted(breakset_dict.keys()):
        print(f"边数 {length}: {{", end=" ")
        print(", ".join(breakset_dict[length]), end=" ")
        print("}")

    print()

'''
/*

0 1 1 0 1
1 0 1 0 1
1 1 0 1 0
0 0 1 0 1
1 1 0 1 0


0 1 1 1
1 0 0 1
1 0 0 1
1 1 1 0
*/
'''

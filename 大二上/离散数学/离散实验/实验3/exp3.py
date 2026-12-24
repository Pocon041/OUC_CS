import heapq
import copy

def dfs(u, n, m, grid, edgest, pointst, ans, setsize):
    if u > m:
        path = []
        for i in range(m):
            if edgest[i]:
                path.append(i)
        setsize.append(len(path))
        ans.append(path)
        return
    temp = 0
    edge = [0, 0]
    for i in range(n):
        if grid[i][u] and not pointst[i]:
            temp += 1
            if temp == 1:
                edge[0] = i
            else:
                edge[1] = i

    if temp == 2:
        edgest[u] = True
        pointst[edge[0]] = True
        pointst[edge[1]] = True
        dfs(u + 1, n, m, grid, edgest, pointst, ans, setsize)
        edgest[u] = False
        pointst[edge[0]] = False
        pointst[edge[1]] = False
        dfs(u + 1, n, m, grid, edgest, pointst, ans, setsize)
    else:
        dfs(u + 1, n, m, grid, edgest, pointst, ans, setsize)


def path_dfs(x, graph, n, ans):
    for y in range(n):
        if graph[x][y] > 0:
            graph[x][y] -= 1
            graph[y][x] -= 1
            path_dfs(y, graph, n, ans)
    ans.append(x)
    return ans


def construct_path(precursor, start, end, path):
    path.clear()
    curr = end
    while curr != start:
        path.append(curr)
        curr = precursor[curr]
    path.append(start)
    path.reverse()


def dijkstra(start, distance, precursor, adjacency_matrix):
    INF = float('inf')
    n = len(adjacency_matrix)
    distance = [INF] * n
    distance[start] = 0

    pq = [(0, start)]
    heapq.heapify(pq)

    while pq:
        dist, curr_node = heapq.heappop(pq)

        if dist > distance[curr_node]:
            continue

        for i in range(n):
            if adjacency_matrix[curr_node][i] != INF:
                new_distance = dist + adjacency_matrix[curr_node][i]
                if new_distance < distance[i]:
                    distance[i] = new_distance
                    precursor[i] = curr_node
                    heapq.heappush(pq, (new_distance, i))
    return distance


def postman(n, m, grid):
    flag1, flag2, flag3 = False, False, False
    path = []
    for i in range(n):
        sum = 0
        for j in range(m):
            if grid[i][j]:
                sum += 1
        path.append(sum)

    odd = 0
    odd_num = []
    for i in range(n):
        if path[i] % 2 == 1:
            odd += 1
            odd_num.append(i)

    result = []
    graph = [[0] * 100 for _ in range(50)]
    ed = [[0] * 100 for _ in range(50)]
    for j in range(m):
        arr = []
        for i in range(n):
            if grid[i][j]:
                arr.append(i)
        L, r = arr[0], arr[1]
        graph[L][r] = 1
        graph[r][L] = 1
        ed[L][r] = j
        ed[r][L] = j

    if odd != 0:
        dfs_grid_st = [0] * 100
        for i in range(len(path)):
            dfs_grid_st[path[i]] = i
        odd_grid = [[0] * 100 for _ in range(100)]
        odd_path = [[[] for _ in range(odd)] for _ in range(odd)]

        INF = float('inf')
        adjacency_matrix = [[INF] * n for _ in range(n)]
        ans = []
        for j in range(m):
            arr = [i for i in range(n) if grid[i][j]]
            L, r = arr[0], arr[1]
            adjacency_matrix[L][r] = 1
            adjacency_matrix[r][L] = 1

        for i in range(n):
            adjacency_matrix[i][i] = 0

        for i in range(odd):
            start = odd_num[i]
            distance = []
            precursor = [-1] * n
            distance = list(dijkstra(start, distance, precursor, adjacency_matrix))
            for k in range(len(distance)):
                for z in range(odd):
                    if odd_num[z] == k:
                        odd_grid[i][z] = distance[k]

            for j in range(odd):
                if i == j:
                    odd_path[i][j].append(0)
                    continue
                path = []
                end = odd_num[j]
                construct_path(precursor, start, end, path)
                for k in range(len(path)):
                    x = path[k]
                    odd_path[i][j].append(x)

        ans_dfs = []
        set_size = []
        edgest = [False] * 100
        pointst = [False] * 100

        dfs_grid = [[0] * 1000 for _ in range(20)]
        ed_dfs = [[0] * 100 for _ in range(100)]

        for i in range(odd):
            for j in range(odd):
                ed_dfs[i][j] = -1

        idx = 0
        for p in range(odd):
            for z in range(p + 1, odd):
                if odd_grid[p][z]:
                    dfs_grid[p][idx] = 1
                    dfs_grid[z][idx] = 1
                    ed_dfs[p][z] = idx
                    ed_dfs[z][p] = idx
                    idx += 1

        dfs(0, odd, idx, dfs_grid, edgest, pointst, ans_dfs, set_size)
        length = len(ans_dfs)
        max_match = 0

        for i in range(length):
            if set_size[i] > max_match:
                max_match = i

        res_long = len(ans_dfs[max_match])
        mindfs = INF
        flagdfs = 0

        for k in range(length):
            if set_size[k] == res_long:
                sum_val = 0
                for i in range(res_long):
                    for edi in range(odd):
                        for edj in range(edi + 1, odd):
                            if ans_dfs[k][i] == ed_dfs[edi][edj]:
                                sum_val += len(odd_path[edi][edj]) - 1
                if sum_val < mindfs:
                    mindfs = sum_val
                    flagdfs = k

        final_ans = []
        for i in range(res_long):
            for edi in range(odd):
                for edj in range(edi + 1, odd):
                    if ans_dfs[flagdfs][i] == ed_dfs[edi][edj]:
                        final_ans.append(odd_path[edi][edj])
        for i in range(len(final_ans)):
            for j in range(len(final_ans[i]) - 1):
                Le, ri = final_ans[i][j], final_ans[i][j + 1]
                graph[Le][ri] += 1
                graph[ri][Le] += 1
    ans = []
    ans = path_dfs(0, graph, n, ans)
    need_len = len(ans)
    print("CPP解：", end="")
    for i in range(need_len - 1):
        print(f"e{ed[ans[i]][ans[i + 1]] + 1}", end=" ")
    print()

# dfs搜索从start点开始的所有路径
def search(visited, start, re):
    vi = copy.deepcopy(visited)
    vi[start] = True
    r = copy.deepcopy(re)
    r.append(start)
    flag = True
    for i in adj_points[start]:
        if not vi[i]:
            flag = False
            search(vi, i, r)
    if flag:
        result.append(r)



while True:
    print("# 请输入关联矩阵：（输入‘0’退出）")
    grid = [[0] * 1000 for _ in range(100)]
    cin = input()

    if cin == "0":
        break

    count = 0
    while cin:
        row = list(map(int, cin.split()))
        for i in range(len(row)):
            grid[count][i] = row[i]
        cin = input()
        count += 1

    n = count
    m = len(row)
    inc = [[0] * n for _ in range(m)]
    for i in range(n):
        for j in range(m):
            inc[j][i] = grid[i][j]

    ans = []
    set_size = []
    edgest = [False] * 100
    pointst = [False] * 100

    dfs(0, n, m, grid, edgest, pointst, ans, set_size)

    length = len(ans)
    max_match = 0
    for i in range(length):
        if set_size[i] > max_match:
            max_match = i

    res_long = len(ans[max_match])
    count = 1
    for k in range(length):
        if set_size[k] == res_long:
            if count:
                print("最大匹配：M = { ", end="")
                count = 0
            else:
                print("         M = { ", end="")
            for i in range(res_long):
                if i == res_long-1:
                    print(f"e{ans[k][i] + 1}", end=" ")
                else:
                    print(f"e{ans[k][i] + 1}", end=",")
            print("}")

    # 点的数量
    v_count = len(inc[0])
    # 找到所有点的邻接节点，方便用dfs搜索路径
    adj_points = {i: [] for i in range(v_count)}
    for each in inc:
        p = list(filter(lambda x: x[1] == 1, enumerate(each)))
        adj_points[p[0][0]].append(p[1][0])
        adj_points[p[1][0]].append(p[0][0])
    result = []
    visited = [False] * v_count

    # 搜索每一个点开始的路径
    for i in range(v_count):
        search(visited, i, re=[])
    # 路径按长度排序
    s = sorted(result, key=lambda x: len(x), reverse=True)
    print("匹配数： β\u2081 = %d" % (len(s[0]) // 2) )
    print()

    postman(n, m, grid)

    print()

"""
4 5
1 0 0 1 1
1 1 0 0 0
0 0 1 1 0
0 1 1 0 1

5 6
1 0 0 1 0 1
1 1 0 0 0 0
0 1 1 0 0 0
0 0 0 1 1 0
0 0 1 0 1 1

5 7
1 1 0 0 0 0 1
1 0 0 1 0 1 0
0 0 0 0 1 1 1
0 1 1 0 1 0 0
0 0 1 1 0 0 0

5 6
1 1 0 0 0 0
0 1 0 1 0 1
0 0 1 1 0 0
1 0 1 0 1 0
0 0 0 0 1 1
"""

#include <cstdio>    // 引入标准输入输出库
#include <cstring>   // 引入字符串处理库
#include <iostream>  // 引入输入输出流库
#include <algorithm> // 引入算法库
using namespace std;

const int NN = 12;  // 定义最大节点数（此题中最大是 12）

int n;  // 节点的数量

// 定义一个结构体 node，用来表示每个青蛙的属性
struct node {
    int id, nb;  // id 为青蛙的编号，nb 为青蛙能连接的节点数量（邻接数）
}frog[NN];

// 重载 '<' 操作符，用于按照青蛙的邻接数 nb 从大到小排序
bool operator<(const node& a, const node& b) {
    return a.nb > b.nb;  // 按照邻接数从大到小排序
}

// build() 函数尝试构建图，如果能够成功，返回 true，并打印出图的邻接矩阵
bool build() {
    int link[NN][NN];  // 用邻接矩阵来表示图，link[i][j] 表示 i 和 j 是否连接
    memset(link, 0, sizeof(link));  // 初始化邻接矩阵为 0

    // 遍历每个青蛙，尝试根据其邻接数建立连接
    for (int i = 0; i < n; i++) {
        sort(frog + i, frog + n);  // 将剩余的青蛙按邻接数降序排序
        if (frog[i].nb > n - i - 1) return false;  // 如果青蛙的邻接数大于剩余青蛙数量，返回 false，无法构建图

        // 尝试为当前青蛙建立连接
        for (int j = i + 1; j <= i + frog[i].nb; j++) {
            if (!frog[j].nb) return false;  // 如果下一个青蛙的邻接数为 0，说明无法建立连接
            frog[j].nb--;  // 减少该青蛙的邻接数
            link[frog[i].id][frog[j].id] = 1;  // 在邻接矩阵中记录连接
            //link[frog[j].id][frog[i].id] = 1;  // 双向连接
        }

        frog[i].nb = 0;  // 完成后将当前青蛙的邻接数设为 0，表示已处理
    }

    // 如果图构建成功，输出 "YES" 并打印邻接矩阵
    printf("YES\n");
    for (int i = 0; i < n; i++, printf("\n"))
        for (int j = 0; j < n; j++)
            printf("%d ", link[i][j]);  // 输出邻接矩阵
    return true;  // 返回成功
}

// 主函数，负责处理多组测试用例
int main() {
    int cas;  // 测试用例数量
    scanf_s("%d", &cas);  // 读取测试用例数量
    while (cas--) {  // 循环处理每个测试用例
        scanf_s("%d", &n);  // 读取当前测试用例中的节点数量
        for (int i = 0; i < n; i++) frog[i].id = i;  // 初始化每个青蛙的 id
        for (int i = 0; i < n; i++) {  // 读取每个青蛙的邻接数
            scanf_s("%d", &frog[i].nb);
        }

        // 尝试构建图，如果无法构建图，输出 "NO"
        if (!build())
            printf("NO\n");

        printf("\n");  // 输出空行，用于分隔测试用例的结果
    }
    return 0;  // 程序正常结束
}
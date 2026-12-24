#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MAX_VOTES 1000 // 最大投票数
#define MAX_NAME_LENGTH 50 // 姓名最大长度

typedef struct {
    char name[MAX_NAME_LENGTH]; // 姓名
    int product_id; // 商品编号
    float score; // 评分
} Vote;

typedef struct{
	float sum; // 商品总得分
	int n; // 投票人数
} Count;

// 存储所有投票的数组
Vote votes[MAX_VOTES];
// 记录投票数量
int num_votes = 0;
// 商品数量
int num_products = 10;
// 记录每个商品的投票人数
int product_count[10] = {0};
// 记录每个商品的总得分
float product_total_score[10] = {0};

// 将投票结果保存到文件
void save_votes_to_file() {
    FILE *file = fopen("voter.txt", "a+"); // 以追加模式打开文件
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }

    for (int i = 0; i < num_votes; i++) {
        fprintf(file, "%s %d %.2f\n", votes[i].name, votes[i].product_id, votes[i].score);
    }

    fclose(file);
}

// 从文件中读取投票结果并打印统计信息
void read_votes_from_file() {
    FILE *file = fopen("voter.txt", "r"); // 以只读模式打开文件
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }

    char name[MAX_NAME_LENGTH];
    int product_id;
    float score;
    int count = 0;
    float total_score = 0;

    // 逐行读取文件中的投票信息，并打印出来
    while (fscanf(file, "%s %d %f", name, &product_id, &score) != EOF) {
        printf("%-8s  \t%d  \t%5.2f\n", name, product_id, score);
        count++;
        total_score += score;
    }

    printf("总投票数：%d\n", count);
    printf("平均分数：%.2f\n", total_score / count);

    fclose(file);
}

// 计算并打印商品的平均分数
void calculate_average_score() {
    printf("商品平均分数：\n");
    for (int i = 0; i < num_products; i++) {
        if (product_count[i] > 0) {
            float average_score = product_total_score[i] / product_count[i];
            printf("商品编号 %d 的平均分数：%.2f\n", i + 1, average_score);
        } else {
            printf("商品编号 %d 没有收到投票\n", i + 1);
        }
    }
}

int main() {
    char name[MAX_NAME_LENGTH];
    int product_id;
    float score;

    while (1) {
        printf("请输入您的姓名（输入'exit'退出投票）：");
        scanf("%s", name);
        if (strcmp(name, "exit") == 0) {
            break;
        }

        while (1) {
            printf("请输入商品编号（1-10，输入0结束投票）：");
            scanf("%d", &product_id);
            if (product_id == 0) {
                break;
            }
            if (product_id < 1 || product_id > 10) {
                printf("商品编号必须在1-10之间\n");
                continue;
            }
            printf("请输入评分（1-10）：");
            scanf("%f", &score);

            // 将投票结果添加到数组中
            strcpy(votes[num_votes].name, name);
            votes[num_votes].product_id = product_id;
            votes[num_votes].score = score;
            num_votes++;

            // 统计每个商品的投票人数和总得分
            product_count[product_id - 1]++;
            product_total_score[product_id - 1] += score;
        }
    }
	
    // 将投票结果保存到文件
    save_votes_to_file();
	
    putchar('\n');
	
    // 从文件中读取投票结果并打印统计信息
    read_votes_from_file();
	
    // 计算并打印商品的平均分数
    calculate_average_score();
	
    return 0;
}

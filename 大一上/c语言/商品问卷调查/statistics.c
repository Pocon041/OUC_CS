#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MAX_VOTES 1000
#define MAX_NAME_LENGTH 50

typedef struct {
    char name[MAX_NAME_LENGTH];
    int product_id;
    float score;
} Vote;

typedef struct{
	float sum;
	int n;
} Count;

Vote votes[MAX_VOTES];
int num_votes = 0;
int num_products = 10;
int product_count[10] = {0};
float product_total_score[10] = {0};

void save_votes_to_file() {
    FILE *file = fopen("voter.txt", "a+");
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }

    for (int i = 0; i < num_votes; i++) {
        fprintf(file, "%s %d %.2f\n", votes[i].name, votes[i].product_id, votes[i].score);
    }

    fclose(file);
}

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

void read_votes_from_file() {
    FILE *file = fopen("voter.txt", "r");
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }
    char name[MAX_NAME_LENGTH];
    int product_id;
    float score;
    int count = 0;
    float total_score = 0;

    while (fscanf(file, "%s %d %f", name, &product_id, &score) != EOF) {
        printf("%-8s  \t%d  \t%5.2f\n", name, product_id, score);
        count++;
        total_score += score;
    }

    //printf("总投票数：%d\n", count);
    //printf("平均分数：%.2f\n", total_score / count);
	calculate_average_score();
    fclose(file);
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

            strcpy(votes[num_votes].name, name);
            votes[num_votes].product_id = product_id;
            votes[num_votes].score = score;

            product_count[product_id - 1]++;
            product_total_score[product_id - 1] += score;

            num_votes++;
        }
    }
	
    save_votes_to_file();
	putchar('\n');
	read_votes_from_file();
	calculate_average_score();
    return 0;
}

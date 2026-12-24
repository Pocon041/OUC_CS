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
    // 其他代码...

    calculate_average_score();

    return 0;
}

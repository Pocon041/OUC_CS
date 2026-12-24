#include <stdio.h>
#define STU 7
#define CLA 5

void print(float *p){
    for(int i = 0; i < CLA+1; i++){
        printf("%.1f ", *(p + i));
    }
    printf("\n");
}

float* fail(float *p){
    static float result[STU][CLA+1];  // 存储不及格学生信息的数组
    int index = 0;  // 用于记录不及格学生的数量
    for(int i = 0; i < STU; i++){
        int count = 0;
        for(int j = 0; j < CLA; j++){
            if(*(p + i * (CLA+1) + j) <= 60) {
                count++;
            }
        }
        if(count >= 2) {
            for(int j = 0; j < CLA+1; j++){
                result[index][j] = *(p + i * (CLA+1) + j);  // 将不及格学生的信息存储到result数组中
            }
            index++;
        }
    }
    if(index == 0) {  // 如果没有不及格的学生，返回NULL
        return NULL;
    } else {
        return &result[0][0];  // 返回存储不及格学生信息的数组的指针
    }
}

int main(){
    float score[STU][CLA+1] = {
        {84, 91, 93, 92, 87.5},
        {63, 56, 87, 72, 92},
        {51, 78, 77, 65, 47},
        {85, 86, 87, 90, 84},
        {87, 85, 91, 85, 89},
        {73, 56, 47, 52, 81},
        {99, 98, 97, 58, 98}
    };

    printf("\n***2门（含）以上不及格的学生信息***\n");
    float* p = fail(&score[0][0]);
    if(p != NULL){
        for(int i = 0; i < STU; i++){
            print(p + i * (CLA+1));  // 输出不及格学生的信息
        }
    } else {
        printf("没有不及格的学生\n");
    }
}

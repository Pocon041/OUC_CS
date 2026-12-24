#include <stdio.h>

struct date{
    int year;
    int month;
    int day;
};

struct stu{
    long num;
    char name[10];
    char sex;
    struct date birth;
    float score[5];
};

void input(struct stu students[]) {
    for (int i = 0; i < 4; i++) {
        printf("Enter student number: ");
        scanf("%ld", &students[i].num);
        
        printf("Enter student name: ");
        scanf("%s", students[i].name);
        
        printf("Enter student sex: ");
        scanf(" %c", &students[i].sex);
        
        printf("Enter birth year: ");
        scanf("%d", &students[i].birth.year);
        
        printf("Enter birth month: ");
        scanf("%d", &students[i].birth.month);
        
        printf("Enter birth day: ");
        scanf("%d", &students[i].birth.day);
        
        printf("Enter 5 scores: ");
        for (int j = 0; j < 5; j++) {
            scanf("%f", &students[i].score[j]);
        }
    }
}

int main() {
    struct stu students[4];
    input(students);
    return 0;
}
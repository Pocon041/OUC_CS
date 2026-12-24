#include <stdio.h>
#include <string.h>

struct stu {
    long num;
    char name[20]; 
    char sex;
    int age;
};

int main() {
    struct stu stu1;
    printf("请输入学号：");
    scanf("%ld", &stu1.num);
    printf("请输入名字：");
    //scanf("%s", stu1.name); 
    fflush(stdin); // 清空输入缓冲区
    gets(stu1.name);
    printf("请输入性别：");
    scanf(" %c", &stu1.sex); 
    printf("请输入年龄：");
    scanf("%d", &stu1.age);
    printf("\n");0
    
    printf("学号：%ld\n", stu1.num);
    printf("名字：%s\n", stu1.name);
    printf("性别：%c\n", stu1.sex);
    printf("年龄：%d\n", stu1.age);

    return 0;
}
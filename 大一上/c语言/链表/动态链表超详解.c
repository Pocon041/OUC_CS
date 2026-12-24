#include <stdio.h>
#include <stdlib.h>

int n=0;  // 记录链表中的节点数量

struct stud {  // 定义学生结构体
    long num;  // 学号
    float score;  // 分数
    struct stud* next;  // 指向下一个节点的指针
};

#define LEN sizeof(struct stud)  // 定义结构体的大小

// 插入节点函数
struct stud* insert(struct stud* head, struct stud* stu){
    struct stud *p0=stu;  // 新节点
    struct stud *pCurrent, *pre;  // 当前节点和前一个节点
    pre=NULL;  // 初始化前一个节点为NULL
    pCurrent=head;  // 当前节点为头节点
    while (pCurrent!=NULL&&p0->num>pCurrent->num) {  // 遍历链表找到插入位置
        pre=pCurrent;  // 更新前一个节点为当前节点
        pCurrent=pCurrent->next;  // 当前节点指向下一个节点
    }
    if(pre==NULL) {  // 如果前一个节点为NULL，即插入位置为头节点
        p0->next=head;  // 新节点的下一个节点指向原头节点
        head=p0;  // 头节点指向新节点
    } 
	else{
        pre->next=p0;  // 前一个节点的下一个节点指向新节点
        p0->next=pCurrent;  // 新节点的下一个节点指向当前节点
    }
    n++;  // 节点数量加一
    return head;  // 返回头节点
}

// 打印链表函数
void print(struct stud* head){
    struct stud* pCurrent = head;  // 当前节点指向头节点
    if (n==0){  // 如果节点数量为0
        printf("\n抱歉！当前没有记录！\n");  // 打印没有记录
    } 
    else if(n==1){  // 如果节点数量为1
    	printf("\n当前，唯一的记录是：\n");  // 打印当前唯一的记录
    	printf("%ld   %.1f\n", pCurrent->num, pCurrent->score);  // 打印学号和分数
    	pCurrent=pCurrent->next;  // 当前节点指向下一个节点
	}
	else{
        printf("\n当前，共有 %d 条记录：\n", n);  // 打印当前记录数量
        while (pCurrent!=NULL) {  // 遍历链表
            printf("%ld   %.1f\n", pCurrent->num, pCurrent->score);  // 打印学号和分数
            pCurrent=pCurrent->next;  // 当前节点指向下一个节点
        }
    }
}

// 创建链表函数
struct stud* create(){
    struct stud* head;  // 头节点
    struct stud* pCurrent;  // 当前节点
    head=NULL;  // 头节点初始化为NULL
    pCurrent=(struct stud*)malloc(LEN);  // 为当前节点分配内存
    scanf("%ld,%f", &pCurrent->num, &pCurrent->score);  // 输入学号和分数
    while (pCurrent->num != 0){  // 当输入学号不为0时
        head = insert(head, pCurrent);  // 插入节点
        pCurrent = (struct stud*)malloc(LEN);  // 为当前节点分配内存
        scanf("%ld,%f", &pCurrent->num, &pCurrent->score);  // 输入学号和分数
    }
    free(pCurrent);  // 释放当前节点内存
    return head;  // 返回头节点
}

// 删除节点函数
struct stud* del(struct stud* head, long num){
    struct stud *p1, *p2;  // 当前节点和前一个节点
    if (head==NULL){  // 如果头节点为空
        printf("\n链表为空！\n");  // 打印链表为空
        return head;  // 返回空
    }
    p1=head;  // 当前节点指向头节点
    while (num!=p1->num&&p1->next!= NULL){  // 遍历链表找到要删除的节点
        p2=p1;  // 前一个节点指向当前节点
        p1=p1->next;  // 当前节点指向下一个节点
    }
    if (num==p1->num) {  // 如果找到要删除的节点
        if

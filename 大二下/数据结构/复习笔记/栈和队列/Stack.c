#include<stdio.h>
#include<stdbool.h>
#include<stdlib.h>
#define STACK_INIT_SIZE 100 //初始有多少个元素
#define STACKINCREMENT 10   //每次增加多少个元素的位置


typedef int SElemType;
typedef struct
{
    SElemType *base;
    SElemType *top;
    int stacksize;
}Stack;

bool InitStack(Stack* S){
    S->base = (SElemType*)malloc(sizeof(SElemType)*STACK_INIT_SIZE);
    //TODO:注意这里栈的初始化大小
    if(S->base) return false;
    S->top = S->base;
    S->stacksize = STACK_INIT_SIZE;
    return true;
}

bool GetTop(Stack* S, SElemType* e){
    if(S->top==S->base) return false;
    //TODO:注意这里e取值的位置
    e = *(S->top-1);
    return true;
}

bool Push(Stack* S, SElemType* e){
    if(S->top-S->base >= S->stacksize){
        S->base = realloc(S->base,(S->stacksize+STACKINCREMENT)*sizeof(SElemType));
        //S->stacksize += sizeof(SElemType);
        if(!S->base) return false;
        S->top = S->base + S->stacksize;
        S->stacksize += STACKINCREMENT;
    }
    //TODO:先赋值再自增
    *S->top++ = e;
    return true;
}

bool Pop(Stack* S, SElemType* e){
    if(S->top==S->base){
        return false;
    }
    //TODO:先自减，再赋值
    e = *(--S->top);
}



//进制转换
void conversion(int n,int base){
    Stack* S = InitStack(S);
    while(n/base != 0){
        
    }
}

int main(){

}
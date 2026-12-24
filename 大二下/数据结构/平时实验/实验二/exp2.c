#include<stdio.h>
#include<stdlib.h>
#include <conio.h>

typedef struct
{
    int x;
    int y;
}Pos;

typedef struct
{
    int ord;
    Pos seat;
    int di;
}ElemType;

typedef ElemType* DataType;

struct seqStack
{
  int MAXNUM;
  int top;
  DataType *element; 
};



typedef struct seqStack *PseqStack;
PseqStack createNullStack_seq(int m)
{
    if(m == 0){
        return NULL;
    }
    PseqStack p = (PseqStack)malloc(sizeof(struct seqStack));
    if(p == NULL){
        return NULL;
    }
    p -> top = 0;
    p -> MAXNUM = m;
    p -> element = (DataType*)malloc(sizeof(DataType)*m);
    if(p -> element == NULL){
        free(p);
        return NULL;
    }
    return p;
}
int isNullStack_seq(PseqStack L)
{
  if(L == NULL){
    return -1;
  }
  else if(L->top == 0){
    return 1;
  }
  else{
    return 0;
  }
}
int isFullStack_seq(PseqStack L)
{
  if(L->top == L->MAXNUM){
    return 1;
  }
  return 0;
}
int push_seq(PseqStack L ,DataType x)
{
    if(L->top == L->MAXNUM){
        return 0;
    }
    else{
        L -> top++;
        L -> element[L->top] = x;
        return 1;
    }
}
DataType pop_seq(PseqStack L)
{
  if(L==NULL || L->top == 0){
        return NULL;
    }
    else{
        DataType x = L->element[L->top];
        L->top--;
        return x;
    }
}
DataType top_seq(PseqStack L)
{
    if(L == NULL || L->top == 0){
        return NULL;
    }
    else{
        return L->element[L->top];
    }
}
DataType destroystack_seq(PseqStack L)
{
    if(L == NULL || L->top ==0){
        return NULL;
    }
    else{
        return L ->element[L->top];
    }
}

int maze[10][10] = { {1,1,1,1,1,1,1,1,1,1}  //0
                    ,{1,0,0,1,0,0,0,1,0,1}  //1
                    ,{1,0,0,1,0,0,0,1,0,1}  //2
                    ,{1,0,0,0,0,1,1,0,0,1}  //3
                    ,{1,0,1,1,1,0,0,0,0,1}  //4
                    ,{1,0,0,0,1,0,0,0,0,1}  //5
                    ,{1,0,1,0,0,0,1,0,0,1}  //6
                    ,{1,0,1,1,1,0,1,1,0,1}  //7
                    ,{1,1,0,0,0,0,0,0,0,1}  //8
                    ,{1,1,1,1,1,1,1,1,1,1}  //9
                   };

void printMaze(Pos curP){
    system("cls");
    for(int i=0;i<=9;i++){
        for(int j=0;j<=9;j++){
            if(i == curP.y && j == curP.x)
            {
                printf("@");
                continue;
            }
            if(maze[i][j]==1)
                printf("#");
            if(maze[i][j]==0)
                putchar(' ');
        }
        printf("\n");
    }
    printf("\n");
}



static const Pos inPos = {1,1}, outPos = {8,8};

int isPass(Pos curP){
    return maze[curP.x][curP.y] == 0 ? 1 : 0;
}

Pos nextPos(Pos curP, int di){
    Pos p = curP;
    switch (di)
    {
    case 0:
        p.x--;
        break;
    case 1:
        p.y++;
        break;
    case 2:
        p.x++;
        break;
    case 3:
        p.y--;
        break;
    default:
        break;
    }
    return p;
}

int main(){
    printMaze(inPos);
    ElemType e;
    int setP = 1;
    Pos curPos = inPos;
    PseqStack S = createNullStack_seq(50);
    do{
        if(isPass(inPos)){
            e.ord = setP;
            e.di = 0;
            e.seat = curPos;
            push_seq(S,&e);
            maze[curPos.x][curPos.y] = 2;
            if(curPos.x == outPos.x && curPos.y == outPos.y){
                printf("\nreach the end\n");
                break;
            }
            printMaze(curPos);
            getch();
            curPos = nextPos(curPos,0);
            setP++;
        }
        else{
            pop_seq(S);
            while(e.di == 4 && !isNullStack_seq(S)){
                maze[curPos.x][curPos.y] = 3;
                pop_seq(S);
            }
            if(e.di < 3){
                e.di ++;
                push_seq(S,&e);
                curPos = nextPos(e.seat,e.di);
            }
        }
    }while(!isNullStack_seq(S));
    return 0;
}
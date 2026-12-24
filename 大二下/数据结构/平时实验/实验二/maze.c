#include <stdio.h>
#include <stdlib.h>
#include <conio.h>

#define STACK_INIT_SIZE 10
#define STACK_INCREME   10

typedef struct
{
    int y;
    int x;
}POS;

typedef struct
{
    int sno;
    POS seat;
    int di;
}ElemType;

int item[10][10]={
   {1,1,1,1,1,1,1,1,1,1},
   {1,0,0,1,0,0,0,1,0,1},
   {1,0,0,1,0,0,0,1,0,1},
   {1,0,0,0,0,1,1,0,0,1},
   {1,0,1,1,1,0,0,0,0,1},
   {1,0,0,0,1,0,0,0,0,1},
   {1,0,1,0,0,0,1,0,0,1},
   {1,0,1,1,1,0,1,1,0,1},
   {1,1,0,0,0,0,0,0,0,1},
   {1,1,1,1,1,1,1,1,1,1}
};

static const POS inPOS = {1,1},outPOS = {8,8};

int IsPass(POS curP)
{
    return item[curP.y][curP.x] == 0 ? 1 : 0;
}

POS NextPOS(POS curP,int di)
{
    POS p = curP;
   switch(di)
    {
      case 0:
         p.x++;
         break;
      case 1:
         p.y++;
         break;
      case 2:
         p.x--;
         break;
      case 3:
         p.y--;   
    }
    return p;
}
void PrintItem(POS curP)
{
    int i,j;
    //system("cls");
    for(i=0;i<10;i++)
    {
      for(j=0;j<10;j++)
      {
        if(i == curP.y && j == curP.x)
        {
            printf("@");
            continue;
        }
        if(item[i][j] == 1)
            printf("#");
        else
            printf(" ");
        }
        printf("\n");
   }   
}
typedef struct
{
    ElemType  * base;
    ElemType  * top;
    int size;
}STACK;

//初始化栈
STACK * InitStack()
{
    STACK * s =( STACK *)malloc(sizeof(STACK));
    if(s == NULL)
      exit(0);
    s->base   =(ElemType *)malloc(STACK_INIT_SIZE * sizeof(ElemType));
   if(s->base == NULL)  exit(0);
    s->top = s->base;
    s->size = STACK_INIT_SIZE;
    return s;
}

//栈的销毁
void DestroyStack(STACK *s)
{
    free(s->base);
    free(s);
}
//入栈
int Push(STACK *s,ElemType *e)
{
    if(s == NULL || e == NULL)
      return 0;
    if(s->top - s->base >= s->size)
        {
        s->base = (ElemType *)realloc(s->base,
            (s->size + STACK_INCREME) * sizeof(ElemType));
        if(s->base == NULL)
            return 0;
        s->top = s->base + s->size;
        s->size = s->size + STACK_INCREME;
        }
    *s->top++ = *e;
        return 1;
}

//出栈
int Pop(STACK *s,ElemType *e)
{
    if(s == NULL || e == NULL)
      return 0;
    if(s->base == s->top)   return 0;
    *e = *--s->top;
    return 1;
}
//判断是否为空栈
int IsEmpty(STACK *s)
{
    return s->top == s->base ? 1 : 0;
}

void PrintStackCoordinates(STACK *s) {
    if(s == NULL || s->base == s->top) {
        printf("Stack is empty\n");
        return;
    }
    
    printf("Current Path: ");
    for(ElemType *p = s->base; p < s->top; p++) {
        printf("(%d,%d)", p->seat.x, p->seat.y);
        if(p != s->top-1) printf(" -> ");
    }
    printf("\n");
}

void main()
{
    ElemType e;
    int setp = 1;
    POS curPos = inPOS;
    STACK *s = InitStack();
    
    PrintItem(inPOS);
    do
    {
      if(IsPass(curPos))
      {
        e.sno = setp;
        e.di = 0;
        e.seat = curPos;
        Push(s,&e);
        item[curPos.y][curPos.x] = 2;

        PrintStackCoordinates(s);
        printf("PUSH: %d,%d\n", curPos.x, curPos.y);

        if(curPos.y == outPOS.y && curPos.x == outPOS.x)
        {
            PrintItem(curPos);
            printf("\nFinal path:\n");
            PrintStackCoordinates(s);
            printf("OK");
            break;
        }
            PrintItem(curPos);
            getch();
            curPos = NextPOS(curPos,0);
            setp ++;

        }else
        {
            if(Pop(s,&e)){
                printf("POP : %d,%d\n", e.seat.x, e.seat.y);
                PrintStackCoordinates(s);
            }
            
            while(e.di == 4 && !IsEmpty(s))
            {
                item[curPos.y][curPos.x] = 3;
                Pop(s,&e);
                printf("Backtrack: %d,%d\n", e.seat.x, e.seat.y);
            }
            if(e.di < 3)
            {
                e.di++;
                Push(s,&e);
                curPos = NextPOS(e.seat,e.di);
                printf("Retry direction %d at %d,%d\n", e.di, e.seat.x, e.seat.y);
            }
        }   
   }while(!IsEmpty(s));

   DestroyStack(s);
}
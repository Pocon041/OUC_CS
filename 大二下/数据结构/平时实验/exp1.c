#include<stdio.h>
#include<stdlib.h>
#include<stdbool.h>
#include<windows.h>

typedef struct Term
{
    double c; //系数
    int e;   //阶
    struct Term* next;
}Term,*Polynomial;

//初始链表
Polynomial initialPolynomial(){
    Polynomial p;
    p = (Term*)malloc(sizeof(Term));
    if(p == NULL){
        printf("内存不足\n");
        return NULL;
    }
    p->next = NULL;
    return p;
}

//头插
Polynomial headAdd(Polynomial p,double nc,int ne){
    Polynomial term;
    term = (Term*)malloc(sizeof(Term));
    if (term == NULL) {
        printf("内存不足\n");
        return p;
    }
    term->c=nc;
    term->e=ne;
    term->next=p->next;
    p->next = term; 
    return p;
}

//尾插
Polynomial tailAdd(Polynomial p,double nc,int ne){
    Polynomial term;
    term = (Term*)malloc(sizeof(Term));
    if(term == NULL){
        printf("内存不足\n");
        return p;
    }
    term->c=nc;
    term->e=ne;
    term->next=NULL;

    Polynomial p1 = p;
    while(p1->next!=NULL){
        p1 = p1->next;
    }
    p1->next = term;
    return p;

}

//按阶头插
Polynomial insertByExp(Polynomial p, double nc,int ne){
    Polynomial term;
    term = (Term*)malloc(sizeof(Term));
    if (term == NULL) { 
        printf("内存不足\n");
        return p;
    }
    term->c=nc;
    term->e=ne;
    term->next = NULL;

    //插入时排序
    Polynomial p1 = p;
    while(p1->next!=NULL&&p1->next->e>ne){
        p1 = p1->next;
    }
    //阶相同，系数相加
    if(p1->next!=NULL&&p1->next->e==ne){
        p1->next->c+=nc;
        return p;
    }

    term->next=p1->next;
    p1->next = term; 
    return p;
}

//链表的复制
Polynomial polyCopy(Polynomial p ){
    Polynomial q = initialPolynomial();
    Polynomial p1 = p->next;
    Polynomial q1 = q;
   
    while(p1!=NULL){
        Polynomial newTerm = (Polynomial)malloc(sizeof(Term));     
        if (newTerm == NULL) {
            printf("内存不足\n");
            return q;
        }
        newTerm->c = p1->c;
        newTerm->e = p1->e;
        newTerm->next = NULL;

        Polynomial q1 = q;
        while(q1->next != NULL){
            q1 = q1->next;
        }

        q1->next = newTerm;
        
        p1 = p1->next;
    }
    return q;
}

//打印
void printPolynomial(Polynomial p){
    if(p->next==NULL){
        printf("空\n");
        return;
    }
    Polynomial p1 = p;
    while(p1->next!=NULL){
        if(p1->next->next==NULL){
            p1= p1->next;
            printf("%.2lfx^%d\n",p1->c,p1->e);
            continue;
        }
        p1= p1->next;
        printf("%.2lfx^%d + ",p1->c,p1->e);
        
    }
}

//多项式加法
Polynomial polyAdd(Polynomial p,Polynomial q){
    Polynomial q1=q;
    Polynomial res = polyCopy(p);
    //Polynomial p1 = res;
    while(q1->next!=NULL){
        insertByExp(res,q1->next->c,q1->next->e);
        q1=q1->next;
    }
    return res;
}


//多项式乘法
Polynomial polyMultiply(Polynomial p,Polynomial q,Polynomial res){
    Polynomial p1=p;
    Polynomial q1=q;
    double nc;
    int ne;
    while(p1->next!=NULL){
        while(q1->next!=NULL){
            nc = p1->next->c * q1->next->c;
            ne = p1->next->e + q1->next->e;
            insertByExp(res,nc,ne);
            q1=q1->next;
        }
        q1=q;
        p1=p1->next;
    }
    return res;
}

void freePolynomial(Polynomial p) {
    Polynomial temp;
    while (p != NULL) {
        temp = p;
        p = p->next;
        free(temp);
    }
}

void getValidInput(double *nc, int *ne) {
    while (1) {
        if (scanf("%lf%d", nc, ne) == 2) {
            // 清除输入缓冲区中的多余字符
            while (getchar() != '\n'); 
            break;
        } else {
            // 清除输入缓冲区中的错误字符
            while (getchar() != '\n'); 
            printf("请输入有效数据（一个浮点数和一个整数）\n");
        }
    }
}

int main(){
    Polynomial p = initialPolynomial();
    Polynomial q = initialPolynomial();
    double nc;
    int ne;
    int choice;
    while(1){
        system("cls");
        printf("多项式p为: ");
        printPolynomial(p);
        printf("\n多项式q为: ");
        printPolynomial(q);
        Polynomial resPlus = polyAdd(p,q);
        printf("\nr = p + q\n多项式r为: ");
        printPolynomial(resPlus);
        Polynomial resMul = initialPolynomial(); 
        resMul = polyMultiply(p,q,resMul);
        printf("\ns = p * q\n多项式s为: ");
        printPolynomial(resMul);

        printf("\n选择: \n0.退出\t1.输入p多项式\t2.输入q多项式\n");
      
        scanf("%d",&choice);
        while (getchar() != '\n'); 

        switch (choice)
        {
        case 1:
            printf("请先后输入系数c和阶e, 输入0 0退出\n");
            p->next = NULL;
            while(1){
                getValidInput(&nc, &ne);
                if(nc==0&&ne==0){
                    break;
                }
                insertByExp(p,nc,ne);
            }
            break;
        case 2:
            printf("请先后输入系数c和阶e, 输入0 0退出\n");
            q->next = NULL;
            while(1){
                getValidInput(&nc, &ne);
                if(nc==0&&ne==0){
                    break;
                }
                insertByExp(q,nc,ne);
            }
            break;
        case 0:
            return 0;
        default:
            printf("请输入合法的选项\n");
            Sleep(1000);
            break;
        }
        freePolynomial(resPlus);
        freePolynomial(resMul);
    }
    
    freePolynomial(p);
    freePolynomial(q); 

    return 0;
}
#include <stdio.h>
#include <stdlib.h>

int n=0;

struct stud {
    long num;
    float score;
    struct stud* next;
};

#define LEN sizeof(struct stud)

struct stud* insert(struct stud* head, struct stud* stu){
    struct stud *p0=stu;
    struct stud *p1, *p2;
    p2=NULL;
    p1=head;
    while (p1!=NULL&&p0->num>p1->num) {  //顺带排序,p2找到插入的位置
        p2=p1;
        p1=p1->next;
    }
    if(p2==NULL) {
        p0->next=head;
        head=p0;
    } 
	else{
        p2->next=p0;
        p0->next=p1;
    }
    n++;
    return head;
}

void print(struct stud* head){
    struct stud* p1 = head;   //p1用来遍历链表
    if (n==0){
        printf("\nSorry! No records now!\n");
    } 
    else if(n==1){
    	printf("\nNow, the only one record is:\n");
    	printf("%ld   %.1f\n", p1->num, p1->score);
    	p1=p1->next;
	}
	else{
        printf("\nNow, these %d records are:\n", n);
        while (p1!=NULL) {
            printf("%ld   %.1f\n", p1->num, p1->score);
            p1=p1->next;
        }
    }
}

struct stud* create(){
    struct stud* head;
    struct stud* p1;
    head=NULL;
    p1=(struct stud*)malloc(LEN);
    //printf("Please input num and score: ");
    scanf("%ld,%f", &p1->num, &p1->score);
    while (p1->num != 0){  
        head = insert(head, p1);
        p1 = (struct stud*)malloc(LEN);
        //printf("Please input num and score: ");
        scanf("%ld,%f", &p1->num, &p1->score);
    }
    free(p1);
    return head;
}

struct stud* del(struct stud* head, long num){
    struct stud *p1, *p2;
    if (head==NULL){
        printf("\nList is null!\n");
        return head;
    }
    p1=head;
    while (num!=p1->num&&p1->next!= NULL){
        p2=p1;
        p1=p1->next;
    }
    if (num==p1->num) {
        if (p1==head)
            head=p1->next;
        else
            p2->next=p1->next;
        printf("\nDeleted: %ld\n", num);
        n--;
        free(p1);
    } 
	else {
        printf("%ld not been found!\n", num);
    }
    return head;
}


int main() {
    struct stud *head, *p;
    long del_num;
    int choice;
    
    printf("*****Create list!*****\n");
    printf("Please input records: (0,0 for exit)\n");
    head = create();
    print(head);
    do{
        printf("\n1. INSERT\t2. DELETE\t0. EXIT\n");
        printf("Please Choose: ");
        scanf("%d",&choice);
        switch (choice){
            case 1:
                printf("Please input num and score: ");
                p = (struct stud*)malloc(LEN);
                scanf("%ld,%f", &p->num, &p->score);
                head = insert(head, p);
                printf("\nInserted: %ld\n", p->num);
                print(head);
                break;
            case 2:
                printf("Please input num: ");
                scanf("%ld",&del_num);
                head = del(head,del_num);
                print(head);
                break;
            case 0:
                exit(0);
            default:
                printf("Error! Input again!\n");
                while (getchar()!='\n');
        }
    } while (1);
    return 0;
}
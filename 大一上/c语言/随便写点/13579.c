#include <stdio.h>
#include <stdlib.h>

int n = 0;

struct stud {
    long num;
    float score;
    struct stud* next;
};

#define LEN sizeof(struct stud)

struct stud* insert(struct stud* head, struct stud* stu) {
    struct stud* p0 = stu;
    if (head == NULL)
        p0->next = NULL;
    else
        p0->next = head;
    head = p0;
    n++;
    return head;
}

void print(struct stud* head) {
    struct stud* pCurrent = head;
    if (n == 0) {
        printf("Sorry! No records now!\n");
    } else {
        printf("\nNow, these %d records are:\n", n);
        while (pCurrent != NULL) {
            printf("%ld   %.1f\n", pCurrent->num, pCurrent->score);
            pCurrent = pCurrent->next;
        }
    }
}

struct stud* create() {
    struct stud* head;
    struct stud* pCurrent;
    head = NULL;
    pCurrent = (struct stud*)malloc(LEN);
    printf("Please input num and score: ");
    scanf("%ld,%f", &pCurrent->num, &pCurrent->score);
    while (pCurrent->num != 0) {   // ¼ÙÉèÊäÈë0½áÊø
        head = insert(head, pCurrent);
        pCurrent = (struct stud*)malloc(LEN);
        printf("Please input num and score: ");
        scanf("%ld,%f", &pCurrent->num, &pCurrent->score);
    }
    free(pCurrent);
    return head;
}

struct stud* del(struct stud* head, long num) {
    struct stud* p1, *p2;
    if (head == NULL) {
        printf("List is empty!\n");
        return head;
    }
    p1 = head;
    while (num != p1->num && p1->next != NULL) {
        p2 = p1;
        p1 = p1->next;
    }
    if (num == p1->num) {
        if (p1 == head)
            head = p1->next;
        else
            p2->next = p1->next;
        printf("Deleted: %ld\n", num);
        n--;
        free(p1);
    } else {
        printf("%ld not been found!\n", num);
    }
    return head;
}

int main() {
    struct stud* head, *p;
    long del_num;
    int choice;
    
    printf("*****Create list!*****\n");
    printf("Please input records: (0,0 for exit)\n");
    head = create();
    print(head);
    
    do {
        printf("\n1. INSERT\t2. DELETE\t3. EXIT\n");
        printf("Please Choose: ");
        scanf("%d", &choice);
        switch (choice) {
            case 1:
                printf("Please input num and score: ");
                p = (struct stud*)malloc(LEN);
                scanf("%ld,%f", &p->num, &p->score);
                head = insert(head, p);
                printf("Inserted: %ld\n", p->num);
                print(head);
                break;
            case 2:
                printf("Please input num: ");
                scanf("%ld", &del_num);
                head = del(head, del_num);
                print(head);
                break;
            case 3:
                exit(0);
            default:
                printf("Error! Input again!\n");
                while (getchar() != '\n');
        }
    } while (1);
    return 0;
}

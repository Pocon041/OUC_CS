#include<stdio.h>
#include<stdlib.h>

#define LEN sizeof(struct student)

int n=0;

struct student{
	long num;
	float score;
	struct student* next;
};

struct student* insert(struct student* head, struct student* p0){
	struct student* p1;
	struct student* p2;
	p1=head;
	p2=NULL;
	if(head==NULL){
		head=p0;
		p0->next=NULL;
	}
	else{
		while((p0->num>p1->num)&&(p1->next!=NULL)){
			p2=p1;
			p1=p1->next;
		}
		if(p0->num<=p1->num){
			if(head==p1){
				head=p0;
				p0->next=NULL;
			}
			else{
				p0->next=p1;
				p2->next=p0;
			}
		}
		else{
			p1->next=p0;
			p0->next=NULL;
		}
	}
	n++;
	return head;
}

/*struct student* insert(struct student* head, struct student* p0){
    struct student* p1;
    struct student* p2;
    p1=head;
    p2=NULL;
    if(head==NULL){
        head=p0;
        p0->next=NULL;
    }
    else{
        while(p1!=NULL && p0->num>p1->num){
            p2=p1;
            p1=p1->next;
        }
        if(p2==NULL){
            p0->next=head;
            head=p0;
        }
        else{
            p0->next=p1;
            p2->next=p0;
        }
    }
    n++;
    return head;
}*/

struct student* create(){
	struct student* p1;
	struct student* head;
	head=NULL;
	p1=(struct student*)malloc(LEN);
	scanf("%ld%f",&p1->num,&p1->score);
	while(p1->num!=0){
		head=insert(head,p1);
		p1=(struct student*)malloc(LEN);
		scanf("%ld%f",&p1->num,&p1->score);
	}
	return head;
}

void print(struct student* head){
	struct student* p=head;
	if(n==0){
		printf("NO records\n");
	}
	else{
		while(p!=NULL){
		printf("%-8ld%4.1f\n",p->num,p->score);
		p=p->next;
		}
	}
}

struct student* del(struct student* head,long num){
	struct student *p1, *p2;
	if(head==NULL){
		printf("list is null\n");
		return head;
	}
	p1=head;
	p2=NULL;
	while(p1->num!=num&&p1->next!=NULL){
		p2=p1;
		p1=p1->next;
	}
	if(p1->num==num){
		if(p1==head){
			head=p1->next;
		}
		else{
			p2->next=p1->next;
		}
		free(p1);
		n--;
	}
	else{
		printf("no such a student\n");
	}
	return head;
}

int main(){
	struct student* head=NULL;
	head=create();
	print(head);
	long num;
	scanf("%ld",&num);
	head=del(head,num);
	print(head);
	return 0;
}
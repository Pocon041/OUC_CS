#include<stdio.h>
#include<stdlib.h>
#include<time.h>
#define N 4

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

void input(struct stu students[]){
	for(int i=0;i<N;i++){
		printf("%请输入第%d名学生的信息\n",i+1);
		printf("学号：");
		scanf("%ld",&students[i].num);
		printf("姓名：");
		scanf("%s", students[i].name);
		printf("性别（M/F）：");
		scanf(" %c",&students[i].sex);
		printf("出生年月日（yyyy.mm.dd）：");
		scanf("%d.%d.%d",&students[i].birth.year,&students[i].birth.month,&students[i].birth.day);
		printf("\n");
		for(int j=0;j<5;j++){
			students[i].score[j]=(rand()%81+120)/(float)2.0;
		}
	}
}

void output(struct stu students[]){
	for(int i=0;i<N;i++){
		printf("%d. ",i+1);
		printf("%ld  ",students[i].num);
		printf("%s\t",students[i].name);
		if(students[i].sex=='m'||students[i].sex=='M')
			printf("男\t");
		else if(students[i].sex=='f'||students[i].sex=='F')
			printf("女\t");
		else printf("?");
		if(students[i].birth.month<10&&students[i].birth.day<10)
			printf("%d-0%d-0%d\t",students[i].birth.year,students[i].birth.month,students[i].birth.day);
		else if(students[i].birth.month<10&&students[i].birth.day>=10)
			printf("%d-0%d-%d\t",students[i].birth.year,students[i].birth.month,students[i].birth.day);
		else if(students[i].birth.month>=10&&students[i].birth.day<10)
			printf("%d-%d-0%d\t",students[i].birth.year,students[i].birth.month,students[i].birth.day);
		else 
			printf("%d-%d-%d\t",students[i].birth.year,students[i].birth.month,students[i].birth.day);
		for(int j=0;j<5;j++){
			printf("%6.1f",students[i].score[j]);
		}
		printf("\n");
		
	}
}

int main(){
	printf("***共需输入%d名学生的信息***\n\n",N);
	srand((unsigned)time(NULL));
	struct stu students[N];
	input(students);
	printf("\t\t****学生信息一览表****\n");
	output(students);
}
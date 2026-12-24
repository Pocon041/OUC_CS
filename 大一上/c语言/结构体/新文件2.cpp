#include<stdio.h>
#include<string.h>

struct student{
    char name[20];
    int score;
};

int main(){
    int num;
    scanf("%d",&num);
    struct student stu[num];
    struct student temp;
    for(int i=0;i<num;i++){
        scanf("%s %d",&stu[i].name,&stu[i].score);
    }
    for(int i=0;i<num-1;i++){
        for(int j=i+1;j<num;j++){
            if(stu[i].score<stu[j].score){
                temp=stu[i];
                stu[i]=stu[j];
                stu[j]=temp;
            }
            if(stu[i].score==stu[j].score){
                if(strcmp(stu[i].name,stu[j].name)>0){
                    temp=stu[i];
                    stu[i]=stu[j];
                    stu[j]=temp;
                }
            }
        }
    }
    printf("\n");
    for(int i=0;i<num;i++){
        printf("%s %d",stu[i].name,stu[i].score);
        printf("\n");
    }

}
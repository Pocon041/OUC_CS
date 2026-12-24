#include<stdio.h>

int days(int height, int up, int down){
	if(up<=down) return -1;
	if(up>=height) return 1;
	else return (days(height-up+down,up,down)+1);
}

int main(){
	int height, up ,down,time;
	printf("请输入井深，白天上爬高度，夜晚下滑高度：");
	scanf("%d%d%d",&height,&up,&down);
	time=days(height, up ,down);
	if(time>0){
		time=days(height, up ,down);
		printf("蜗牛爬出井需要%d天",time);
	}
	else printf("error");
	printf("\n");
}
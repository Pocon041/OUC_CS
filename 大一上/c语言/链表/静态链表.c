#include<stdio.h>
#define LEN sizeof(struct LinkNode)

struct LinkNode{
	int data;
	struct LinkNode* next;
};

int main(){
	struct LinkNode node1={1,NULL};
	struct LinkNode node2={2,NULL};
	struct LinkNode node3={3,NULL};
	struct LinkNode node4={4,NULL};
	
	node1.next=&node2;
	node2.next=&node3;
	node3.next=&node4;
	node4.next=NULL;
	
	//如何遍历链表？
	
	//先定义一个辅助指针变量
	struct LinkNode *pCurrent = &node1;
	while(pCurrent!=NULL){
		printf("%d ",pCurrent -> data);
		
		//指针移动到下一个元素的首地址
		pCurrent = pCurrent ->next;
	}
	return 0;
}
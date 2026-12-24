#ifndef LINKEDLIST_H
#define LINKEDLIST_H
#include"Node.h"
#include<cassert>

template<class T>
class LinkedList {
private:
	Node<T>* front, * rear;
	Node<T>* prevPtr, * currPtr;
	int size;  //表中的元素个数
	int position;   //当前元素在表中的位置序号，由函数reset使用
	
	Node<T>* newNode(const T& item, Node<T>* preNext = NULL);   //生成新结点，数据域为item，指针域为preNext
	void freeNode(Node<T>* p);   //释放结点
	void copy(const LinkedList<T>& L);  //将链表L复制到当前表    //被复制构造函数和=调用

public:
	LinkedList<T>& operator=(const LinkedList<T>& L);
	LinkedList();
	~LinkedList();
	LinkedList(const LinkedList<T>& L); //复制构造函数
	
	int getSize() const;   //返回链表中元素个数
	bool isEmpty() const;   //链表是否为空
	
	void reset(int pos = 0); //初始化游标位置
	void next();  //使游标移动到下一个结点
	bool endOfList() const; //游标是否到了链尾
	int currentPosition(void) const; //返回游标当前的位置

	void insertFront(const T& item); //在表头添加结点
	void insertRear(const T& item);  //在表尾添加结点
	void insertAt(const T& item);//在当前结点之前添加结点
	void insertAfter(const T& item); //在当前结点之后添加结点

	T deleteFront();  //删除头节点
	void deleteCurrent(); //删除当前结点

	T& data(); //返回对当前结点成员数据的引用
	const T& data() const;  //返回常引用
	

	void clear(); //清空链表
};

template<class T>
Node<T>* LinkedList<T>::newNode(const const T& item, Node<T>* preNext) {
	Node<T>* NNode = new Node<T>(item, preNext);
	return NNode;
}

template<class T>
LinkedList<T>::LinkedList() :front(NULL), rear(NULL), prevPtr(NULL), currPtr(NULL), size(0), position(0) {};

template <class T>
LinkedList<T>::~LinkedList() {
	clear();
	delete prevPtr;
	delete currPtr;
}

template<class T>
LinkedList<T>::LinkedList(const LinkedList<T>& L) {
	copy(L);
}


template<class T>
void LinkedList<T>::freeNode(Node<T>* p) {
	delete p;
}

template<class T>
void LinkedList<T>::copy(const LinkedList<T>& L) {
	front = rear = prevPtr = currPtr = NULL;
	size = L.size;
	position = L.position;
	Node<T>* temp = L.front;
	while (temp != NULL) {
		insertRear(temp->data);
		temp = temp->next;
	}
}

template<class T>
LinkedList<T>& LinkedList<T>::operator=(const LinkedList<T>& L){
	if (this != &L) {
		clear();
		copy(L);
	}
	return *this;
}

template<class T>
int LinkedList<T>::getSize() const{
	return size;
}

template<class T>
 bool LinkedList<T>::isEmpty() const{
	 return size == 0;
}

 template<class T>
void LinkedList<T>::reset(int pos){
	if (pos >= 0 && pos <= size) {
		position = 0;
		currPtr = front;
		prevPtr = NULL;
		while (pos--) next();
	}
	else {
		position = pos;
		currPtr = prevPtr = NULL;
	}
 }

template<class T>
void LinkedList<T>::next(){
	position++;
	prevPtr = currPtr;
	if (currPtr != NULL)  currPtr = currPtr->nextNode();
}

template<class T>
bool LinkedList<T>::endOfList() const{
	return position==size;
}

template<class T>
int LinkedList<T>::currentPosition(void) const{
	return position;
}

template<class T>
void LinkedList<T>::insertFront(const T& item){
	front = newNode(item, front);
	if (isEmpty())
		rear = front;
	size++;
	reset(++position);
}

template<class T>
void LinkedList<T>::insertRear(const T& item){
	Node<T>* p = newNode(item);
	if (isEmpty()) { front = rear = p; }
	else {
		rear->insertAfter(p);
		rear = p;
	}
	size++;
	reset(position);
}

template<class T>
void LinkedList<T>::insertAt(const T& item){
	if (currPtr != NULL) {
		Node<T>* p = newNode(item, currPtr);
		if (prevPtr != NULL) prevPtr->insertAfter(p);
		else front = rear = p;
		size++;
		reset(++position);
	}
}

template<class T>
void LinkedList<T>::insertAfter(const T& item){
	if (currPtr != NULL) {
		Node<T>* p = newNode(item, currPtr->nextNode());
		currPtr->insertAfter(p);
		size++;
		reset(position);
	}
}

template<class T>
 T LinkedList<T>::deleteFront(){
	 assert(!isEmpty());
	 Node<T>* p = front;
	 front = front->nextNode();
	 if (--size == 0) front = rear = NULL;
	 reset(--position);
	 T item = p->data;
	 freeNode(p);
	 return item;
}

template<class T>
void LinkedList<T>::deleteCurrent(){
	assert(!isEmpty());
	if (currPtr) {
		if (currPtr == front)	front = front->nextNode();
		else if (currPtr == rear)	rear = prevPtr;
		else if (prevPtr != NULL)	prevPtr->deleteAfter();
		freeNode(currPtr);
		size--;
		reset(position);
	}
}

template<class T>
 T& LinkedList<T>::data(){
	 return currPtr->data;
}

template<class T>
 const T& LinkedList<T>::data() const{
	 if (currPtr == NULL) {
		 std::cout<<"无";
	 }
	 return currPtr->data;
}

template<class T>
void LinkedList<T>::clear(){
	while (!isEmpty())
		deleteFront();
}

#endif // !LINK_H
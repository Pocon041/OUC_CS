#ifndef NODE_H
#define NODE_H

template<class T>
class Node {
//private:
	//Node<T>* next;
public:
	Node<T>* next;
	T data;
	Node(const T& data, Node<T>* next = 0);   //构造函数
	void insertAfter(Node<T>* p);    //在后方插入一个结点
	Node<T>* deleteAfter();     //删除后方结点
	Node<T>* nextNode();      //获得下一个结点的地址
	const Node<T>* nextNode() const;
};


template<class T>
Node<T>::Node(const T& data, Node<T>* next) {
	this->data = data;
	this->next = next;
}

template<class T>
Node<T>* Node<T>::nextNode() {
	return next;
}

template<class T>
const Node<T>* Node<T>::nextNode() const {
	return next;
}

template<class T>
void Node<T>::insertAfter(Node<T>* p) {
	p->next = next;
	this->next = p;
}

template<class T>
Node<T>* Node<T>::deleteAfter() {
	Node<T>* temp = this->next;
	if (next == 0) return 0;
	next = temp->next;
	return temp;
}

#endif
#include<iostream>
#include"LinkedList.h"

int main() {
	LinkedList<int> list;

	std::cout << "头插(2个数)：";
	for (int i = 0; i < 2; i++) {
		int item;
		std::cin >> item;
		list.insertFront(item);
	}

	std::cout << "List:";
	list.reset(0);
	while (!list.endOfList()) {
		std::cout << list.data() << " ";
		list.next();
	}
	std::cout << std::endl;

	std::cout << "尾插（2个数)：";
	for (int i = 0; i < 2; i++) {
		int item;
		std::cin >> item;
		list.insertRear(item);
	}

	std::cout << "List:";
	list.reset(0);
	while (!list.endOfList()) {
		std::cout << list.data() << " ";
		list.next();
	}
	std::cout << std::endl;

	int pos, num;
	std::cout << "中间插(位置+一个数)：";
	std::cin >> pos >> num;
	list.reset(pos);
	list.insertAfter(num);

	std::cout << "List:";
	list.reset(0);
	while (!list.endOfList() ){
		std::cout << list.data() << " ";
		list.next();
	}
	std::cout << std::endl;

	//输入需要删除的整数
	int key=0;
	std::cout << "请输入需要删除的数字";
	std::cin >> key;

	list.reset();
	bool count=true;
	while (!list.endOfList()) {

		if (list.data() == key) {
			list.deleteCurrent();
			count=false;
		}
		list.next();
	}
	if (count) std::cout << "不存在这个数字" << std::endl;


	//输出链表
	std::cout << "List:";
	list.reset();
	while (!list.endOfList()) {
		std::cout << list.data() << " ";
		list.next();
	}
	std::cout << std::endl;
	return 0;
}


#include<iostream>
#include"LinkedList.h"

int main() {
	LinkedList<int> list;

	for (int i = 0; i < 4; i++) {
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

	//输入需要删除的整数
	int key = 0;
	std::cout << "请输入需要删除的数字";
	std::cin >> key;

	list.reset();
	while (!list.endOfList()) {
		if (list.data() == key)
			list.deleteCurrent();
		list.next();
	}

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


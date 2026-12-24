#include <stdio.h>
#include <stdlib.h>

typedef struct BinaryTreeNode {
    int data;
    struct BinaryTreeNode* pLeft;
    struct BinaryTreeNode* pRight;
} BiTree, BiTNode;

char str[24] = {15, 'A','B','D','#','E','G','#','#','#','#','C','F','#','#','#'};

void createBiTree(BiTree** T, int* index) {
    char ch = str[*index];
    (*index)++;
    if (ch != '#') {
        *T = (BiTree*)malloc(sizeof(BiTree));
        if (!*T) {
            printf("Memory allocation failed!\n");
            exit(0);
        }
        (*T)->data = ch;
        createBiTree(&((*T)->pLeft), index);
        createBiTree(&((*T)->pRight), index);
    } else {
        *T = NULL;
    }
}

void preOrderTraverse(BiTree* T) {
    if (T == NULL) return;
    printf("%c ", T->data); 
    preOrderTraverse(T->pLeft);
    preOrderTraverse(T->pRight);
}

void inOrderTraverse(BiTree *T)
{
	if (T == NULL)
		return;

	inOrderTraverse(T->pLeft);
	printf("%c ", T->data);
	inOrderTraverse(T->pRight);
}

void postOrderTraverse(BiTree *T)
{
	if (T == NULL)
		return;

	postOrderTraverse(T->pLeft);
	postOrderTraverse(T->pRight);
	printf("%c ", T->data);
}

int main() {
    BiTree* T = NULL;
    int index = 1;
    BiTree** pT = &T;
    int *pindex = &index;
    createBiTree(pT, pindex);

    printf("reOrderTraverse: ");
    preOrderTraverse(T);
    printf("\n");

    printf("inOrderTraverse: ");
    inOrderTraverse(T);
    printf("\n");

    printf("postOrderTraverse: ");
    postOrderTraverse(T);
    printf("\n");

    return 0;
}
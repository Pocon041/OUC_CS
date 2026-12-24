#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

// 定义Trie树节点
typedef struct TrieNode {
    char* word;   // 如果该节点是某个单词的结束，则这里存储该单词
    struct TrieNode* children[26];   // 子节点数组，对应26个小写字母
} TrieNode;

// 创建新的节点
TrieNode *createNode() {
    TrieNode *node = (TrieNode *)malloc(sizeof(TrieNode));
    if (!node) {
        printf("内存分配失败");
        exit(1);
    }
    node->word = NULL;
    for (int i = 0; i < 26; i++) {
        node->children[i] = NULL;
    }
    return node;
}

// 插入单词到Trie树中
void insert(TrieNode *root, const char* word) {
    TrieNode* node = root;
    for (int i = 0; word[i] != '\0'; ++i) {
        int index = tolower(word[i]) - 'a';
        if (node->children[index] == NULL) {
            node->children[index] = createNode();
        }
        node = node->children[index];
    }
    if (node->word != NULL) {
        // 单词已存在
    }
    else {
        node->word = strdup(word);
    }
}

// 搜索Trie树中的单词
int search(TrieNode* root, const char* word) {
    TrieNode* node = root;
    for (int i = 0; word[i] != '\0'; ++i) {
        int index = tolower(word[i]) - 'a';
        if (node->children[index] == NULL) {
            return 0;  // 单词不在Trie树中
        }
        node = node->children[index];
    }
    return node->word != NULL; // 单词存在于Trie树中
}

// 删除Trie树中的单词
//void delete(TrieNode* root, const char *word) {
    // 待实现
//}

// 打印Trie树
void printTreeUtil(TrieNode* node, char* str, int level) {
    if (node->word != NULL) {
        str[level] = '\0';
        printf("%s\n", str);
    }
    for (int i = 0; i < 26; i++) {
        if (node->children[i] != NULL) {
            str[level] = i + 'a';
            printTreeUtil(node->children[i], str, level + 1);
        }
    }
}

void printTree(TrieNode* root) {
    char str[50];
    printTreeUtil(root, str, 0);
}

int main(int argc, char* argv[]) {
    // 创建Trie树的节点
    TrieNode *root = createNode();

    // 插入一些单词
    insert(root, "apple");
    insert(root, "banana");
    insert(root, "app");

    // 搜索一个单词
    printf("Search apple: %d\n", search(root, "apple"));
    printf("Search orange: %d\n", search(root, "orange"));

    // 打印Trie树
    printf("Trie树的结构：\n");
    printTree(root);

    // 清理Trie树内存（待实现）
    // ...

    return 0;
}

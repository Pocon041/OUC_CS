#include<stdio.h>
#include<stdlib.h>
#include<string.h>
#include<ctype.h>

//定义trie树节点
typedef struct TrieNode
{
    char* word;   //如果该节点是某个单词的结束，则这里存储该单词
    struct TrieNode* children[26];   //子节点数组，对应26个小写单词
}
TrieNode;

//创建新的节点
TrieNode* createNode()
{
    TrieNode* node = (TrieNode*)malloc(sizeof(TrieNode));
    if (!node)
    {
        printf("内存分配失败");
        exit(1);
    }
    node->word = NULL;
    for (int i = 0; i < 26; i++)
    {
        node->children[i] = NULL;
    }
    return node;
}

//插入单词到trie树中
void insert(TrieNode* root, const char* word)
{
    TrieNode* node = root;
    for (int i = 0; word[i] != '\0'; ++i)
    {
        int index = tolower(word[i]) - 'a';
        if (node->children[index] == NULL)
        {
            node->children[index] = createNode();
        }
        node = node->children[index];
    }
    if (node->word != NULL)
    {
        //单词已存在
    }
    else
    {
        node->word = strdup(word);
    }
}

//搜索Trie树中的单词
int search(TrieNode* root, const char* word)
{
    TrieNode* node = root;
    for (int i = 0; word[i] != '\0'; ++i)
    {
        int index = tolower(word[i]) - 'a';
        if (node->children[index] == NULL)
        {
            return 0;  //单词不在trie树中
        }
        node = node->children[index];
    }
    return node->word != NULL; //单词存在于Trie树中
}

//删除Trie树中的单词
void delete(TrieNode* root, const char* word)
{
    TrieNode* node = root;
    TrieNode* parent = NULL;
    int index;
    for (int i = 0; word[i] != '\0'; ++i)
    {
        index = tolower(word[i]) - 'a';
        if (node->children[index] == NULL)
        {
            //单词不在Trie树中
            return;
        }
        parent = node;
        node = node->children[index];
    }
    if (node->word == NULL)
    {
        //单词不在Trie树中
        return;
    }
    free(node->word);
    node->word = NULL;
    for (int i = 0; i < 26; ++i)
    {
        if (node->children[i] != NULL)
        {
            //单词的前缀仍然存在于Trie树中，无需删除
            return;
        }
    }
    if (parent != NULL)
    {
        parent->children[index] = NULL;
    }
    free(node);
}

//打印Trie树
void printTreeUtil(TrieNode* node, char* str, int level)
{
    if (node->word != NULL)
    {
        str[level] = '\0';
        printf("%s\n", str);
    }
    for (int i = 0; i < 26; i++)
    {
        if (node->children[i] != NULL)
        {
            if (level < 49)
            {  // 检查level是否超出了字符串str的长度
                str[level] = i + 'a';
                printTreeUtil(node->children[i], str, level + 1);
            }
        }
    }
}

void printTree(TrieNode* root)
{
    char str[50];
    printTreeUtil(root, str, 0);
}

int main()
{
    //创建Trie树的节点
    TrieNode* root = createNode();

    //打开文本文件
    FILE* file = fopen("input.txt", "r");
    if (file == NULL)
    {
        printf("无法打开文件\n");
        return 1;
    }

    //读取文件中的单词并插入到Trie树中
    char word[50] = { 0 };
    while (fscanf(file, "%s", word) != EOF)
    {
        int len = strlen(word);
        char* p = word;
        int skip = 0;
        //单词中包含非字母，则跳过
        while (*p != '\0')
        {
            if (!isalpha(*p))
            {
                skip = 1;
                break;
            }
            p++;
        }
        if (skip) continue;

        //去掉单词结尾的标点符号
        if (len > 0 && (word[len - 1] == ',' || word[len - 1] == '.'))
        {
            word[len - 1] = '\0';
        }
        insert(root, word);
    }


    //搜索一个单词
    char searchWord[50];
    printf("请输入要搜索的词: ");
    scanf("%s", searchWord);
    if (search(root, searchWord))
    {
        printf("单词 \"%s\" 存在于文章中\n", searchWord);
    }
    else
    {
        printf("单词 \"%s\" 不存在于文章中\n", searchWord);
    }

    //删除一个单词
    //char deleteWord[50];
    //printf("请输入要删除的词: ");
    //scanf("%s", deleteWord);
    //delete(root, deleteWord);

    //打印Trie树
    //printf("Trie树的结构：\n");
    //printTree(root);

    //清理Trie树内存
    //...

    fclose(file);

    return 0;
}
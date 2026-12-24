int main(int argc, char* argv[]){
    // ...（其他部分保持不变）

    //删除一个单词
    char deleteWord[50];
    printf("请输入要删除的词: ");
    scanf("%s", deleteWord);
    delete(root, deleteWord);
    
    //搜索一个单词
    char searchWord[50];
    printf("请输入要搜索的词: ");
    scanf("%s", searchWord);
    if(search(root, searchWord)){
        printf("单词 \"%s\" 存在于Trie树中\n", searchWord);
    } else {
        printf("单词 \"%s\" 不存在于Trie树中\n", searchWord);
    }
    
    //清理Trie树内存
    //...
    
    return 0;
}

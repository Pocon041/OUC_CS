#include <stdio.h>
#include <string.h>

int main() {
    char article[] = "这是一篇文章，需要替换其中的某个单词。";
    char oldWord[] = "某个";
    char newWord[] = "新";

    char *found = strstr(article, oldWord);
    if (found) {
        int start = found - article;
        memmove(found + strlen(newWord), found + strlen(oldWord), strlen(found + strlen(oldWord)) + 1);
        memcpy(found, newWord, strlen(newWord));
    }

    printf("%s\n", article);

    return 0;
}

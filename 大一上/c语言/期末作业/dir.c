#include <stdio.h>
#include <dirent.h>
#include<stdlib.h>

int main() {
    DIR *dir;
    struct dirent *entry;

    dir = opendir("D:\\class"); // 用你想要打开的文件夹名字替换 "D:\\folder_name"
    if (dir == NULL) {
        printf("Error opening folder");
        exit(0);
    }

    while ((entry = readdir(dir)) != NULL) {
        printf("%s\n", entry->d_name); // 处理文件的代码可以在这里添加
    }

    closedir(dir);
    return 0;
}


//在这个例子中，
//opendir函数打开了一个名为"D:\\folder_name"的文件夹，
//然后使用readdir函数来读取文件夹中的文件。
//你可以在while循环中添加处理文件的代码。
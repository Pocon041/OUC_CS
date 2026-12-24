#include <stdio.h>
#include <string.h>

int main() {
    char str[100] = "123x456 17960? 302tab65876";
    puts(str);
	int count = 0;
    char *ptr = str;

    while (*ptr != '\0') {
        if (*ptr >= '0' && *ptr <= '9') {
            count++;
            while (*ptr >= '0' && *ptr <= '9') {
                ptr++;
            }
        } else {
            ptr++;
        }
    }

    printf("共有%d个整数,它们分别是：\n", count);

    ptr = str;
    while (*ptr != '\0') {
        if (*ptr >= '0' && *ptr <= '9') {
            while (*ptr >= '0' && *ptr <= '9') {
                printf("%c", *ptr);
                ptr++;
            }
            printf(" ");
        } else {
            ptr++;
        }
    }

    return 0;
}

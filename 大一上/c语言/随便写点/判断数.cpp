#include <stdio.h>

int main() {
    int a, b, c;
    scanf("%d", &a);
    c = a % 3;
    b = a - 300;
    if (c == 0 && (0 < b && b < 100))
        printf("%d", a);
    else
        printf("ÅÅ³ý´ËÊý");
    return 0;
}

#include <stdio.h>

int main() {
    int start, end, num, digit, sum;
    int flag;

    while (1) {
        scanf("%d%d", &start, &end);

        if (start == 0 && end == 0) {
            break; 
        }
        flag = 0; 
        for (num = start; num <= end; num++) {
            sum = 0;
            int temp = num;
            while (temp != 0) {
                digit = temp % 10;
                sum += digit * digit * digit;
                temp /= 10;
            }
            if (sum == num) {
                printf("%d ", num);
                flag = 1; 
            }
        }
        if (flag == 0) {
            printf("no"); 
        }
        printf("\n");
    }

    return 0;
}
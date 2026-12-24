#include <stdio.h>
#include <string.h>
#include <ctype.h>
#include <stdlib.h>

int main() {
    int T;
    scanf("%d", &T);
    while (T--) {
        int n;
        scanf("%d", &n);
        char words[10000][31];
        int count = 0;
        for (int i = 0; i < n; i++) {
            scanf("%s", words[i]);
            int len = strlen(words[i]);
            int freq[26] = {0};
            for (int j = 0; j < len; j++) {
                freq[words[i][j] - 'a']++;
            }
            int a= 0;
            for (int j = 0; j < 26; j++) {
                if (freq[j] > 1) {
                    a = 1;
                    break;
                }
            }
            if (!a) {
                count++;
            }
        }
        printf("Case %d: %d\n", T + 1, count);
    }
    return 0;
}

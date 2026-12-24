#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <ctype.h>

int isBoundaryChar(char c) {
    return isspace(c) || ispunct(c) || c == '\n';
}

void replaceWord(const char *filePath, const char *oldWord, const char *newWord) {
    FILE *file = fopen(filePath, "r");
    if (file == NULL) {
        printf("无法打开文件\n");
        return;
    }

    char tempFile[] = "temp.txt";
    FILE *temp = fopen(tempFile, "w");
    if (temp == NULL) {
        printf("无法创建临时文件\n");
        fclose(file);
        return;
    }

    int c;
    int index = 0;
    char buffer[1000];
    while ((c = fgetc(file)) != EOF) {
        if (index < 999) {
            buffer[index++] = c;
        } else {
            buffer[index] = '\0';
            index = 0;
            char *pos = buffer;
            while ((pos = strstr(pos, oldWord)) != NULL) {
                if ((pos == buffer || isBoundaryChar(*(pos - 1))) && isBoundaryChar(*(pos + strlen(oldWord)))) {
                    int offset = pos - buffer;
                    buffer[offset] = '\0';
                    fprintf(temp, "%s%s", buffer, newWord);
                    pos += strlen(oldWord);
                } else {
                    fprintf(temp, "%s", buffer);
                    break;
                }
            }
            if (pos == NULL) {
                fprintf(temp, "%s", buffer);
            }
        }
    }
    buffer[index] = '\0';
    char *pos = buffer;
    while ((pos = strstr(pos, oldWord)) != NULL) {
        if ((pos == buffer || isBoundaryChar(*(pos - 1))) && isBoundaryChar(*(pos + strlen(oldWord)))) {
            int offset = pos - buffer;
            buffer[offset] = '\0';
            fprintf(temp, "%s%s", buffer, newWord);
            pos += strlen(oldWord);
        } else {
            fprintf(temp, "%s", buffer);
            break;
        }
    }
    if (pos == NULL) {
        fprintf(temp, "%s", buffer);
    }

    fclose(file);
    fclose(temp);
    remove(filePath);
    rename(tempFile, filePath);
    remove(tempFile);
}

int main() {
    const char *filePath = "ceshi4.txt";
    const char *oldWord = "a";
    const char *newWord = "b";

    replaceWord(filePath, oldWord, newWord);

    return 0;
}

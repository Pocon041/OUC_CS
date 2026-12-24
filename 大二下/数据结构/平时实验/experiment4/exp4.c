#include<stdio.h>
#include<stdlib.h>
#include<string.h>

void readFile(char* filename, char* buffer){
    FILE *fp = fopen(filename,"r");
    if (fp == NULL) {
    perror ("Error opening file");
    return -1;
    }

    fseek(fp, 0, SEEK_END);
    long long unsigned int file_size = ftell(fp);
    rewind(fp);
    printf("File size: %lld bytes\n", file_size);

    char* buffer = (char *)malloc(sizeof(char) * (file_size + 1)); 

    fread(buffer, 1, file_size, fp);
    buffer[file_size] = '\0';

    printf("%s: \n%s\n",filename, buffer);
}

int main(){
    char* filename = "a.txt";
    char* buffer = NULL;
    readFile(filename,buffer);
    
}
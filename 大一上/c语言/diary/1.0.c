#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
 
void cp (char *path_from, char *path_to)
{
	FILE *fp_read = NULL;
    FILE *fp_write = NULL;
    char ch = !EOF;
    fp_read = fopen(path_from, "r");
    if (fp_read == NULL)
    {
        printf("您没有这个(%s)文件\n", path_from);
    }
    fp_write = fopen(path_to, "w");
    
    
    while ((ch = fgetc(fp_read)) != EOF)
    {
        fputc(ch,fp_write);       
    }
    fclose(fp_read);
    fclose(fp_write);
}
 
int main(void)
{
    char path_from[50];
    char path_to[50];
    printf("输入文件名：");// D:\1.txt
    scanf("%s", path_from);
	printf("\n输入文件名：");// D:\2.txt
    scanf("%s", path_to);
    cp(path_from,path_to);
    return 0;
}  
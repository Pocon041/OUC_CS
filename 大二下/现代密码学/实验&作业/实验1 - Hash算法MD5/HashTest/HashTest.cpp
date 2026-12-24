// HashTest.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include <string.h>
#include <stdlib.h>
#include "MD5C.C"

//以十六进制字符串形式输出变量digest中保存的MD5散列值
void showhash(unsigned char *digest)
{
     for (int i=0; i<16; i++)
	   printf("%x", digest[i]);
    printf("\n");
}

int main(int argc, char* argv[])
{
	MD5_CTX context;  //上下文变量 
   	unsigned char digest[16]; //用于保存最终的散列值
   

	//*******在下面填写你的代码*************
	FILE *fp;
  	unsigned char line[1000];
	if(NULL ==(fp= fopen("hashtest.txt", "r" )))
	{ 
		printf("open file error!\n");
		exit(0);
	}
	MD5Init (&context);

	while(fgets((char *)line, 1000, fp))
	{
		//对line进行处理;
		int len = (int)strlen((char*)line); // 获取实际读取的有效字节数
    	MD5Update(&context, line, len);
	}
	MD5Final (digest, &context);

	fclose( fp );

	showhash(digest);
}


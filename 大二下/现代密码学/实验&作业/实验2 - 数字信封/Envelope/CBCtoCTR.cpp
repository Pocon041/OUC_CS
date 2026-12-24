#include<stdio.h>
#include<stdlib.h>
#include <string.h>
#include "DESC.C"
#include "stdafx.h"

#include "R_STDLIB.C"
#include "R_RANDOM.C"
#include "NN.C"
#include "RSA.C"
#include "DIGIT.C"
#include "MD5C.C"
#include "PRIME.C"
#include "R_KEYGEN.C"

void shows (unsigned char *output, unsigned int len)
{  
   for (unsigned int i=0; i<len; i++)
	    printf("%x", output[i]);
   printf("\n");
}

void DES_CTR_ENC(unsigned char* key, unsigned char* iv, unsigned char* plaintext, unsigned int len, unsigned char* ciphertext) {
    DES_CBC_CTX context;
    unsigned char counter[8];
    unsigned char temp[8];
    unsigned int i;
    
    // 复制iv到counter作为初始计数器值
    memcpy(counter, iv, 8);
    
    // 对每个8字节块进行处理
    for(i = 0; i < len; i += 8) {
        // 初始化上下文，使用counter作为IV
        DES_CBCInit(&context, key, counter, 1);
        
        // 加密counter得到密钥流
        DES_CBCUpdate(&context, temp, counter, 8);
        
        // 将密钥流与明文XOR得到密文
        for(int j = 0; j < 8 && (i + j) < len; j++) {
            ciphertext[i + j] = plaintext[i + j] ^ temp[j];
        }
        
        // 计数器加1
        for(int j = 7; j >= 0; j--) {
            counter[j]++;
            if(counter[j] != 0) break;
        }

         // 添加截断处理
        if(len % 8 != 0) {
            // 最后一个不完整块的处理
            DES_CBCInit(&context, key, counter, 1);
            DES_CBCUpdate(&context, temp, counter, 8);
            
            // 只处理剩余的有效字节
            for(int j = 0; j < (len % 8); j++) {
                ciphertext[len - (len % 8) + j] = plaintext[len - (len % 8) + j] ^ temp[j];
            }
        }
    }
}

void DES_CTR_DEC(unsigned char *key, unsigned char* iv, unsigned char* ciphertext, unsigned int len, unsigned char* plaintext) {
    // CTR模式中加密和解密是相同的操作
    DES_CTR_ENC(key, iv, ciphertext, len, plaintext);
}

int main() {
    unsigned char key[8] = "1234567";
    unsigned char iv[8] = "abcdefg";
    unsigned char plaintext[] = "123456789011";
    unsigned char ciphertext[256];
    unsigned char decrypted[256];
    

    shows(plaintext,strlen((char*)plaintext));
    // 加密
    DES_CTR_ENC(key, iv, plaintext, strlen((char*)plaintext), ciphertext);
    shows(ciphertext,strlen((char*)ciphertext));
    // 解密
    DES_CTR_DEC(key, iv, ciphertext, strlen((char*)plaintext), decrypted);
    shows(plaintext,strlen((char*)ciphertext));    
    return 0;
}
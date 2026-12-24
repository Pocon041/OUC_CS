#include<stdio.h>
//#include<string.h>

int count_int(char str[]){
	int count=0;
	char *p=str;
	while(*p!='\0'){
		if(*p>='0'&&*p<='9'){            //数字的开头记一次数
			count++;
			while(*p>='0'&&*p<='9')		//数字中，什么都不做
				p++;	
		}
		else p++;						//非数字中，什么都不做
	}
	return(count);
}

int main(){
	char str[100]="A123x456 17960? 302tab5876";
    puts(str);
	int count=0,numint;
    char *p=str;
    numint=count_int(str);
    printf("共有%d个整数，分别为：\n",numint);
    while(*p!='\0'){
    	if(*p>='0'&&*p<='9'){
    		while (*p>='0'&&*p<='9'){    //指针不需要开两个数组
    			printf("%c",*p);
    			p++;
			}
    		printf(" ");
		}
		else p++;
	}
	printf("\n");
}























/*int main(){
	char str[100]="123x456 17960? 302tab65876";
	int count=0,i,j;
	puts(str);
	for(i=0;str[i]!='\0';i++){
		j=0;
		char integral[100]={0};
		while(str[i]>='0'&&str[i]<='9')
			integral[j++]=str[i++];
		if(integral[0]!='\0'){
			count++;
			printf("%s ",integral);
		}
	}
	printf("\n");
	printf("共有%d个整数",count);
}*/
#include<stdio.h>
#include<string.h>

int main(){
	int n;//´ÊÊý
	scanf("%d",&n);
	int i=0,j=0,k=0,len=0,flag=1;
	int count=0;
	char word[31];
	for(i=0;i<n;i++){
		word[31]='\0';
		len=0;
		scanf("%s",word);
		len=strlen(word);
		if(len==1){
			count+=0;
		}
		else{
			for(k=0;k<len;k++){
				for(j=k+1;j<len;j++){
					if(word[k]==word[j]) flag=0;
				}
			}
			if(flag==1) count++;
		}
	}
	printf("%d\n",count);
}
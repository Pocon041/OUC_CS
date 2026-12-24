//6.16
# include <stdio.h>
# include <string.h>

int BF(char st[],char sp[]){
	int i,j,lent=strlen(st),lenp=strlen(sp);
	for(i=0;i<=lent-lenp;i++){
		for(j=0;j<=lenp-1;j++){
			if(sp[j]!=st[i+j]) break;
		}
		if (j==lenp) break;
	}
	if (j==lenp) return(i);
	else return(-1);
} 

int main(){
	char sf[]="a", sn[10];
	printf("目标串为：%s\n",sf);
	printf("请输入模式串：");
	gets(sn);
	BF(sf,sn);
	if (BF(sf,sn)!=-1) printf("匹配成功，起始位置为%d\n",BF(sf,sn));
	else printf("匹配失败\n"); 
}

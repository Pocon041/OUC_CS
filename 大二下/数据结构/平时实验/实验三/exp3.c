#include<stdio.h>
#include<stdlib.h>
#include<string.h>


/*
In a quiet village nestled between rolling hills there lived an old man named Thomas Every morning he would sit on his porch sipping tea and watching the world wake up The villagers admired his wisdom and often sought his advice One day a young girl named Lily approached him with a heavy heart She was troubled by her dreams of becoming an artist but feared she would never be good enough Thomas smiled gently and said Every masterpiece begins with a single stroke Do not let fear hold you back Inspired by his words Lily picked up her paintbrush and began to create Days turned into weeks and her confidence grew Soon her colorful paintings adorned the village walls bringing joy to all The villagers celebrated her talent and Lily learned that believing in oneself is the first step towards achieving dreams

*/

//赫夫曼树
typedef struct{
    unsigned int weight;
    unsigned int parent,lchild,rchild;
}HTNode, HuffmanTree;

//编码表
typedef struct{
    char ch;
    int wei;
}Letter;

typedef char **HuffmanCode;

//在HT[1..i-1]选择parent为0（未被选中）且weight最小的两个结点，其序号分别为s1和s2
void Select(HuffmanTree *HT, int i, int *s1, int *s2){
    int j, Wmin, m = 0;

    //寻找最大权重最大的值，方便之后寻找最大值时设置初始比较值。
    for(j = 1; j <= i; j++)
        if(HT[j].parent == 0 && HT[j].weight > m)
            m = HT[j].weight;
    //寻找最小的值
    Wmin = m + 1;
    for(j = 1; j <= i; j++)
        if(HT[j].parent == 0 && HT[j].weight < Wmin){
            Wmin = HT[j].weight;
            *s1 = j;
        }
    //寻找第二小的值
    Wmin = m + 1;
    for(j = 1; j <= i; j++)
        if(HT[j].parent == 0 && j != *s1 && HT[j].weight < Wmin){
            //此处不加<=号是因为如果碰到两个权值相等的第二小，我们选择的是序号较小的那个
            Wmin = HT[j].weight;
            *s2 = j;
        }

    if(*s1 > *s2){
        j = *s1;
        *s1 = *s2;
        *s2 = j;
    }
}
void SetHTNode(HuffmanTree *T, int w, int p, int l, int r){
    T->weight = w;
    T->parent = p;
    T->lchild = l;
    T->rchild = r;
}

//w存放n个字符的权值（均>0），构造哈夫曼树HT，并求出n个字符的哈夫曼编码HC。
void HuffmanCoding(HuffmanTree *HT, HuffmanCode HC, Letter *w, int n){
    int i, j;
    int *s1,*s2;//用于寻找权值最小的两个结点的序号
    s1 = (int*)malloc(sizeof(int));
    s2 = (int*)malloc(sizeof(int));
    int m;

    HuffmanTree *p = NULL;

    if(n <= 1)
        exit(0);
    m = 2 * n - 1;//n个叶子节点，则总共会有2n-1个节点

    //初始化哈夫曼树
    for(p = HT + 1, i = 1; i <= n; ++i, ++p, ++w)
        //初始化叶子节点
        SetHTNode(p, w->wei, 0, 0, 0);
    for(; i <= m; ++i, ++p)
        //初始化非叶子节点
        SetHTNode(p, 0, 0, 0, 0);

    //建哈夫曼树，函数被调用是n表示字符种类数
    for(i = n + 1; i <= m; ++i){
        //在HT[1..i-1]选择parent为0且weight最小的两个结点，其序号分别为s1和s2
        Select(HT, i - 1, s1, s2);
        HT[*s1].parent = i;
        HT[*s2].parent = i;
        HT[i].lchild = *s1;
        HT[i].rchild = *s2;
        HT[i].weight = HT[*s1].weight + HT[*s2].weight;
    }

/*
    printf("i  weight  parent  lchild  rchild\n");
    for(i = 1; i <= m; i++)
        printf("%-2d%5d%6d%7d%8d\n",i,HT[i].weight,HT[i].parent,HT[i].lchild,HT[i].rchild);
*/

    //从叶子到根逆向求每个字符的哈夫曼编码
    int c, f, start;
    char *cd = NULL;
    cd = (char*)malloc(n * sizeof(char));//临时保存逆序哈夫曼编码
    cd[n - 1] = '\0';
    for(i = 1; i <= n; ++i){
    //i是叶子节点
        start = n - 1;//编码结束符位置
        for(c = i, f = HT[i].parent; f != 0; c = f, f = HT[f].parent)
            if(HT[f].lchild == c)
                cd[--start] = '0';
            else
                cd[--start] = '1';
        HC[i] = (char*)malloc((n - start) * sizeof(char));//为第i个字符编码分配空间
        strcpy(HC[i], &cd[start]);//从cd复制编码（串）到HC
    }

    //释放工作空间
    free(cd);cd = NULL;
    free(s1);s1 = NULL;
    free(s2);s2 = NULL;
}

//输入字符串,返回字符串的长度
int InputWord(char *str, int len){
    char ch;
    int count = 0;
    while((ch = getchar()) != '\n'){
        count++;
        if(count >= len)
            str = (char*)realloc(str, sizeof(char) * (len++));
        str[count - 1] = ch;
    }
    str[count] = '\0';

    return count;
}

//统计部分，计算各字母权值,返回字母（即权值）的个数
int CountWeight(Letter *let, char *str, int count, int n){
    int i, j, num = 0;//n为默认不同字母的个数的初始值，num为实际不同字母的个数
    for(i = 0; i < n; i++)
        let[i].wei = 0;
    for(i = 0; i < count; i++){
        if(('a' <= str[i] && str[i] <= 'z') || (str[i] == ' ') || ('A' <= str[i] && str[i] <= 'Z')){
        //先判断是否小写再判断是否大写
            for(j = 0; j < num; j++)
                if(let[j].ch == str[i]){
                    let[j].wei++;
                    break;
                }
            if(j == num){
                let[j].ch = str[i];
                let[j].wei++;
                num++;
            }
        }
    }
    if(num < n)
        let = (Letter*)realloc(let, sizeof(Letter) * (num));
    return num;
}

//输入一段100—200字的英文短文，存入一文件a中。
void WriteText(char *str, int len){
    FILE *fp1 = NULL;
    if((fp1 = fopen("a.txt", "wb")) == NULL){
        printf("cannot open file\n");
        return;
    }
    if(fwrite(str,sizeof(char) * len,1,fp1)!=1)
        printf("file write error\n");
    fclose(fp1);
}

//用每个字母编码对原短文进行编码，码文存入文件b中。
int WriteCode(char *str, Letter *let, HuffmanCode HC, int num, int len){
    FILE *fp2 = NULL;
    int i,j;
    int n = 0;//文件中的编码的长度
    if((fp2 = fopen("b.txt", "wb")) == NULL){
        printf("cannot open file\n");
    }
    for(i = 0; i < len; i++)
        if(('a' <= str[i] && str[i] <= 'z') || (str[i] == ' ') || ('A' <= str[i] && str[i] <= 'Z'))
            for(j = 0; j < num; j++)
                if(str[i] == let[j].ch){
                    if(fputs(HC[j + 1],fp2) != 0)
                        printf("file write error\n");
                    else
                        n += strlen(HC[j + 1]);
                }

    fclose(fp2);
    return n + 1;//算上'\0'
}

//从文件b中读出编码
void ReadCode(char *s, int n){
    FILE *fp2;
    if((fp2 = fopen("b.txt","rb")) == NULL){
        printf("cannot open file\n");
        return;
    }
    fgets(s,n,fp2);//函数默认读入n-1个字符，最后自动添加'\0'，n已经预留了
    fclose(fp2);
}

//用Haffman树对b中码文进行译码，结果存入文件c中
void TranslateCode(char *s, Letter *let, HuffmanTree *HT, int num){
    FILE *fp3 = NULL;
    if((fp3 = fopen("c.txt", "wb")) == NULL){
        printf("cannot open file\n");
        return;
    }

    int i, j = 2 * num - 1;
    for(i = 0; s[i] != '\0'; i++){
        //思路：从哈夫曼树的根节点开始，根据读取的字符寻找下一个结点，当当前结点没有左右孩子，即找到叶子结点，存入文件
        if(s[i]=='0')
            j = HT[j].lchild;
        else
            j = HT[j].rchild;

        if(HT[j].lchild == 0 && HT[j].rchild == 0)
            if(fwrite(let + j - 1,sizeof(char),1,fp3)!=1)
                printf("file write error\n");
            else
                j = 2 * num - 1;
    }
    fclose(fp3);
}

int main(){
    int len = 1000;//英文短文长度的初始值
    int num = 80;//权值个数
    int i;
    char *str = (char*)malloc(len * sizeof(char));
    Letter *let = (Letter*)malloc(num * sizeof(Letter));

    HuffmanTree *HT;
    HuffmanCode HC;

    printf("Please input a sentence in English:\n");
    len = InputWord(str, len);
    num = CountWeight(let, str, len, num);
    while(len == 1 || num == 1){
        printf("Input Error! Please input >= 1 char!\n");
        len = InputWord(str, len);
        num = CountWeight(let, str, len, num);
    }

    WriteText(str, len);//存入文件a

    HC = (HuffmanCode)malloc((num + 1) * sizeof(char*));
    HT = (HuffmanTree*)malloc((2 * num) * sizeof(HTNode));//0号单元未用

    HuffmanCoding(HT, HC, let, num);

    printf("\nchar num  code\n");
    for(i = 0; i < num; i++){
        printf("%2c  :%2d   ",let[i].ch,let[i].wei);
        puts(HC[i + 1]);
    }

    int n = WriteCode(str, let, HC, num, len);
    char s[n];
    ReadCode(s, n);
    TranslateCode(s, let, HT, num);

    free(str);str = NULL;
    free(let);let = NULL;
    free(HC);HC = NULL;
    free(HT);HT = NULL;
    return 0;
}



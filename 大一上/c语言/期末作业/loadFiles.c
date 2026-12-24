void loadFiles(FILE* fp,FileData* fileData){
    fileData->para_count = 0; // 初始化段落数量计数为0
    char line[1000]; //每一行的文本
    int word_count = 0; //当前段落的单词数
    while(fgets(line,sizeof(line),fp)!=NULL){
        if (strlen(line) <= 1) { // 如果读取的行只包含换行符，增加段落数量计数
            fileData->para_count++;
        } else {
            for(int i=0;line[i];i++){
                if(ispunct(line[i])){
                    line[i]=' ';
                }
                else{
                    line[i]=tolower(line[i]);
                }
            }
            char* token=strtok(line," ");
            while(token != NULL){    //未到末尾
                // 将单词存储到fileData中
                strcpy(fileData->para[fileData->para_count].words[word_count], token);
                word_count++;
                token = strtok(NULL, " ");
                if (word_count == MAX_WORDS) { // 如果单词数量达到最大限制，增加段落数量计数
                    fileData->para_count++;
                    word_count = 0; // 重置单词计数
                }
            }
        }
    }
    if (word_count > 0) { // 处理最后一个段落
        fileData->para_count++;
    }
}


void loadFiles(FILE* fp, FileData* fileData){  
 fileData->para_count = 0; // 初始化段落计数器  
 char line[1000]; //每一行的文本  
 int word_count = 0; //当前段落的单词数  
 while(fgets(line, sizeof(line), fp) != NULL){ // 读取一行文本  
  for(int i = 0; line[i]; i++){ // 对每个字符进行处理  
   if(ispunct(line[i])){ // 如果字符是标点符号  
    line[i] = ' '; // 将标点符号替换为空格  
   } else {  
    line[i] = tolower(line[i]); // 将字符转换为小写字母  
   }  
  }  
  char* token = strtok(&line[0], " "); // 使用strtok处理空格分隔的单词  
  while(token != NULL){ // 如果没有到达字符串末尾  
   // 将单词存储到fileData中  
   strcpy(fileData->para[fileData->para_count].words[word_count], token);  
   word_count++; // 增加单词计数器  
   token = strtok(NULL, " "); // 继续查找下一个单词  
   if (word_count == MAX_WORDS){ // 如果达到了每段的单词限制，就结束这一段并开始新的一段  
    word_count = 0; // 重置单词计数器  
    fileData->para_count++; // 增加段落计数器  
   } else if (strchr(token, '\n') != NULL){ // 如果找到了换行符，结束这一段并开始新的一段  
    word_count = 0; // 重置单词计数器  
    fileData->para_count++; // 增加段落计数器  
   }  
  }  
 } // end while loop for fgets() function call  
} // end loadFiles function call  
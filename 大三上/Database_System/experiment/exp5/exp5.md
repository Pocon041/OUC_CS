```
姓名：陈中浩
学号：23020007009
专业年级：23网络空间安全
课程名：数据库系统
老师：刘艳艳
```





## 实验标题

openGauss 数据库开发调试工具的使用

## 实验目的

(1) 使用 gsql 数据库开发调试工具连接 openGauss 数据库,详细内容参见 说明手 册,记录实验过程,所有命令的执行均截图。

(2) 按照附件中的格式撰写实验报告,提交打印版和电子版实验报告。

## 实验步骤和结果

### gsql连接数据库

#### 确认连接信息

##### 切换到omm用户，登录数据库主节点

```bash
su - omm
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126134140042.png" alt="image-20251126134140042" style="zoom:50%;" />

##### 查询openGauss各实例情况

```bash
gs_om -t status --detail
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126134313497.png" alt="image-20251126134313497" style="zoom:50%;" />

获得数据库主节点实例的服务器IP地址为 192.168.0.101。数据库主节点数据路径为 “/gaussdb/data/db1”

##### 确认数据库主节点的端口号

在上一步查询到的数据路径下的 postgresql.conf查看端口信息

```bash
cat /gaussdb/data/db1/postgresql.conf | grep port
```

> 这里使用了管道符，“|” 前面的输出作为后面的输入

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126144403781.png" alt="image-20251126144403781" style="zoom:50%;" />

#### 本地连接数据库

##### 切换到omm用户

##### 启动数据库服务

```bash
gs_om -t start
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126144534307.png" alt="image-20251126144534307" style="zoom:50%;" />

##### 连接数据库

```bash
gsql -d postgres -p 26000 -r
```

![image-20251126144615719](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126144615719.png)

其中postgres为需要连接的数据库名称，26000为端口号

##### 退出数据库

```bash
\q
```

### gsql命令使用

#### 初步尝试

##### 切换到omm用户

##### 执行一条字符串命令

```bash
gsql -d postgres -p 26000 -c "\copyright"
```

执行一条显示版权信息的字符串命令

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145002977.png" alt="image-20251126145002977" style="zoom: 50%;" />

然后退出gsql环境

#### 使用文件作为命令源而不是交互式输入

##### 创建文件夹存放相关文档

```bash
mkdir /home/omm/openGauss
```

##### 创建文件，并写入可执行sql语句 “select * from pg_user;”

```bash
vi /home/omm/openGauss/mysql.sql
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145331746.png" alt="image-20251126145331746" style="zoom:50%;" />

##### 将该文件作为命令元并执行

```sql
gsql -d postgres -p 26000 -f /home/omm/openGauss/mysql.sql
```

![image-20251126145438769](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145438769.png)

##### 如果FILENAME 是 `-` 则从标准输入 读取

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145537989.png" alt="image-20251126145537989" style="zoom: 50%;" />

##### 退出数据库

#### 列出所有可用的数据库

```bash
gsql -d postgres -p 26000 -l
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145635361.png" alt="image-20251126145635361" style="zoom:67%;" />

其中 \l 中的 l 代表 list

#### 设置gsql变量NAME为VALUE

设置foo的值为bar

```bash
gsql -d postgres -p 26000 -v foo=bar
```

![image-20251126145829448](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126145829448.png)

#### 打印gsql版本信息

```bash
gsql -v
```

#### 使用文件作为输出源

##### 创建文件

```bash
touch /home/omm/openGauss/output.txt
```

##### 除了正常输出源之外，把所有查询输出记录到文件中

```bash
gsql -d postgres -p 26000 -L /home/omm/openGauss/output.txt
```

##### 在gsql中输入以下语句

```mysql
create table mytable(firstcol int);
insert into mytable values(100);
select * from mytable;
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126150438597.png" alt="image-20251126150438597" style="zoom:50%;" />

退出gsql环境

##### 查看ouput.txt文档中内容

```bash
cat /home/omm/openGauss/output.txt
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126150605921.png" alt="image-20251126150605921" style="zoom: 50%;" />

#### 将所有查询输入重定向到文件FILENAME

##### 创建文件

```bash
touch /home/omm/openGauss/outputOnly.txt
```

##### 执行如下命令

```bash
gsql -d postgres -p 26000 -o /home/omm/openGauss/outputOnly.txt
```

##### 输入以下语句

```mysql
drop table mytable;
create table mytable(firstcol int);
insert into mytable values(100);
select * from mytable;
\q
```

##### 查看文件内容

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126150923221.png" alt="image-20251126150923221" style="zoom:50%;" />

#### 安静模式

即执行的时候不会打印处额外信息   -q（quiet）

```bash
gsql -d postgres -p 26000 -q
```

#### 单行运行模式

每个命令都由换行符结束，不用再加分号了

```bash
gsql -d postgres -p 26000 -q
```

#### 编辑模式

##### 开启在客户端操作中可以进行编辑的模式

```bash
gsql -d postgres -p 26000 -r
```

##### 输入以下语句

```
select * from t_test;
```

##### 写完不要回车，光标在最后闪烁

##### 向左移动光标到`*` ，并将其修改为firstcol　

##### 退出数据库连接

#### 远程使用用户名和密码连接数据库

##### 登录客户端主机，使用以下命令远程登录数据库

```
gs_guc set -N all -I all -h "host all czh 119.3.177.55/32 sha256"

gs_guc set -N all -I all -h "host all czh 10.140.245.123/32 sha256"
```

> 使用ipconfig查看本地地址
>
> ![image-20251126151445968](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126151445968.png)





### gsql元命令使用

#### 打印当前查询缓冲区到标准输出

##### 创建outputSQL.txt文件

```bash
touch /home/omm/openGauss/outputSQL.txt
```

##### 连接数据库

```bash
gsql -d postgres -p 26000 -r
```

##### 输入以下语句

```sql
select * from pg_roles;
\w /home/omm/openGauss/outputSQL.txt
\q
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126151911300.png" alt="image-20251126151911300" style="zoom:50%;" />

##### 打开输出文件

```bash
cat /home/omm/openGauss/outputSQL.txt
```

![image-20251126151942163](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126151942163.png)

#### 导入数据

##### 连接数据库

```bash
gsql -d postgres -p 26000 -r
```

##### 创建目标表

```sql
create table a(a int);
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152048096.png" alt="image-20251126152048096" style="zoom:50%;" />

##### 导入数据，从stdin 拷贝数据到目标表 a

```sql
\copy a from stdin;
```

![image-20251126152121871](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152121871.png)

输入  `\.` 停止输入

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152258857.png" alt="image-20251126152258857" style="zoom:50%;" />

##### 查询导入目标表 a 的数据

```sql
select * from a;
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152250338.png" alt="image-20251126152250338" style="zoom:50%;" />

##### 从本地文件拷贝数据到目标表 a ，创建文件 /home/omm/openGauss/2.csv

```bash
vi /home/omm/openGauss/2.csv
```

内容为

```csv
4
5
```

##### 连接数据库，将数据拷贝到目标表

```bash
gsql -d postgres -p 26000 -r
\copy a FROM '/home/omm//openGauss/2.csv' WITH (delimiter',',IGNORE_EXTRA_DATA 'on');
```

##### 查询导入目标表a的数据

```sql
SELECT * FROM a;
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152552096.png" alt="image-20251126152552096" style="zoom: 67%;" />

#### 查询表空间

```sql
\db
```

<img src="../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152626101.png" alt="image-20251126152626101" style="zoom:50%;" />

#### 查询表属性

##### 创建表 customer_t1

```sql
DROP TABLE IF EXISTS customer_t1;
CREATE TABLE customer_t1
(
    c_customer_sk   integer,
    c_customer_id   char(5),
    c_first_name   char(6),
    c_last_name   char(8)
);
```

##### 查询表属性

```bash
\d+;
```

![image-20251126152858222](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152858222.png)

##### 查询表 customer_t1 的属性

```bash
\d+ customer_t1;
```

![image-20251126152917934](../../../../AppData/Roaming/Typora/typora-user-images/image-20251126152917934.png)







### 





## 所遇问题和解决方案

- Data Studio客户端工具无法连接登录



- 其他按照手册操作无问题
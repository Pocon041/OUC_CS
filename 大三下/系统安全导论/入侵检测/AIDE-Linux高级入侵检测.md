# AIDE-Linux 高级入侵检测

## 预备知识

AIDE的概述

   AIDE(Adevanced Intrusion Detection Environment,高级入侵检测环境)是一个入侵检测工具，主要用途是检查文本的完整性。　

   AIDE能够构造一个指定文档的数据库，他使用aide.conf作为其配置文档。AIDE数据库能够保存文档的各种属性，包括：权限(permission)、索引节点序号(inode number)、所属用户(user)、所属用户组(group)、文档大小、最后修改时间(mtime)、创建时间(ctime)、最后访问时间(atime)、增加的大小连同连接数。AIDE还能够使用下列算法：sha1、md5、rmd160、tiger，以密文形式建立每个文档的校验码或散列号。

常见的入侵检测软件：

   1、tripwire--操作比较复杂

   2、aide--用以代替tripwire的一款新产品

  

文件系统入侵检测的原理：

   1、当系统处于健康状态时，把系统所有的文件做各种指纹的检验，得出一个检验基准数据库。

   2、不是所有的文件都需要保存指纹，临时文件（/var/log | /tmp | /var/tmp | /proc | /sys | /dev/shm...）不保存

   3、需要检验文件是否被更改，只需要把基准数据对应指纹值做对比，就可以得知哪些文件被更改过。

   4、每天把检验的结果以邮件或者其它方式发送管理员

相关课程：

   《Linux系统安全审计》http://yijinglab.com//expc.do?ec=fba54f77-dce1-44c6-bb3a-cdaf5b82e39a

   《Linux计划任务》http://yijinglab.com//expc.do?ec=ECID172.19.104.182014120311225100001

## 实验目的

1）配置AIDE

2）初始化与测试

3）发送报告

## 实验环境

操作系统Centos7

IP随机

所用软件：AIDE

### 实验内容

### 实验步骤一

配置AIDE

1、安装AIDE及其他必要软件包（实验环境已经安装好）

   在CentOS 7上安装AIDE非常简单，使用的命令如下：

   yum install epel-release -y //添加EPEL源

   yum install aide -y //安装AIDE

   如果你想自己编译安装，可以在官网下载相应的源码包，进行编译安装，下载地址：https://sourceforge.net/projects/aide/files/

   编译安装还需要同时安装如下软件：mhash扩展库，libiconv库，libgcc

2、配置AIDE

   接下来的步骤是配置aide.conf。 aide.conf 配置文件的格式是非常简单的

   cp /etc/aide.conf /etc/aide.conf.bk

   先来看看配置文件的组成：

   <img src="C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622152735593.png" alt="image-20260622152735593" style="zoom:50%;" />

   分为三个部分来看，首先看第一部分

   ![image-20260622152752975](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622152752975.png)

​    DBDIR 为基准数据库目录

   database=file:@@{DBDIR}/aide.db.gz ：基准数据库文件

   database_out=file:@@{DBDIR}/aide.db.new.gz：更新数据库文件

   第二部分：

   ![image-20260622152819074](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622152819074.png)

   这里指的是规则，语法为 ：rulename = 具体的规则选项

   具体为：

>    p: permissions 代表存取权限
>
> 　  i: inode 代表文件?引节点
>
> 　  n: number of links 代表文件链接?
>
> 　  u: user 代表拥有文件的使用者
>
> 　  g: group 代表拥有文件的使用者群组
>
> 　  s: size 代表文件大小
>
>   　b: block count 代表文件区段计算
>
>   　m: mtime 代表文件最后修改时间
>
> 　  a: atime 代表文件最后存取时间
>
> 　  c: ctime 代表文件建?时间
>
> 　  S: check for growing size 代表检查文件大小的变动程?
>
> 　  md5: md5 checksum 代表md5杂凑函?算法
>
> 　  sha1: sha1 checksum 代表sha1杂凑函?算法
>
> 　  rmd160: rmd160 checksum 代表md160杂凑函?算法
>
> 　  tiger: tiger checksum 代表tiger杂凑函?算法
>
> 　  R: p+i+n+u+g+s+m+c+md5 R参数代表同时设定这9个参数
>
>    L: p+i+n+u+g L参数代表同时设定这5个参数
>
>    E: Empty group 代表空数组
>
>    \>: Growing logfilep+u+g+i+n+S代表变动的log档检查参数
>
>    haval: havalchecksum代表hava1杂凑函?算法
>
>    gost: gostchecksum代表gost杂凑函?算法
>
>    crc32: crc32 checksum代表crc23杂凑函?算法

   第三部分：

   ![image-20260622152839356](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622152839356.png)

   这部分的含义是指定哪些文件或目录被监控，规则是什么。！开头的表示被排除监控的文件或目录。

   这里我们只需要将测试目录配置进去就行，实验中所用的测试目录为/aideCheckTest ，指定规则为 NORMAL

   

### 实验步骤二

初始化与测试

1、首先在测试目录中放置一些测试文件

   ![image-20260622152928147](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622152928147.png)

2、初始化监控数据库（需要一点时间）

   /usr/sbin/aide -c /etc/aide.conf -i

   ![image-20260622153049108](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153049108.png)

   

   把初始化的数据库当做基准数据库：

   cp /var/lib/aide/aide.db.new.gz /var/lib/aide/aide.db.gz

   ![image-20260622153134226](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153134226.png)

   首先我们使用 aide -C 命令来检查一次文件改动

   ![image-20260622153235442](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153235442.png)

   提示我们没有改动。

   接下来测试AIDE能否发现文件更改

   我们分别对测试目录进行文件复制，删除，和增加等操作

   ![image-20260622153354268](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153354268.png)

   再次使用 aide -C 来检查一次：

   ![image-20260622153449531](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153449531.png)

   

   从上图我们可以很清楚的看到，我们增加了什么文件，删除了哪一个文件，哪一个文件被更改了。被更改的文件更改之前的状态和更改之后的状态都很清晰的列出来了。

   如果这些改变是合法的，则需要更新基准数据库。使用以下指令

   aide -u //更新改动到数据库（更新/var/lib/aide/aide.db.new.gz文件）

   cp /var/lib/aide/aide.db.new.gz /var/lib/aide/aide.db.gz //覆盖替换旧的数据库

   ![image-20260622153550604](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153550604.png)

### 实验步骤三

发送报告

   调用系统上的mail 就能将报告发给管理员。

   /usr/sbin/aide -c /etc/aide.conf --check |mail -s "test aide" root@localhost

   ![image-20260622153712948](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622153712948.png)

   定期运行aide检查，可以利用cron 指定aide定期检查并发送给管理员。

   比如制定aide每晚 23 点55分时运行检查，就可以执行如下命令添加任务：

   输入 crontab -e  进入编辑模式，按 i 编辑，添加如下参数：

   55 23 * * * /usr/sbin/aide -c /etc/aide.conf

   ![image-20260622154018269](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622154018269.png)

   保存退出。（同vi编辑器操作）

   当然你也可以添加上发送给管理员的命令

   55 23 * * * /usr/sbin/aide -c /etc/aide.conf | mail -s “server_aide_report” root@localhost>/dev/null 2

   查看任务：

![image-20260622154100471](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622154100471.png)

## 分析与思考

#### 1、除了AIDE之外，Linux上还有哪些用于检查和维护系统上文件和目录完整性的工具？

- **Tripwire**：经典完整性检测工具，记录文件哈希、权限、属主等变化。

- **Samhain**：支持集中式完整性监控，也可检测 rootkit 痕迹。

- **OSSEC / Wazuh**：主机入侵检测系统，包含文件完整性监控功能。

- **Linux IMA/EVM**：内核级完整性度量与校验机制，偏安全加固场景。

- **rpm -V**：在 RHEL/CentOS/Fedora 上校验已安装软件包文件是否被修改。

- **debsums / dpkg --verify**：在 Debian/Ubuntu 上校验软件包文件完整性。

- **AFICK**：类似 AIDE/Tripwire 的文件完整性检查工具。
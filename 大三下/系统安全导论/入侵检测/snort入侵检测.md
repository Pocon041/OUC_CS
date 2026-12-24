# snort入侵检测基础

## 预备知识

入侵检测是指对入侵行为的发现、报警和响应，它通过对计算机网络或计算机系统中的若干关键点收集信息并对其进行分析，从中发现网络或系统中是否有违反安全策略的行为和被攻击的迹象。入侵检测系统（Intrusion Detection System，简称“IDS”）是一种对网络传输进行即时监视，在发现可疑传输时发出警报或者采取主动反应措施的网络安全设备。它与其他网络安全设备的不同之处便在于，IDS是一种积极主动的安全防护技术。

入侵检测的功能主要体现在以下几个方面：

1）监视并分析用户和系统的活动

2）核查系统配置和漏洞

3）识别已知的攻击行为并报警

4）统计分析异常行为

5）评估系统关键资源和数据文件的完整性

6）操作系统的审计跟踪管理并识别违反安全策略的用户行为

从技术上，入侵检测可以分为两类：

1）基于特征标识检测（signature-based）

对于基于特征的检测技术来说，首先要定义违背安全策略的事件的特征，如网络数据包的某些头信息。检测主要判别这类特征是否在所收集到的数据中出现。此方法非常类似杀毒软件。

2）基于异常情况检测（anomaly-based）

而基于异常的检测技术则是先定义一组系统“正常”情况的数值，如CPU利用率、内存利用率、文件校验和等（这类数据可以人为定义，也可以通过观察系统、并用统计的办法得出），然后将系统运行时的数值与所定义的“正常”情况比较，得出是否有被攻击的迹象。这种检测方式的核心在于如何定义所谓的“正常”情况。

#### Snort简介

Snort是一个强大的轻量级的网络入侵检测系统，它具有实时数据流量分析和日志IP网络数据包的能力，能够进行协议分析，对内容搜索或者匹配。它是一个基于特征检测的入侵检测系统。

Snort有三种工作模式：嗅探器、数据包记录器、网络入侵检测系统。

嗅探器模式：仅仅是从网络上读取数据包并作为连续不断的流显示在终端上。

数据包记录器模式：把数据包记录到硬盘上。

网路入侵检测模式：是最复杂的，而且是可配置的。我们可以让snort分析网络数据流以匹配用户定义的一些规则，并根据检测结果采取一定的动作。


在使用Snort时，会自动将网卡设置成混杂模式。

实验目的
理解入侵检测的作用和原理，掌握Snort入侵检测规则格式。

## 实验环境

攻击机(Server)：Kali

目标机(Target)：Centos

工具(Tools)：Snort、daq、PING

## 实验内容

### 实验步骤一

任务描述：了解snort的基本安装配置

1. snort安装步骤


snort安装使用

1）下载并解压安装包

wget http://172.16.1.254/tools/snort-ids-install.zip

unzip snort-ids-install.zip

tar -zxf snort-2.9.18.1.tar.gz

tar -zxf daq-2.0.7.tar.gz

tar -zxf snortrules-snapshot-29181.tar.gz

2）安装daq

首先安装daq所依赖的开发包：

apt-get install -y flex bison libpcap-dev

可能会报错，依赖包安装，缺少哪个依赖包，安装哪个即可。

然后编译安装daq：

cd daq-2.0.7/

./configure && make && make install

3）安装snort

首先安装snort所依赖的软件包：

apt-get install -y libpcre3-dev libdumbnet-dev zlib1g-dev libdaq-dev

然后编译安装snort：

cd snort-2.9.18.1/

./configure -disable-open-appid && make && make install

注意：因实验机器内无网络，因此无法操作以上安装步骤，仅供大家在自己的环境中安装时参考。

实验环境中snort已经安装完毕，snort安装目录：/root/Desktop/snort-2.9.18.1/

2. snort配置


要能正常使用snort的相关功能，还需我们进行以下操作：

1）进入实验机后，打开terminal终端，切换操作目录为Desktop桌面，在桌面有两个压缩包和一个文件夹：

cd /root/Desktop/

![image-20260622155508440](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622155508440.png)



2）配置snort规则

解压snort规则文件压缩包：

mkdir snortrules

tar zxf snortrules-snapshot-29181.tar.gz -C snortrules

把snortrules下的文件替换到snort安装目录：

cp -r snortrules/* snort-2.9.18.1/



![image-20260622155619375](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622155619375.png)
3)修改snort配置文件

更改snort规则配置文件中规则文件路径（RULE_PATH），在snort.conf文件的第104行：

切换到snort安装目录：

cd /root/Desktop/snort-2.9.18.1/

使用leafpad打开snort.conf文件：

leafpad etc/snort.conf

修改第104行为：

var RULE_PATH /root/Desktop/snort-2.9.18.1/rules

![image-20260622155814665](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622155814665.png)


修改第321~323行为：

webroot no

\#decompress_swf { deflate lzma } \

\#decompress_pdf { deflate }

4）创建snort默认日志文件夹

mkdir /var/log/snort/

![image-20260622160021163](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160021163.png)

3. 验证snort安装

![image-20260622160041928](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160041928.png)



### 实验步骤二

任务描述：了解并使用Snort嗅探器模式

所谓的嗅探器模式就是snort从网络上读出数据包然后显示在你的控制台上。首先，我们从最基本的用法入手。如果你只要把TCP/IP包头信息打印在屏幕上，只需要输入下面的命令：

snort -v

![image-20260622160214040](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160214040.png)


使用这个命令将使snort只输出IP和TCP/UDP/ICMP的包头信息。

如果你要看到应用层的数据，可以使用：

snort -vd

这条命令使snort在输出包头信息的同时显示包的数据信息。

如果你还要显示数据链路层的信息，就使用下面的命令：

snort -vde

![image-20260622160234939](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160234939.png)


注意这些选项开关还可以分开写或者任意结合在一块。例如：下面的命令就和上面最后的一条命令等价：

snort -d -v -e

### 实验步骤三

任务描述：了解并使用Snort数据包记录器工作模式

如果要把所有的包记录到硬盘上，你需要指定一个日志目录，snort就会自动记录数据包：

注意：Ctrl + c，停止记录

mkdir logs

snort -dev -l logs

![image-20260622160321710](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160321710.png)


当然，logs目录必须存在，否则snort就会报告错误信息并退出，如果不存在logs目录，可通过mkdir命令创建。当snort在这种模式下运行，它会记录所有看到的包将其放到指定logs目录下的文件中。

为了只对本地网络进行日志记录，你需要给出本地网络：

snort -dev -l logs -h 10.1.1.0/24

![image-20260622160411226](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160411226.png)


这个命令告诉snort把进入C类网络10.1.1.0/24的所有包的数据链路、TCP/IP以及应用层的数据记录到目录logs中以snort.log.（时间戳）为文件名的数据文件。

你可以使用任何支持tcpdump二进制格式的嗅探器程序从这个文件中读出数据包，例如： tcpdump或者Ethereal。使用-r功能开关，也能使snort读出包的数据。snort在所有运行模式下都能够处理tcpdump格式的文件。例如：如果你想在嗅探器模式下把一个tcpdump格式的二进制文件中的包打印到屏幕上，可以输入下面的命令：

snort -r logs/snort.log.1636612831

![image-20260622160437513](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160437513.png)


在日志包和入侵检测模式下，通过BPF（BSD Packet Filter）接口，你可以使用许多方式维护日志文件中的数据。例如，你只想从日志文件中提取TCP包，只需要输入下面的命令行：

snort -r logs/snort.log.1636612831 tcp

![image-20260622160653377](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160653377.png)



### 实验步骤四

任务描述：学习使用snort网络入侵检测系统

1. 基本使用


snort最重要的用途还是作为网络入侵检测系统（NIDS），使用下面命令行可以启动这种模式：

snort -dev -l logs -h 10.1.1.0/24 -c etc/snort.conf

以上命令执行后，所有数据包都会持续输出在终端上，当使用Ctrl + c快捷键时，可以停止运行。

![image-20260622160730996](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622160730996.png)

注意：如果你想长期使用snort作为自己的入侵检测系统，最好不要使用-v选项。因为使用这个选项，会使snort向屏幕上输出一些信息，会大大降低snort的处理速度，从而在向显示器输出的过程中丢弃一些包。

此外，在绝大多数情况下，也没有必要记录数据链路层的包头，所以-e选项也可以不用：

snort -d -l logs -h 10.1.1.0/24 -c etc/snort.conf

这是使用snort作为网络入侵检测系统最基本的形式，日志中符合规则的包，以ASCII形式保存在有层次的目录结构中。

snort.conf是规则集文件。snort会对每个包和规则集进行匹配，发现这样的包就采取相应的行动。如果你不指定输出目录，snort就输出到/var/log/snort目录。

![image-20260622161841976](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622161841976.png)



2. 输出选项


在NIDS模式下，有很多的方式来配置snort的输出。在默认情况下，snort以ASCII格式记录日志，使用full报警机制。如果使用full报警机制，snort会在包头之后打印报警消息。如果你不需要日志包，可以使用-N选项。

snort有6种报警机制：full、fast、socket、syslog、smb(winpopup)和none。其中有4个可以在命令行状态下使用-A选项设置。这4个是：

-Afast：报警信息包括：一个时间戳(timestamp)、报警消息、源/目的IP地址和端口。

-Afull：是默认的报警模式。

-Aunsock：把报警发送到一个UNIX套接字，需要有一个程序进行监听，这样可以实现实时报警。

-Anone：关闭报警机制。

下面以一个简单例子来对比一下报警信息输出

1）编辑local.rules文件，写入检测规则

leafpad rules/local.rules

alert icmp any any <> $HOME_NET any (logto:"task1";msg:"---ICMP ping---"; sid:100000001)

检测规则简单解释：检测到任何ICMP协议包，都输出消息"---ICMP ping---"。

注意：下个实验，我们会详细学习snort检测规则组成及其编写，这里就不过多解释。




2）启动snort，指定为fast模式

snort -d -l logs -c etc/snort.conf -A fast

![image-20260622161924138](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622161924138.png)


3）监控报警日志信息，并在另一台机器（client）上执行ping操作，查看报警信息

tail -f logs/alert

ping 10.1.1.100 -c 2

![image-20260622162032099](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622162032099.png)


4）启动snort，指定为full模式，监控报警日志信息，并在另一台机器（client）上执行ping操作，查看并对比报警信息

snort -d -l logs -c etc/snort.conf -A full

![image-20260622162100557](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20260622162100557.png)
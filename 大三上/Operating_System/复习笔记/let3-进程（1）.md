## 进程同步
### **硬件同步**
### **信号量机制**
#### 整形信号量
将自加自减变为原子操作，这样汇编语句不会交替执行
优点：简单
缺点：当S＜0会不停检查，不符合让权等待原则



#### 记录型信息量

整形信号量需要一直检查是否能够让阻塞的激活，主要原因是阻塞的进程没有被很好的管理起来，我们不知道阻塞的情况

所以为了解决这个不让权等待问题，我们将阻塞的进程使用队列这个数据结构管理起来。于是信号量就有了两个数据成员：资源数目和等待进程队列

```bash
type semaphore  = record
	value ：integer；       //资源数目
	L : list of process;   //等待进程队列
end;
```
##### wait操作

```bash
var S; semaphore
begin
	S.value = S.value - 1;
	//如果资源分配完毕
	//自我阻塞，并进入队列
	//S.L进行等待
	if S.value<0 then block(S.L)
end;
```

1. value－1
2. 如果value<0, 阻塞（block原语）

##### signal操作

```
var S; semaphore
begin
	S.value = S.value + 1;
	//如果资源分配完毕
	//自我阻塞，并进入队列
	//S.L进行等待
	if S.value<=0 then wakeup(S.L)
end;
```

**<font color='red'>当S.value<0时，|S.value|表示被阻塞进程的数目</font>**

1. value＋1
2. 如果value<=0, 唤醒一个进程（wakeup原语）
value<0表示阻塞的进程数目

##### 缺点

**会造成进程的死锁**

考虑以下情况

```python
'''
进程A、B访问共享数据D和E，为D和E各设一个互斥信号量Dmutex和Emutex，都=1
'''

'''A阻塞'''
wait(Dmutex);
wait(Emutex)

'''B阻塞'''
wait(Emutex)
wait(Dmutex)
```

先执行A.1，此时Dmutex=0。接着执行B.1，此时Emutex=0。然后A.2和B.2都无法执行，都卡住了自己，从而死锁。



#### AND型信号量

考虑为什么会发生死锁，是因为在多种共享资源的情况下，一个进程的信号量可能依赖于另外一个进程，记录型信号量导致在一个进程进行到一半的时候才发先有问题。为了解决这个问题，我们**一次性分配进程执行中所需要的全部资源。要么全分配，要么一个也不分配。**

##### Swait

```bash
Swait(S1, ... , Sn):
	if S1>=1 and ... and Sn>=1
	then
		for i=1 to n do
			Si = si -1;
    	end for
    else
    	//将进程阻塞，放入第一个发现si<1的等待队列中
    end if;
end;
```

1. 遍历资源，自减少value
2. 如果有value<=0, block

##### Ssignal

```bash
Ssignal(S1, ..., Sn):
	for i=1 to n do 
		Si = Si + 1;
    end for;
end;
```

1. 所有资源value+1即可，**无需判断**

##### 缺点

- 能解决一次分配多类资源，但是不能解决一次分配多个（同类）资源（会被分成n次同个资源）。
- 不能预留资源（达到下限就不分配）



#### 信号量集

1. 分配之前，测试该资源的数量，大于下限值才分配
2. **参数除了信号量`S`，还有需求量`d`，和下限`t`**

##### Swait

```bash
Swait(S1, t1, d1,
	  s2, t2, d2...
	  sn, tn ,dn)：
	if Si >= ti and ... and Sn>=tn
	then
		for i=1 to n do
    		Si = Si - di
        end for;
    else
    	//将进程阻塞，放入第一个发现si<ti的等待队列中
    end if;
end;
```

##### Ssignal

```
Ssignal(S1 ,d1,
		S2, d2,...
		Sn, dn
		):
	for i=1 to n do
		Si = Si + di
    end for;
end;
```



> 需要判断Si - di >= ti 吗？如果不需要为什么？

##### 几种特殊使用

- ##### Swait(S, d, d)

​	只有一个信号量，每次分d份资源，当资源数少于d时，不给分配

- ##### Swait(S, 1, 1)

​	退化成一般记录型信号量（S>0）或互斥型（S=0）信号量 —— 实现进程互斥

- ##### Swait(S, 1, 0)

​	进程并不需要资源，但需要判断。作为一个开关 —— 实现进程协调

#### 信号量的应用

##### 实现进程互斥

```bash
var mutex:semaphore = 1;

PA()repeat{
	wait(mutex)
	...
	signal(mutex)
}until false;

PB()repeat{
	wait(mutex)
	...
	signal(mutex)
}until false;
```

wait和signal在同一进程
互斥信号量（mutex）
访问一个临界资源：
1. 初始值为1，用于控制进程的访问
2. 将各进程访问临界资源的代码放到wait和signal之间
> wait和signal一般要成对操作。缺少wait系统混乱，缺少signal进程堵塞无法唤醒

访问有限个临界资源：
1. 设置初始值为资源数目
2. 用wait和signal框起来

##### 实现进程协调
wait和signal在不同进程中厚
###### 实现前驱关系

```bash
mutex = 0;

----P1----
S1;
signal(mutex)

----P2____
wait(mutex)
S2;
```

假设S1在S2之前执行：
1. 设置信号量mutex=0
2. S1完成之后signal
3. S2开始之前wait

更为复杂的前驱关系：
1. 为所有前驱关系（有向边）设置信号量=0
2. ...



## 管程

### 产生
信号量的操作分散在各个进程中，不利于修改和维护

### 定义
一个数据结构和能被并发进程所执行的一组操作，这组操作能同步进程和改变管程中的数据
- 管程的基本思想是封装
> 管程类似与类，有属性和方法。需要初始化

### 特点

模块化
抽象数据类型：有数据和方法
信息掩蔽：私有变量

### 条件变量

- 为实现进程同步，管程使用wait，signal
- 为区分阻塞原因，管程使用条件变量
条件变量是一种特殊的数据类型，var c ：condition；
对于条件变量可以使用signal和wait

c.wait：将被阻塞的进程放入与条件变量c关联的阻塞队列中


c.signal：唤醒与条件变量c关联的阻塞队列的第一个进程。没有进程则不做操作


- 信号量表示资源的数量，是个计数器，而条件变量仅仅是个状态
- 管程中的wait必须在signal之前
- 管程是编程语言的概念，需要编译器的支持（C不支持管程）




## 经典进程同步问题

### 生产者－消费者问题

问题类型：互斥问题
临界资源：仓库
约束条件：传送带满，生产者阻塞；传送带空，消费者阻塞

#### 信号量定义
mutex ＝ 1
empty ＝ 缓冲区大小（n）：只要empty>0就能向里放
full ＝ 缓冲区商品个数（0）：只要full>0就能从里取


> 只使用一个信号量来记录counter的话，当counter＝临界情况时，会进入忙等状态

#### 使用记录型信号量的解决方案：
生产者：
```
begin
	repeat
		wait(empty);
		
		wait(mutex);
			buffer[in] = nextp;
			in = (in + 1) mod n
		signal(mutex);
		
		signal(full);	
	until false;
end
```
消费者：先wait(full)再signal(empty)

> mutex操作的位置不能随意更改位置。不然会发生死锁
> 也就是说，要先获取资源，再进入临界区

#### 使用AND型信号量的解决方案：
```
Swait(empty,mutex)

Ssignal(full,mutex)
```

#### 使用管程的解决方案
- 定义两个过程：put(item) , get(item)
- 使用整形变量count来记录缓存区中产品的数量。count<=0时要消费者等待，count>=n时生产者等待
定义管程如下：
```
type pc = monitor
	var in,out,count : integer
	buffer : array[0,...,n-1] of item
	notfull,notempty : condition;
	//当然也可以设置边界条件变量 empty和full，这个时候条件判断为count＝0 或 count＝n时设置wait，count＝1或者count＝n-1的时候设置signal
	
	procedure construct
		begin
			in,out,count = 0;
		end;
	
	procedure put(item)
		begin
			if count>n then notfull.wait;
			buffer[in] = item;
			in = (in+1) mod n;
			count = count + 1;
			if notempty.queue then notempty.signal;   //提醒消费者队列，有没有排队取                                                          货的人
		end;
		
	procedure get(item)
		begin
			if count<=0 then notempty.wait;
			item = buffer[out];
			out = (out+1) mod n;
			count = count - 1;
			if notfull.queue then notfull.signal
		end;
		
	procedure remove(item)
		begin
			if count=0 then empty.wait;
			item = buffer[out];
			out = (out+1) mod n;
			count = count - 1;
			if count = N-1 then full.signal;
		end
		
// 生产者
begin
	repeat
		生产一个产品;
		put(item);
	until false;
end;

// 消费者
begin 
	repeat
		消费一个产品;
		get(item);
	until false;
end;
```

### 哲学家进餐问题

### 读者－写者问题
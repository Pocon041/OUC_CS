## 实验标题

lab2-Linux进程控制 _wait()和exit()

## 实验目的

- 了解进程与程序的区别，加深对进程概念的理解；
- 进一步认识进程并发执行的原理，理解进程并发执行的特点，区别进程并发执行与顺序执行；
- 分析进程争用临界资源的现象，学习解决进程互斥的方法；
- 学习wait()和waitpid()的函数使用原理和范例。
- 学习exit()函数使用原理和范例。

## 实验内容和结果

### wait()

```c
# include <stdlib.h>
# include <unistd.h>
# include <sys/types.h>
# include <sys/wait.h>
# include <stdio.h>
# include <stdlib.h>
void main()
{
  pid_t pid;
  int status,i;
  if(fork()==0)
  {
    printf("This is the child process and pid =%d\n", getpid());
    exit(5);
  }
  else{
    sleep(1);
    printf("This is the parent process ,wait for child...\n");
    pid = wait(&status);
    i = WEXITSTATUS(status);
    printf("child's pid =%d exit and status=%d\n",pid,i);
  }
}
```

#### 结果

<img src="../../AppData/Roaming/Typora/typora-user-images/image-20251229094830969.png" alt="image-20251229094830969" style="zoom:67%;" />

#### 分析

> wait()会暂时停止目前进程的执行，直到有信号来到或子进程结束
>
> 参数status是指向int的指针，用来表示进程退出的状态。
>
> WEXITSTATUS(status)用于提取子进程的返回值。

在这里，我们创建子进程，打印pid后以状态“5”退出，此时子进程结束。

接着我们回到父进程，我们先sleep(1)确保子进程先运行，然后等待子进程运行结束。这个时候，子进程将退出的状态码打包存入status变量中，父进程通过wait函数得到子进程的status，同时清除子进程，并通过WEXITSTATUS得到子进程的返回的status值，也就是5。



### waitpid

```c
/* waitpid.c */
# include <stdio.h>
# include <sys/types.h>
# include <sys/wait.h>
# include <unistd.h>
# include <stdlib.h>

int main()
{
	pid_t pc, pr;
		
	pc=fork();
	if(pc<0)		/* 如果fork出错 */
		printf("Error occured on forking.\n");
	else if(pc==0){		/* 如果是子进程 */
		sleep(10);	/* 睡眠10秒 */
		exit(0);
	}
	/* 如果是父进程 */
	do{
		pr=waitpid(pc, NULL, WNOHANG);	/* 使用了WNOHANG参数，waitpid不会在这里等待 */
		if(pr==0){			/* 如果没有收集到子进程 */
			printf("No child exited\n");
			sleep(1);
		}
	}while(pr==0);				/* 没有收集到子进程，就回去继续尝试 */
	if(pr==pc)
		printf("successfully get child %d\n", pr);
	else
		printf("some error occured\n");
}
```



> waitpid(pid, options)。
>
> 其中pid>0，只等待ID=pid的进程；=0，等待同一进程组中的任何子进程；pid=-1，等待任何一个子进程退出；pid<-1，等待一指定进程组中的任何子进程。
>
> 对于option有三个。WNOHANG 立即请求状态信息，如果有合适的子进程可以立即获得状态信息，waitpit()将返回该信息，否则返回错误代码。WUNTRACED报告已停止和已终止的子进程/WIFSTOPPED允许进程区分已停止的进程和已终止的进程

#### 结果

<img src="../../AppData/Roaming/Typora/typora-user-images/image-20251229141145280.png" alt="image-20251229141145280" style="zoom:67%;" />

#### 分析

父进程先创建一个子进程，子进程处于sleep状态，持续10s。这个时候父进程执行waitpit，因为设置了WNOHANG，函数立即返回0。所以父进程打印 ‘No child exited’，然后1s后再次进入循环，共进行10次，也如结果所示打印了十次字符串。

10s后，子进程结束，变成僵尸进程等待回收，然后父进程执行waitpid后返回值为子进程的PID，跳出循环。

最后父进程打印子进程PID后程序结束



### exit vs _exit

```c
/* exit1.c */
# include <stdio.h>
# include <stdlib.h>
int main()
{
	printf("output begin\n");
	printf("content in buffer");
	exit(0);
}
```



```c
/* _exit1.c */
# include <stdio.h>
# include <unistd.h>
int main()
{
	printf("output begin\n");
	printf("content in buffer");
	_exit(0);
}
```



#### 结果

<img src="../../AppData/Roaming/Typora/typora-user-images/image-20251229142827282.png" alt="image-20251229142827282" style="zoom:67%;" />

#### 分析

可以发现，使用exit()函数打印出了两条内容，而_exit()函数只打印除了第一条带`‘\n’`的内容。

原因如下：

`exit()`是C标准库提供的函数。在程序退出之前，它会刷新缓冲区、调用清理函数、关闭流后再调用系统调用把控制权交给内核。其中刷新缓冲区的时候，它会检查所有打开的标准输出流，并将缓冲区里还没来得及打印的数据写出到终端。

`_exit()`是系统调用，直接向操作系统内核发出指令，内核直接回收进程。

而对于`printf`函数，其默认是行缓冲的。 `\n` 会立即触发缓冲区刷新，内容显示在屏幕上。

所以，简单来说，exit() 相比 _exit()来说，多了一步`fflush(stdout);` 。我们尝试手动在`\_exit()`后添加上这一行代码，看看会不会完全打印

<img src="../../AppData/Roaming/Typora/typora-user-images/image-20251229144112996.png" alt="image-20251229144112996" style="zoom: 50%;" />

发现确实是这个原因，程序完全运行了。

我们查看其汇编代码，基本上是一样的，唯一区别在于调用的`exit`函数

```
# exit
.text:00000000000011B3                 call    _exit
# _exit
.text:00000000000011B3                 call    __exit
```

我们进一步查看glibc中两个函数的源码

##### exit()函数源码（伪）

```c
void exit (int status) {
  // 1. 执行所有通过 atexit() 或 on_exit() 注册的清理函数
  __run_exit_handlers (status, &__exit_funcs, true, true);

  // 2. 刷新并关闭所有的标准 I/O 流 (FILE *)
  // 这就是为什么 "content in buffer" 会在这里被打印出来
  _IO_cleanup (); 

  // 3. 调用底层的 _exit() 真正结束进程
  _exit (status);
}
```

##### _exit()函数

源码没看懂，官方是这样解释的

> [!IMPORTANT]
>
> - _exit() terminates the calling process “immediately”. Any open file descriptors belonging to the process are closed. Any children of the process are inherited by init(1) (or by the nearest “subreaper” process as defined through the use of the prctl(2) PR_SET_CHILD_SUBREAPER operation). The process’s parent is sent a SIGCHLD signal.
>
> - The value status & 0xFF is returned to the parent process as the process’s exit status, and can be collected by the parent using one of the wait(2) family of calls.
>
> - The function _Exit() is equivalent to _exit().

大概就是说：

1. `_exit`会立刻中断当前进程
2. 关闭所有属于该进程的文件
3. 将该进程的所有子进程移交给`init`进程
4. 给该进程的父进程发送`SIGCHLD`信号
5. `_exit`的参数`status`会被返回给父进程，可以被父进程的`wait`函数接收。



### exit vs return

exit的源码我们仍然沿用exit1.c

return代码如下

```c
/* return1.c */
# include <stdio.h>
# include <unistd.h>
int main()
{
	printf("output begin\n");
	printf("content in buffer");
	return(0);
}
```

#### 结果

<img src="../../AppData/Roaming/Typora/typora-user-images/image-20251229153648731.png" alt="image-20251229153648731" style="zoom:67%;" />

可以看到运行结果是一样的。我们来看他的汇编代码

##### exit.c中main函数汇编代码

```assembly
push    rbp
mov     rbp, rsp
lea     rdi, s          ; "output begin"
call    _puts
lea     rdi, format     ; "content in buffer"
mov     eax, 0
call    _printf
mov     edi, 0          ; status
call    _exit
```

##### return.c中main函数汇编代码

```assembly
push    rbp
mov     rbp, rsp
lea     rdi, s          ; "output begin"
call    _puts
lea     rdi, format     ; "content in buffer"
mov     eax, 0
call    _printf
mov     eax, 0
pop     rbp
retn
```

可以看到只有最后不一样

其中我们对比一下两个程序的尾言

```assembly
// exit
call    _printf
mov     edi, 0          ; status
call    _exit

// return
mov     eax, 0
pop     rbp
retn
```

从汇编看来，

`exit.c`中，`main`函数显式地把控制权交给了`_exit`函数。一旦`_exit`被调用，他就负责后续清理并且最终终止进程。

`return.c`中，`main`函数将函数返回值（`rax`）赋值为 0，然后执行了`retn`操作。

retn指令分为两步，简单来说就是把返回地址从堆栈取出，然后将IP寄存器改为该返回地址，并且清理栈

```
pop rip
add rsp n 
```

所以`return`可以将返回值保存在某寄存器（这里是`eax`），然后将父栈帧弹出，对应赋值+出栈操作。和`exit`地区别之一就是`return`负责了栈帧的退出操作，而`exit`负责程序/进程方面的退出操作

##### return是进程的退出吗？

不是的。因为程序的入口函数并非`main`函数，而是`_start`函数，这是`glibc`约定的入口函数。这个入口函数最后会调用一个函数`call *__libc_start_main@GOTPCREL(%rip)`，这个函数指向`libc-start.c`，然后调用用户定义的`main`函数，最后会用`main`的返回值调用`exit`函数

```c
result = main (argc, argv, __environ MAIN_AUXVEC_PARAM);
exit (result);
```

所以综合来说，return函数的调用者是_start，他随后调用exit函数，并且两函数参数相同。

并且我们考虑一个递归程序，如果是return的话，我们将结果返回上一层递归；而如果是exit，程序将会直接终止。





## 心得体会

| **特性**     | **wait**                                       | **waitpid**                    |
| ------------ | ---------------------------------------------- | ------------------------------ |
| **阻塞行为** | 总是阻塞父进程                                 | 可通过 `WNOHANG` 设置为非阻塞  |
| **等待目标** | 任意子进程                                     | 可指定 PID，也可指定进程组     |
| **使用频率** | 适合简单的单子进程回收                         | 适合复杂的多进程、异步任务回收 |
| **本质关系** | `wait` 是 `waitpid(-1, &status, 0)` 的简化封装 | 是更底层的实现                 |



| **操作**       | **汇编指令**  | **行为描述**                                                 | **缓冲区处理** |
| -------------- | ------------- | ------------------------------------------------------------ | -------------- |
| **`exit(0)`**  | `call _exit`  | 手动跳过 `main` 剩余部分，直接进入 C 库的清理流程。          | **刷新**       |
| **`return 0`** | `retn`        | 返回给调用者。由于调用者是 `_start`，它随后会帮你调 `exit()`。 | **刷新**       |
| **`_exit(0)`** | `call __exit` | 直接发起系统调用，强制内核收工，不给 C 库任何反应机会。      | **不刷新**     |
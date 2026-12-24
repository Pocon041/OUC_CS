# Kerberos网络认证协议搭建与分析

## 实验目的

1）掌握利用 Kerberos网络认证协议搭建方法；

2）掌握Windows Server 2003系统的域和DNS服务器的搭建；

3）掌握Kerberos 认证原理；

## 实验环境

域服务器：Windows Server 2003 IP：10.1.1.200

客户机：Windows XP  IP：10.1.1.100

辅助工具：Windows Server 2003 Resource Kit Tools

## 实验内容和步骤

### 实验步骤一

##### 1. 下载安装Windows Server 2003 Resource Kit Tools

在两台机器上都安装好Windows Server 2003 Resource Kit Tools

下载好安装文件之后，安装，一直点“Next”就可以。

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517104626599.png" alt="image-20260517104626599" style="zoom:50%;" />

##### 2. 安装域控服务器


切换到Windows 2003之后，依次点击“开始”——>“控制面板”——>“管理工具”——>“管理您的服务器”

（很神秘，开始界面是不是直接有管理工具这个目录）

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517104738339.png" alt="image-20260517104738339" style="zoom:33%;" />


然后点击“添加或删除角色”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517104842824.png" alt="image-20260517104842824" style="zoom:33%;" />


点击“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105307428.png" alt="image-20260517105307428" style="zoom:33%;" />


选择“域控制器（Active Directory）”，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105428116.png" alt="image-20260517105428116" style="zoom:33%;" />


然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105443865.png" alt="image-20260517105443865" style="zoom:33%;" />


在弹出的“Active Directory 安装向导”界面点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105457485.png" alt="image-20260517105457485" style="zoom:33%;" />





然后选择“新域的域控制器”，然后点“下一步”，选择“在新林中的域”之后点“下一步”...


在“新域的DNS全名”输入框中输入你想要定义的域名称，比如“yijinglab.com”，当然你可以设置为其他的名称。设置好之后点“下一步”，这一步会检测是否有冲突而需要一会儿，并不是卡住了。

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105554902.png" alt="image-20260517105554902" style="zoom:50%;" />


在“域NetBIOS名”这里保持默认不做修改，点“下一步”，在设置“数据库和日志文件夹”界面设置好数据库和日志存放文件夹，可以保持默认，也可以自定义其他文件夹，然后点“下一步”，设置“共享的系统卷 ”，可以保持默认，也可以自定义，设置好之后点“下一步”。总之就是疯狂下一步就好了


在“DNS注册诊断”设置处选择“在这台计算机上安装并配置DNS服务器....”，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105656175.png" alt="image-20260517105656175" style="zoom:50%;" />


在“权限”设置里面选择“只与Windows 2000或Window Server 2003 操作系统兼容的权限”，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105710356.png" alt="image-20260517105710356" style="zoom:33%;" />


设置“还原模式管理密码”，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517105727332.png" alt="image-20260517105727332" style="zoom:50%;" />


在“摘要”界面确定设置无误之后，点“下一步”，如果要修改设置，可以点“上一步”返回修改。系统开始安装“Active Directory”服务，等待完成，选择“立即重启计算机”


重启完成之后，会提示“此服务器现在是域控制器”，点“完成”，至此域控制器安装完成

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110055365.png" alt="image-20260517110055365" style="zoom:50%;" />




### 实验步骤二

3、查看和配置DNS服务器

在“管理您的服务器”菜单中，选择并点击“管理此DNS服务器”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110140049.png" alt="image-20260517110140049" style="zoom:50%;" />


检查正向查找区域的域名配置是否正常



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110225144.png" alt="image-20260517110225144" style="zoom:50%;" />





##### 4、创建域用户

在“管理您的服务器”中的“域控制器”选项中，点击“管理Active Directory中的用户和计算机”



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110322640.png" alt="image-20260517110322640" style="zoom:50%;" />
在弹出的“Active Directory 用户和计算机”中，依次选择需要配置的域名--->“User”，右击“User”选择“新建”--->


填写必要的账号信息，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110354624.png" alt="image-20260517110354624" style="zoom:50%;" />

设置符合要求的密码，然后点“下一步”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517110445511.png" alt="image-20260517110445511" style="zoom:50%;" />


如果密码不符合要求，会提示密码不符合复杂性要求：

设置好密码之后，点“下一步”，然后点“完成”，即可完成域用户的创建

### 实验步骤三

##### 5、将Wfindows XP加入域环境

切换到Windows xp实验机进行配置

设置Windows xp电脑的首选DNS服务器为Windows 2003 的IP地址（请在Windows 2003上查看具体的IP地址），这样加入域的时候才能解析对应的域名。



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517111707570.png" alt="image-20260517111707570" style="zoom:50%;" />
右击“我的电脑”图标，选择“属性”，打开系统属性配置界面，切换到“计算机名”选项卡，点击“网络ID”进入“网络标识向导”设置中，一直点“下一步”

输入域账号和密码以及域名，然后点“下一步”


输入计算机名和域信息，然后点“下一步”



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112138853.png" alt="image-20260517112138853" style="zoom:50%;" />test


根据提示，输入域账号信息和域名信息，点“确定”，然后等一会儿。




系统属性设置提示要重启，为了能切换到域用户，此时先不要重启




先不不要点确定，转到用户管理，更改一下管理员密码

右键-“我的电脑”---选择“管理”，在“系统工具”中找到“本地用户和组”-->“用户”，右键点击“Administrator”--->“设置密码”



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112318657.png" alt="image-20260517112318657" style="zoom:50%;" />


然后设置一个密码即可




然后回到“系统属性”设置那里，点“确定”，然后在弹出的是否重启计算机询问框点“是”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112351973.png" alt="image-20260517112351973" style="zoom:67%;" />


等待重启完成，需要1-2分钟，然后点击右上角的“实验机”里面的“xp”机器重新连接即可。

之后手动输入我们设置的管理员密码进行登录，登录到选择“本机”

![image-20260517112559914](https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112559914.png)
登录之后，弹出的新硬件向导之类的，直接点取消即可。

为了能切换到我们的域账号，我们需要先给它添加一个能登录远程桌面的权限（默认只有管理员权限才有连接远程桌面的权限，普通用户没办法连接到远程桌面）

右键“我的电脑”-->“属性”-->"远程"--"选择远程用户"   点“添加”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112651047.png" alt="image-20260517112651047" style="zoom:33%;" />


点击“位置”，根据提示输入域账号信息，然后点确定。然后在位置选择中，选择需要所属的域，之后点“确定”

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112831872.png" alt="image-20260517112831872" style="zoom:50%;" />


在“输入对象名称来选择”下方的输入框中输入域账号的名称，然后点右边的“检查名称”。一直点确定即可

##### 6、登录到域环境

在Windows xp 上点击“开始”-->"注销"，确认注销

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112911045.png" alt="image-20260517112911045" style="zoom:33%;" />



然后点击右上角的实验机重新连接一下


然后输入相关的域账号信息和选择登录到相应的域，然后点确定即可登录成功





##### 7、查看票据

依次点击“开始”-->“所有程序”-->"Windows Resource Kit Tools"-->"CommandShell"，然后输入“kerbtray.exe”回车，在桌面右下角的任务栏就会出现一个绿色小票的图标，双击就能看到票据。



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112933399.png" alt="image-20260517112933399" style="zoom:50%;" />



在Windows 2003，也就是域控制服务器上，的“Active Directory 用户和计算机”中找到对应的域计算机，右键选择“属性”，也可以查看注册了的票据和计算机。

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/image-20260517112943945.png" alt="image-20260517112943945" style="zoom:33%;" />


使用“Windows Resource Kit Tools”查看票据信息

## 实验心得

通过本次实验，我了解了 Kerberos 在 Windows 域环境中的基本搭建与认证过程。实验中先在 Windows Server 2003 上安装 Active Directory 和 DNS 服务，再创建域用户，并将 Windows XP 客户机加入域，最终通过域用户登录并使用 Kerbtray 查看票据信息。

本次实验让我认识到，Kerberos 认证不是单独完成的，而是依赖域控制器、DNS、时间同步和域账户体系共同工作。用户登录域后，系统会先向 KDC 申请 TGT，之后访问具体服务时再申请服务票据，从而避免每次访问服务都直接传输密码。

同时，实验也说明 DNS 配置和客户端加入域是 Kerberos 正常工作的基础。如果 DNS 设置错误，客户端无法正确定位域控制器，后续认证过程也无法顺利进行。总体来看，Kerberos 通过票据机制提高了网络认证的安全性，但实际部署时对环境配置要求较高。

## 实验建议

不知道为什么步骤一添加或删除角色的时候会等亿小会儿才行

<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/822fe634acb6ddcc33b21459623338ec.png" alt="822fe634acb6ddcc33b21459623338ec" style="zoom:33%;" />

这个也是牛逼了，都要做完了



<img src="https://cdn.jsdelivr.net/gh/Pocon041/blogimage2@main/e860b951876ed9927f53b5d0962d4c7e.png" alt="e860b951876ed9927f53b5d0962d4c7e" style="zoom:50%;" />

## 分析与思考

1. 更改Kerberos策略，如何能兼顾安全性和票据的有效期？

Kerberos 票据有效期不能设置得过长，否则票据被窃取后，攻击者可利用的时间也会变长；但也不能设置得过短，否则用户需要频繁重新认证，影响使用体验。

比较合理的做法是：适当缩短 TGT 和服务票据的有效期，同时允许票据在一定时间内续订。这样既能减少票据长期有效带来的风险，也能避免用户频繁输入密码。

此外，还应配合强密码策略、账户锁定策略、日志审计和时间同步机制共同使用，才能兼顾安全性和可用性。

2. 分析Kerberos认证协议的局限性。

   -  Kerberos 认证依赖域控制器。如果 KDC 故障，用户可能无法正常登录或申请服务票据。

   -  Kerberos 使用时间戳防止重放攻击。如果客户端和服务器时间偏差过大，认证会失败。

   -  Kerberos 需要正确配置 DNS、域环境、SPN 等内容，配置错误
     -  Kerberos 不直接传输密码，但如果攻击者窃取了有效票据，仍可能在票据有效期内冒用用户身份。

   -  如果客户端本身被入侵，攻击者仍可能获取用户凭据或票据。因此 Kerberos 需要和主机防护、权限控制等措施配合使用。

3. Kerberos是Windows集成身份验证中的一种协议，那么请同学通过IIS建立网站，并且使用Windows集成身份验证来设置访问权限。通过Kerbtray来查看认证信息。

可以在 Windows Server 2003 上安装 IIS，创建一个测试网站，然后在网站属性中关闭匿名访问，启用“集成 Windows 身份验证”。同时，在网站目录权限中添加允许访问的域用户。

之后，使用已经加入域的 Windows XP 客户机登录域用户，并访问该 IIS 网站。如果认证成功，系统会为访问 HTTP 服务申请对应的 Kerberos 服务票据。

此时运行 Kerbtray，可以查看当前用户已经获得的票据信息。如果 Kerberos 认证生效，应能看到类似 HTTP 服务相关的票据，例如：

```
HTTP/server.yijinglab.com
```

这说明用户访问 IIS 网站时，是通过 Kerberos 服务票据完成认证的，而不是直接传输用户密码。若没有看到 HTTP 相关票据，可能是 DNS、SPN、时间同步或浏览器认证设置存在问题，也可能认证方式退回到了 NTLM。
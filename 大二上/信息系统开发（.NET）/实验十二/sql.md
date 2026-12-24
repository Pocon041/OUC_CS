![image-20241218093507088](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20241218093507088.png)

![image-20241218093523383](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20241218093523383.png)

![image-20241218093914803](C:\Users\czh\AppData\Roaming\Typora\typora-user-images\image-20241218093914803.png)

接下来全选就对了

建表

```sql
create database if not exists StudentRecord;
use StudentRecord;

-- 学生信息表 
create table if not exists studentInfo(
	id int auto_increment primary key,
    StuNo bigint comment '学号 主键',
    StuName varchar(32) not null comment '姓名',
    sex char(1) comment '性别',
    age int comment '年龄',
    college varchar(32) comment'学院',
    speciality varchar(32) comment'专业',
    class varchar(32) comment'班级',
    entrance date comment'入学时间',
    address varchar(32) comment '家庭地址',
    hobby varchar(32) comment'兴趣爱好'
);

-- 课程信息表
create table if not exists courseInfo(
	CouId bigint primary key comment'课程ID 主键',
	CouName varchar(32) not null comment'课程名',
    couType enum('公共课','专业基础课','专业课') not null comment'课程类型',
    required bool comment'是否必修课',
    credit int comment'学分',
    theoryPeriod int comment'理论学时',
    practicePeroid int comment'实践学时'
);

-- 分数信息表
create table if not exists scoreInfo(
	StuNo bigint primary key comment'学号 主键',
    CouId  bigint comment'课程ID 主键',
    score float comment'得分'
);
```



添加数据

![image-20241218112809568](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218112809568.png)

```sql
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `couType`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10002', '大学英语', '公共课', '1', '3', '32', '0');
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `couType`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10003', '高级语言程序设计', '专业课', '1', '4', '40', '24');
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10004', '信息论基础', '0', '2', '12', '24');
```

![image-20241218113912344](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218113912344.png)

```sql
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `speciality`, `class`, `entrance`, `address`, `hobby`) VALUES ('1', '2202021', '陈中浩', 'm', '19', '信息科学与工程学部', '网络空间安全', '计算机一班', '2023-8-27', '三沙路299号听海苑', '唱跳Rap蓝球');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `address`, `hobby`) VALUES ('2', '2302025', '蔡徐坤', 'f', '25', '美国', '唱跳Rap蓝球');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `speciality`, `class`, `entrance`, `address`, `hobby`) VALUES ('3', '2302050', '操淳', 'm', '19', '信息科学与工程学部', '软件工程', '计算机一班', '2023-8-27', '中国海洋大学', '打农');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `entrance`, `address`) VALUES ('4', '2102001', '曹乐凡', 'm', '22', '海德学院', '2021-8-20', '中国海洋大学');
INSERT INTO `studentrecord`.`studentinfo` (`StuName`) VALUES ('null');
```

![image-20241218113759993](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218113759993.png)

```sql
INSERT INTO `studentrecord`.`scoreinfo` (`StuNo`, `CouId`, `score`) VALUES ('2302021', '10001', '100');
INSERT INTO `studentrecord`.`scoreinfo` (`StuNo`, `CouId`, `score`) VALUES ('2302022', '10002', '99');
```

![image-20241218114134408](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114134408.png)





输入例子：

12-1

（1）

```sql
select * from studentinfo;
```

![image-20241218114315545](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114315545.png)

（2）

```sql
select StuName,sex From studentInfo;
```

![image-20241218114403811](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114403811.png)

（3）

```sql
 select StuName As 姓名, sex as 性别 from studentinfo;
```

![image-20241218114510079](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114510079.png)

(4)

```sql
select StuNo, StuName from studentInfo where age >=20 And sex = 'f';
```

![image-20241218114703854](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114703854.png)

(5)

```sql
select StuNo, StuName, address From studentInfo Where Not(Address = '中国海洋大学');
```

![image-20241218114828524](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114828524.png)

(6)

```sql
select StuNo,StuName,address From studentInfo where address in('中国海洋大学');
```

![image-20241218114937242](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218114937242.png)

(7)

```sql
select StuNo,StuName,age From studentInfo where age between 19 and 22;
```

![image-20241218115050567](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218115050567.png)

(8)

```sql
select * from studentInfo where StuName like '陈%';
```

![image-20241218115205179](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218115205179.png)

(9)

```sql
select * from studentINfo where StuName like '_中%';
```

![image-20241218115304238](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218115304238.png)



(10)

```sql
select * from studentinfo where stuName not like '操%';
```

![image-20241218140854673](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218140854673.png)

略有不同



(11)

```sql
SELECT * FROM studentInfo WHERE StuName REGEXP '^(陈|操)';
SELECT * FROM studentInfo WHERE StuName LIKE '陈%' OR StuName LIKE '操%';
```

![image-20241218141116764](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218141116764.png)

略有不同

(12)

```sql
select Min(score) As 最低分, Max(score) As 最高分, Sum(score) As 总分, Avg(score) As 平均分 From scoreInfo,courseInfo Where Couname = '信息安全数学基础'
and scoreInfo.CouId = courseInfo.CouId;
```

![image-20241218121114973](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218121114973.png)

（13）

```sql
select Count(score) As 优秀人数 From scoreInfo, courseinfo Where CouName = '信息安全数学基础' And scoreInfo.CouId = courseInfo.CouId And score>=90;
```

![image-20241218121349644](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218121349644.png)

（14）

```sql
select class,Count(class) As 班级人数 from studentInfo 
Group By class 
order by class;

```

![image-20241218145450232](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218145450232.png)

（15）

```sql
select class, Count(class) As 班级人数 from studentInfo 
Group By class
order by count(class) DESC, class
limit 3;
```

注意mysql没有Top这个关键字，需要使用Limit

![image-20241218145557937](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218145557937.png)



（16）

```sql
select class, count(class) As 班级人数 From studentInfo
Group By Class
Having Count(class) > 3;
```

![image-20241218135152101](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218135152101.png)

插入语句

```sql
insert into courseinfo (CouId,CouName.couType,theoryPeriod,practicePeriod)
 Values ('10005','Visual c#.NET程序设计','专业课',44,20);
```

![image-20241218135638466](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218135638466.png)

![image-20241218135941821](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218135941821.png)

修改语句

```sql
Update courseinfo
set theoryPeriod = 40, practicePeroid=24
Where CouId = '10005';
```

![image-20241218140319680](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218140319680.png)

删除语句

```sql
Delete From scoreinfo
where score = 0;
```

![image-20241218140425265](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218140425265.png)

![image-20241218140507439](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218140507439.png)

```sql
SET SQL_SAFE_UPDATES = 0;
```

![image-20241218140701177](C:\Users\czh\Desktop\信息系统开发（.NET）\实验十二\sql\image-20241218140701177.png)

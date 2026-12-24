show databases;

create database Student_System;
use Student_System;
show tables;


create table if not exists Student(
	Sno varchar(20) primary key,
    Sname varchar(20) not null,
    Ssex enum('F','M'),
    Sage tinyint,
    Sdept varchar(20)
);

create table if not exists Course(
	Cno varchar(20) primary key,
    Cname varchar(20) not null,
    Cpno varchar(20),
    Ccredit float check (Ccredit IN (0, 0.5, 1, 1.5, 2, 2.5, 3, 3.5, 4, 4.5, 5, 5.5, 6)),
    
    foreign key(Cpno) references Course(Cno)
);

create table if not exists SC(
	Sno varchar(20) not null,
    Cno varchar(20) not null,
    Grade float,
    
    primary key(Sno,Cno),
    
    foreign key(Sno) references Student(Sno),
    foreign key(Cno) references Course(Cno),
    constraint check_grade check(Grade between 0 and 100)
);

show tables;


INSERT INTO Student (Sno, Sname, Ssex, Sage, Sdept) VALUES
('S001', '张三', 'M', 20, 'CS'),
('S002', '李四', 'F', 19, 'MA'),
('S003', '王五', 'M', 21, 'CS'),
('S004', '赵六', 'F', 20, 'EN'),
('S005', '孙七', 'M', 22, 'PH'),
('S006', '周八', 'F', 19, 'MA'),
('S007', '吴九', 'M', 20, 'CS'),
('S008', '郑十', 'F', 21, 'EN'),
('S009', '刘一', 'M', 19, 'PH'),
('S010', '陈二', 'F', 20, 'CS'),
('S011', '杨三', 'M', 22, 'MA'),
('S012', '黄四', 'F', 19, 'EN'),
('S013', '林五', 'M', 20, 'PH'),
('S014', '徐六', 'F', 21, 'CS'),
('S015', '高七', 'M', 19, 'MA');

INSERT INTO SC (Sno, Cno, Grade) VALUES
-- S001 (张三) 增加课程
('S001', 'C002', 85),
('S001', 'C004', 70),
('S001', 'C013', 95),

-- S002 (李四) 增加课程
('S002', 'C001', 98),
('S002', 'C003', 88),
('S002', 'C006', 91),
('S002', 'C011', 84),

-- S003 (王五) 增加课程
('S003', 'C006', 77),
('S003', 'C013', 89),

-- S004 (赵六) 增加课程
('S004', 'C002', 80),
('S004', 'C007', 75),
('S004', 'C011', 79),

-- S005 (孙七) 增加课程
('S005', 'C002', 65),
('S005', 'C005', 90),
('S005', 'C015', 70),

-- S006 (周八) 增加课程
('S006', 'C001', 82),
('S006', 'C003', 90),
('S006', 'C008', 85),

-- S007 (吴九) 增加课程
('S007', 'C001', 77),
('S007', 'C006', 83),
('S007', 'C014', 79),

-- S008 (郑十) 增加课程
('S008', 'C001', 68),
('S008', 'C004', 92),
('S008', 'C010', 80),

-- S009 (刘一) 选课
('S009', 'C004', 85),
('S009', 'C009', 76),
('S009', 'C015', 90),

-- S010 (陈二) 增加课程
('S010', 'C003', 88),
('S010', 'C006', 95),
('S010', 'C013', 90),

-- S011 (杨三) 选课
('S011', 'C002', 79),
('S011', 'C007', 81),
('S011', 'C011', 88),

-- S012 (黄四) 选课
('S012', 'C005', 72),
('S012', 'C010', 70),
('S012', 'C015', 65),

-- S013 (林五) 选课
('S013', 'C004', 94),
('S013', 'C009', 88),
('S013', 'C015', 92),

-- S014 (徐六) 选课
('S014', 'C001', 81),
('S014', 'C003', 75),

-- S015 (高七) 选课
('S015', 'C002', 86),
('S015', 'C007', 89),
('S015', 'C011', 77);


INSERT INTO Course (Cno, Cname, Cpno, Ccredit) VALUES
('C001', 'C语言', NULL, 3),
('C002', '高等数学', NULL, 5),
('C003', '数据结构', 'C001', 3.5),
('C004', '大学物理', NULL, 4),
('C005', '英语听说', NULL, 2),
('C006', '数据库', 'C003', 4),
('C007', '数学分析', 'C002', 5),
('C008', '操作系统', 'C003', 4),
('C009', '量子力学', 'C004', 4),
('C010', '英语写作', 'C005', 2),
('C011', '线性代数', 'C002', 3),
('C012', '计算机网络', 'C008', 3.5),
('C013', 'Java编程', 'C001', 3),
('C014', '编译原理', 'C003', 3),
('C015', '体育', NULL, 1);

select sname
from student x
where exists(
	select sno
    from sc y
    where y.sno = x.sno
    having AVG(grade)>85
);

select T1.cname
from course T1
join sc T2 on T2.cno = T1.cno
join student T3 on T3.sno = T2.sno
group by T1.cno
having COUNT(distinct T3.sdept)>=3;

desc course;

INSERT INTO SC (Sno, Cno, Grade) VALUES
('S001', 'C001', 90),
('S001', 'C003', 85),
('S001', 'C006', 88),
('S002', 'C002', 95),
('S002', 'C007', 92),
('S003', 'C001', 78),
('S003', 'C008', 82),
('S004', 'C005', 90),
('S004', 'C010', 87),
('S005', 'C004', 75),
('S005', 'C009', NULL),
('S006', 'C002', 88),
('S007', 'C012', 91),
('S008', 'C005', 85),
('S010', 'C001', 92);

select * from course;
select * from Student;
select * from SC;

-- 查询年龄大于20岁的学生学号，姓名和年龄
select Sno 学号, Sname 姓名, Sage 年龄
from Student
where Sage>20;

select Sname, Ssex, Sdept
from Student
where Ssex='M' AND Sdept in('CS','MA');

select AVG(Grade)
from Course,SC
where Course.cno = sc.cno AND sc.cno='C001';

select Sno 学号, Sname 姓名, Sdept 系
from SC,Student,Course
where Student.Sno=SC.Sno AND Course.name='C语言' AND SC.cno=Course.Cno;

select Student.Sno 学生学号, Sname 学生姓名, Course.Cno 课程编号, Cname 课程名字, Grade 分数
from Student, Course, SC
where Student.Sno='S001' and SC.Sno=Student.Sno and SC.Cno=Course.Cno;

-- 所有学生的平均分数
select  
	T1.sname, AVG(grade)
from 
	student T1 
left join 
	sc T2 on (T2.sno=T1.sno)
group by 
	T1.sno;
    
-- 查询平均分最高的三门课程
select cname, AVG(grade)
from course T1
left join sc T2 on (T2.cno=T1.cno)
group by T1.cno
order by AVG(grade) DESC
limit 3;

select * from student;
select * from course;
select* from sc;

-- 查询和张三在一个系里的学生姓名
select sname, sdept
from student
where sdept in(
		select sdept
		from student
		where sname='张三'
	);

-- 选修了C语言的学生学号和姓名
select sno, sname
from student 
where sno in(
	select sno
    from sc
    where sc.cno in(
    	select cno
        from course
        where cname='C语言'
    	)
	);
    

select cno
from sc x
where x.grade >=(
		select AVG(grade)
    	from sc y
    	where y.sno = x.sno
	);
    
select x.sno
from sc x
where x.cno='C001'
and x.grade >=(
		select AVG(y.grade)
		from sc y
		where y.cno='C001'
	);
    
    
select T1.sname, T1.sno
from student T1
where exists(
	select 1
    from sc T2
    where T2.sno = T1.sno
    group by T2.sno
    having count(T2.cno)>2
);

select T1.sname, T1.sdept
from student T1
where T1.sno in(
	select sno
    from sc,course
    where course.cname='高等数学' 
    and course.cno = sc.cno
);

select sname
from student x
where x.sno in(
	select sno
    from sc
    group by sno
    having AVG(grade)>85
);

select sname
from student x
where exists(
	select sno
    from sc y
    where y.sno = x.sno
    having AVG(grade)>85
);

select COUNT(Distinct T1.sno), AVG(T1.sage), AVG(T2.grade)
from student T1
join sc T2 on T1.sno = T2.sno
group by T1.sdept;

select T1.cname, COUNT(distinct T2.sno)
from course T1
join sc T2 on T1.cno = T2.cno
group by T1.cname
having COUNT(T2.sno)<5;

select T1.sname, T1.sage
from Student T1
where T1.sage<=(
	select MAX(T2.sage)
    from Student T2
    where sdept='CS'
)
and T1.sdept != 'CS';

select T1.cname
from course T1
join sc T2 on T2.cno = T1.cno
join student T3 on T3.sno = T2.sno
group by T1.cno
having COUNT(distinct T3.sdept)>=3;

create table if not exists ExcellentStudent(
	sno varchar(20),
    sname varchar(20),
    sage tinyint,
    AvgGrade float,
    
    foreign key(Sno) references Student(Sno)

);

insert 
into ExcellentStudent(sno, sname , sage,  AvgGrade)
select T1.sno, T1.sname, T1.sage, AVG(T2.Grade) AvgGrade
from student T1
join sc T2 on T2.sno = T1.sno
group by T1.sno
having AVG(T2.Grade) > 88;

select cname, AVG(grade)
from course T1
left join sc T2 on (T2.cno=T1.cno)
group by T1.cno
order by AVG(grade) DESC;

select cname, AVG(grade)
from course T1
join sc T2 on (T2.cno=T1.cno)
group by T1.cno;

insert into course
values('C1234','test',null,null);

delete from ExcellentStudent
where sage < 20;

select * from ExcellentStudent;

update ExcellentStudent
set sage = sage + 1
where sname = '张三';

select cname, AVG(grade)
from course T1
left join sc T2 on (T2.cno=T1.cno)
group by T1.cno
order by AVG(grade) DESC;

create view Student_Performance_Summary (Sno, Sname, AvgGrade, TotalCredits)
AS
select T1.Sno, T1.Sname, AVG(T2.Grade) AS AvgGrade, SUM(case when T2.grade >= 60 then T3.Ccredit else 0 end) as TotalCredits
from Student T1
join SC T2 ON T1.Sno = T2.Sno
join Course T3 ON T2.Cno = T3.Cno
group by T1.Sno, T1.Sname;

select * from Student_performance_summary;

select T1.Sname
from Student T1
where T1.Sname <> '张三' -- 排除张三
and not exists (
    -- 外层 NOT EXISTS：不存在一门课程 T2 (即 'A' 选修的课程)，
    select T2.Cno
    from SC T2  -- T2 代表 'A' 选修的课程
    where T2.Sno = (select Sno from Student where Sname = '张三') -- 过滤出 '张三' 选修的所有课程
    and not exists (
        -- 内层 NOT EXISTS：使得目标学生 T1 选修了这门课程 T2
        select *
        from SC T3
        where T3.Sno = T1.Sno  -- T3 的学生是目标学生 T1
        and T3.Cno = T2.Cno  -- T3 的课程是 T2 (即 '张三' 选的某门课)
    )
);

select T1.Sname, T2.Cno
from Student T1         
left outer join SC T2 on T1.Sno = T2.Sno;

SELECT
    Sno, Sname
FROM
    Student
WHERE
    Sno NOT IN (SELECT Sno FROM SC);

select * from sc;
select * from student;

INSERT INTO SC (Sno, Cno, Grade) VALUES

('S003', 'C001', 78),
('S003', 'C008', 82),
('S004', 'C005', 90),
('S004', 'C010', 87),
('S005', 'C004', 75),
('S005', 'C009', NULL),
('S006', 'C002', 88),
('S007', 'C012', 91),
('S008', 'C005', 85),
('S010', 'C001', 92);

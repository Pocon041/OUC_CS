select * from studentinfo;

select StuName,sex From studentInfo;

select StuName As 姓名, sex as 性别 from studentinfo;

select StuNo, StuName from studentInfo where age >=20 And sex = 'f';

select StuNo, StuName, address From studentInfo Where Not(Address = '中国海洋大学');

select StuNo,StuName,address From studentInfo where address in('中国海洋大学');

select StuNo,StuName,age From studentInfo where age between 19 and 22;

select * from studentInfo where StuName like '陈%';

select * from studentINfo where StuName like '_中%';

select * from studentInfo where stuName like '[^操]%';
select * from studentinfo where stuName not like '操%';

select * from studentInfo where StuName like '[陈操]%';
SELECT * FROM studentInfo WHERE StuName REGEXP '^(陈|操)';
SELECT * FROM studentInfo WHERE StuName LIKE '陈%' OR StuName LIKE '操%';

select * from scoreinfo;
select * from studentinfo;
select * from courseinfo;

select Min(score) As 最低分, Max(score) As 最高分, Sum(score) As 总分, Avg(score) As 平均分 From scoreInfo,courseInfo Where Couname = '信息安全数学基础'
and scoreInfo.CouId = courseInfo.CouId;

select Count(score) As 优秀人数 From scoreInfo, courseinfo Where CouName = '信息安全数学基础' And scoreInfo.CouId = courseInfo.CouId And score>=90;

select class,Count(class) As 班级人数 from studentInfo Group By class order by class;

select TOP 3 class, Count(class) As 班级人数 from studentInfo 
Group By class
order by count(class) DESC, class;


select class, Count(class) As 班级人数 from studentInfo 
Group By class
order by count(class) DESC, class
limit 3;

select class, count(class) As 班级人数 From studentInfo
Group By Class
Having Count(class) > 3;

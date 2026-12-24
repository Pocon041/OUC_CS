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

show databases;
use studentrecord;
show tables;
select * from courseinfo;
select * from studentinfo;
select * from scoreinfo;


# 创建数据库
show databases;

create database Student_Information_System;
show databases;
use Student_Information_System;
show tables;

# 创建学校表
create table School(
	school_id bigint primary key,
    school_name varchar(25) not null,
    school_est_time date,
    school_type enum('public','private','community','vocational') not null,
    school_address varchar(100)
);

select * from School;

# 创建系表
create table Department(
	dep_id bigint primary key,
    dep_school_id bigint not null,
    dep_name varchar(20) not null,
    dep_email varchar(40) not null,
    
    foreign key(dep_school_id) references School(school_id)
);

# 创建班级表
create table Class(
	class_id bigint primary key,
    class_dep_id bigint not null,
    class_grade tinyint	unsigned not null,
    class_stu_num tinyint unsigned,
    class_gra_date date,
    
    foreign key(class_dep_id) references Department(dep_id),
    constraint check_class_grade check(class_grade between 1 and 4),
    constraint check_class_stu_num check(class_stu_num between 1 and 200)
);

show tables;
# 创建学生表
create table Student(
	stu_id	bigint	primary key,
    stu_class_id bigint not null,
    stu_dep_id bigint not null,
    
	stu_name varchar(25)	not null,
	stu_age	tinyint unsigned,	 #check(stu_age between 1 and 100),
	stu_gender enum('F','M') not null,
    stu_email	varchar(35),
    stu_phonum	varchar(30),
    
    foreign key(stu_class_id) references class(class_id),
    foreign key(stu_dep_id) references Department(dep_id),
    constraint check_stu_age check(stu_age between 1 and 100),
    constraint check_email_format check(stu_email regexp '^[A-Z a-z 0-9 ._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$')
);

# 创建教研组表
create table ReasearchGroup(
	resg_id bigint primary key,
    resg_dep_id bigint not null,
    resg_name varchar(30) not null,
    resg_focus varchar(50) not null,
    resg_est_time date,
    resg_stu_num tinyint,
    
    foreign key(resg_dep_id) references Department(dep_id),
    constraint check_resg_stu_num check(resg_stu_num between 1 and 50)
);

# 创建教员表
create table Faculty(
	fac_id bigint primary key,
    fac_resg_id bigint not null,
    fac_dep_id bigint not null,
    fac_gender enum('F','M'),
    fac_name varchar(50) not null,
    fac_email varchar(50) not null,
    fac_phone_num varchar(30) not null,
    
    foreign key(fac_resg_id) references ReasearchGroup(resg_id)
);

# 创建研究生表
create table GradStudent(
	grad_id bigint primary key,
    grad_name varchar(30) not null,
    grad_resg_id bigint not null,
    grad_dep_id bigint not null,
    grad_email varchar(50),
    
    foreign key(grad_resg_id) references ReasearchGroup(resg_id),
    foreign key(grad_dep_id) references Department(dep_id),
    
    constraint check_grad_email_format check(grad_email regexp '^[A-Z a-z 0-9 ._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$')
    
);

# 创建教授带人表
create table Supervise(
	sp_id bigint auto_increment primary key,
	sp_grad_id bigint not null,
    sp_fac_id bigint not null,
    sp_focus varchar(50),
    
    foreign key(sp_grad_id) references GradStudent(grad_id),
    foreign key(sp_fac_id) references Faculty(fac_id)
);

# 创建课程表
create table Course(
	cour_id bigint primary key,
    cour_name varchar(30) not null,
    cour_credit enum('0.5','1','1.5','2','2.5','3','3.5','4','4.5','5','6') not null,
    cour_teacher_name varchar(20),
	cour_loc varchar(20) not null
);

# 创建选课表
create table SC(
	sc_student_id bigint not null,
    sc_course_id bigint not null,
    sc_score float,
    primary key(sc_student_id, sc_course_id),
    
    foreign key(sc_student_id) references Student(stu_id),
    foreign key(sc_course_id) references Course(cour_id),
    
    constraint check_score check(sc_score between 1 and 100)
);

show tables;

select * from student;
select * from class;
select * from reasearchgroup;
select * from course;
select * from sc;
select * from Faculty;
select * from gradstudent;
select * from supervise;
select * from department;
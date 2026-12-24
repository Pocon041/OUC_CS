select version();

create database if not exists library;
use library;

create table if not exists users(
	username varchar(32) not null primary key,
    passwd varchar(32) not null,
    nickname varchar(32),
    admin bool not null default false
); 


ALTER TABLE users 
ADD COLUMN phonenum bigint NULL;

ALTER TABLE users 
ADD COLUMN email varchar(32) NULL;

ALTER TABLE users   
MODIFY COLUMN phonenum VARCHAR(32) NULL;

select * from users;

create table if not exists book(
	bookID varchar(32) not null primary key comment '书号',
	bookname varchar(32) not null comment '书名',
    author varchar(32) comment '作者',
    publisher varchar(32) comment '出版商',
    category enum('文学','学术','科幻','青少年','漫画','工具书','其他'),
    price double comment '价格',
    publishdate date comment '出版日期',
    stock int comment '库存'
);

select * from book;

create table if not exists record(
	recordID int not null auto_increment primary key,
    username varchar(32) not null comment'用户名',
    bookID varchar(32) not null comment'借阅的书号',
    borrowtime date not null comment'借阅时间',
    returntime date not null comment'应归还时间', 
    isreturned bool not null comment'是否已归还',
    isovertime bool not null comment'是否超时'
);

select * from record;

SELECT COUNT(*) AS total_borrows  
FROM record  
WHERE username = 'mike'   
  AND MONTH(borrowtime) = MONTH(CURDATE())   
  AND YEAR(borrowtime) = YEAR(CURDATE());  
  
SELECT category, COUNT(*) AS book_count  
FROM book  
GROUP BY category  
ORDER BY book_count DESC  
LIMIT 5;

SELECT b.bookname, COUNT(r.recordID) AS borrow_count  
FROM record r  
JOIN book b ON r.bookID = b.bookID  
GROUP BY b.bookname  
ORDER BY borrow_count DESC  
LIMIT 5;  
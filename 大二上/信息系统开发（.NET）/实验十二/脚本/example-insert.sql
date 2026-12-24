use studentrecord;

INSERT INTO `studentrecord`.`scoreinfo` (`StuNo`, `CouId`, `score`)
 VALUES ('2102001', '10002', '87');
 
 select * from courseinfo;
 
 insert into courseinfo (CouId,CouName.couType,theoryPeriod,practicePeriod)
 Values ('10005','Visual c#.NET程序设计','专业课',44,20);
 
 INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `couType`, `theoryPeriod`, `practicePeroid`) VALUES ('10005', 'Visual c#.NET程序设计', '专业课', '44', '20');

Update courseinfo
set theoryPeriod = 40, practicePeroid=24
Where CouId = '10005';

SET SQL_SAFE_UPDATES = 0;
Delete From scoreinfo
where score = 0;

select * from scoreinfo;
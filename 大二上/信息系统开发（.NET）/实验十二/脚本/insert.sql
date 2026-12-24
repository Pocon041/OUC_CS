
-- 课程表
UPDATE `studentrecord`.`courseinfo` SET `CouId` = '10001', `CouName` = '信息安全数学基础', `couType` = '专业课', `credit` = '3', `theoryPeriod` = '32', `practicePeroid` = '0' WHERE (`CouId` = '10001');
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `couType`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10002', '大学英语', '公共课', '1', '3', '32', '0');
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `couType`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10003', '高级语言程序设计', '专业课', '1', '4', '40', '24');
INSERT INTO `studentrecord`.`courseinfo` (`CouId`, `CouName`, `required`, `credit`, `theoryPeriod`, `practicePeroid`) VALUES ('10004', '信息论基础', '0', '2', '12', '24');

-- 学生信息表
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `speciality`, `class`, `entrance`, `address`, `hobby`) VALUES ('1', '2202021', '陈中浩', 'm', '19', '信息科学与工程学部', '网络空间安全', '计算机一班', '2023-8-27', '三沙路299号听海苑', '唱跳Rap蓝球');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `address`, `hobby`) VALUES ('2', '2302025', '蔡徐坤', 'f', '25', '美国', '唱跳Rap蓝球');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `speciality`, `class`, `entrance`, `address`, `hobby`) VALUES ('3', '2302050', '操淳', 'm', '19', '信息科学与工程学部', '软件工程', '计算机一班', '2023-8-27', '中国海洋大学', '打农');
INSERT INTO `studentrecord`.`studentinfo` (`id`, `StuNo`, `StuName`, `sex`, `age`, `college`, `entrance`, `address`) VALUES ('4', '2102001', '曹乐凡', 'm', '22', '海德学院', '2021-8-20', '中国海洋大学');
INSERT INTO `studentrecord`.`studentinfo` (`StuName`) VALUES ('null');

-- 分数表
INSERT INTO `studentrecord`.`scoreinfo` (`StuNo`, `CouId`, `score`) VALUES ('2302021', '10001', '100');
INSERT INTO `studentrecord`.`scoreinfo` (`StuNo`, `CouId`, `score`) VALUES ('2302022', '10002', '99');

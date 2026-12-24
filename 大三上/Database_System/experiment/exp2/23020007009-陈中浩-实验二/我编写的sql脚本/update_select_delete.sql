-- 删 --------------------------
select * from sc;
DELETE FROM SC
WHERE
    sc_student_id = 20220970
AND
    sc_course_id = 1103;

DELETE FROM Student WHERE stu_id = 20240498;







-- 改 ----------------------------
UPDATE SC
SET sc_score = 92.5
WHERE
    sc_student_id = 20220970
AND
    sc_course_id = 1102;
select * from sc;

select * from student;
UPDATE student
SET stu_class_id = 555
WHERE
    stu_id = 20220970;

select * from sc;


-- 查 -------------------

SELECT
    stu_name AS '姓名',
    stu_id AS '学号',
    stu_age AS '年龄'
FROM
    Student
WHERE
    stu_dep_id = (SELECT dep_id FROM Department WHERE dep_name = '信息科学与工程学部');
    
SELECT
    T2.school_name AS '学校名称',
    COUNT(T1.stu_id) AS '学生总数'
FROM
    Student AS T1
JOIN
    Department AS T3 ON T1.stu_dep_id = T3.dep_id
JOIN
    School AS T2 ON T3.dep_school_id = T2.school_id
GROUP BY
    T2.school_name
ORDER BY
    '学生总数' DESC;
    
    
SELECT
    T2.cour_name AS '课程名称',
    AVG(T1.sc_score) AS '平均分'
FROM
    SC AS T1
JOIN
    Course AS T2 ON T1.sc_course_id = T2.cour_id
GROUP BY
    T2.cour_name
HAVING
    AVG(T1.sc_score) IS NOT NULL 
ORDER BY
    AVG(T1.sc_score) DESC
LIMIT 3;
    
    

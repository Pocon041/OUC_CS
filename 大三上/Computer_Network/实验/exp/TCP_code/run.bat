@echo off
cd /d "%~dp0"
echo Current directory: %cd%

set JAVA_HOME=C:\Program Files (x86)\Java\jdk1.6.0_45
set PATH=%JAVA_HOME%\bin;%PATH%

echo Using Java:
java -version

echo Compiling...
javac -encoding UTF-8 -cp "lib\TCP_TestSys_Linux.jar" -d bin -sourcepath src src\com\ouc\tcp\test\*.java
if %errorlevel% neq 0 (
    echo Compilation failed!
    pause
    exit /b 1
)
echo Running...
java -cp "bin;lib\TCP_TestSys_Linux.jar" com.ouc.tcp.test.TestRun
pause

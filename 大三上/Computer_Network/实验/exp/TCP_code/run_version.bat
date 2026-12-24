@echo off
cd /d "%~dp0"

set "JAVA_HOME=C:\Program Files (x86)\Java\jdk1.6.0_45"
set "PATH=%JAVA_HOME%\bin;%PATH%"

echo ========================================
echo   TCP RDT Protocol Experiment
echo ========================================
echo.
echo Select version to run:
echo   1 - RDT 1.0 (Reliable Channel)
echo   2 - RDT 2.0 (Bit Errors, ACK/NAK)
echo   3 - RDT 2.1 (Handle Corrupt ACK/NAK)
echo   4 - RDT 2.2 (ACK Only, No NAK)
echo   5 - RDT 3.0 (Timeout Retransmit)
echo   6 - SR (Selective Repeat)
echo.
set /p VER="Enter version (1-6): "

echo.
echo Updating version to %VER%...

powershell -Command "$content = Get-Content 'src\com\ouc\tcp\test\TCP_Sender.java' -Raw; $content = $content -replace 'VERSION = [0-9]+;', 'VERSION = %VER%;'; Set-Content 'src\com\ouc\tcp\test\TCP_Sender.java' $content -NoNewline"

powershell -Command "$content = Get-Content 'src\com\ouc\tcp\test\TCP_Receiver.java' -Raw; $content = $content -replace 'VERSION = [0-9]+;', 'VERSION = %VER%;'; Set-Content 'src\com\ouc\tcp\test\TCP_Receiver.java' $content -NoNewline"

echo Compiling...
javac -encoding UTF-8 -cp "lib\TCP_TestSys_Linux.jar" -d bin -sourcepath src src\com\ouc\tcp\test\*.java
if %errorlevel% neq 0 (
    echo Compilation failed!
    pause
    exit /b 1
)

if exist recvData.txt del recvData.txt

echo.
echo Running RDT %VER%...
echo Log will be saved to: log_rdt%VER%.txt
echo.

java -cp "bin;lib\TCP_TestSys_Linux.jar" com.ouc.tcp.test.TestRun

if exist recvData.txt (
    copy recvData.txt log_rdt%VER%.txt >nul
    echo.
    echo Log saved to log_rdt%VER%.txt
)

pause

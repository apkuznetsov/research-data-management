@ECHO OFF
REM Requires "mvn -B package" from the repository root (see README).
start java -jar "%~dp0..\..\ddss-device\target\ddss-device-0.0.1-jar-with-dependencies.jar"

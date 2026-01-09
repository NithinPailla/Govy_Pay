@echo off
REM Copies .aspx files to Project dir, .dll files to bin dir
REM call "$(ProjectDir)Deploy_iPart.bat" "$(ProjectDir)" $(ProjectName) $(Configuration) $(TargetDir) $(TargetPath) "JVP-IMAPP17" "IMIS_UAT"
REM SET DEST_SERVER=JBV-TST-IMIS-64 
REM SET DEST_SERVER=JVT-IMISUAT ; SET DEST_IMISDIR=IMIS_UAT
REM SET DEST_SERVER=JVP-IMAPP17
SETLOCAL

set PROJ_DIR=%1
set PROJ_NAME=%2
set DEPLOY2U=%3
set TARGETDIR=%4
set TARGETPATH=%5
set DEST_SERVER=%6
IF %DEST_SERVER%~==~ (SET DEST_SERVER=JBV-TST-IMIS-16)
set DEST_IMISDIR=%7
IF %DEST_IMISDIR%~==~ (SET DEST_IMISDIR=IMIS)

set WEB_ROOT=\\%DEST_SERVER%\c$\"Program Files (x86)"\"ASI"\"%DEST_IMISDIR%"\"Net"
set IPART_DEPLOY_PATH=%WEB_ROOT%\iParts\Custom\%PROJ_NAME%

set WEB_BIN=%WEB_ROOT%\bin
set PUBLISHER_BIN=\\%DEST_SERVER%\c$\AsiPlatform\Asi.Scheduler_%DEST_IMISDIR%\bin\

cd %PROJ_DIR%

REM Create iPart directory if it does not exist
IF NOT EXIST %IPART_DEPLOY_PATH% (MD %IPART_DEPLOY_PATH% && echo Created Directory %IPART_DEPLOY_PATH%)
xcopy /y /r %PROJ_NAME%Display.ascx %IPART_DEPLOY_PATH%
xcopy /y /r %PROJ_NAME%ConfigEdit.ascx %IPART_DEPLOY_PATH%
xcopy /y /r %PROJ_NAME%Help.htm %IPART_DEPLOY_PATH%
IF EXIST WebForm*.aspx (
	xcopy /y /r WebForm*.aspx %IPART_DEPLOY_PATH%
	echo Copied WebForm*.aspx to %IPART_DEPLOY_PATH%
)
echo Copied %PROJ_NAME%Display.ascx to %IPART_DEPLOY_PATH%

REM xcopy /y /r bin\%PROJ_NAME%.dll %WEB_BIN%
xcopy /y /r %TARGETPATH% %WEB_BIN% 		
REM xcopy /y /r bin\%PROJ_NAME%.dll.config %WEB_BIN%
xcopy /y /r %TARGETPATH%.config %WEB_BIN% 		
xcopy /y /r %TARGETDIR%%PROJ_NAME%.pdb %WEB_BIN%
echo Copied %TARGETPATH% to %WEB_BIN%

xcopy /y /r %TARGETPATH% %PUBLISHER_BIN%
xcopy /y /r %TARGETPATH%.config %PUBLISHER_BIN%
xcopy /y /r %TARGETDIR%%PROJ_NAME%.pdb %PUBLISHER_BIN%
echo Copied %TARGETPATH% to %PUBLISHER_BIN%

xcopy /y /r %TARGETPATH% %PROJ_DIR%..\bin\
xcopy /y /r %TARGETPATH%.config %PROJ_DIR%..\bin\
xcopy /y /r %TARGETDIR%%PROJ_NAME%.pdb %PROJ_DIR%..\bin\
echo Copied %TARGETPATH% to %PROJ_DIR%..\bin\

REM Only Deploy .ascx and .aspx files to U: when compiling for production
if NOT %DEPLOY2U%~==Release~ (
	echo "%DEPLOY2U% != Release: NOT Copying %PROJ_NAME%Display.ascx or Webform*.aspx to U:\01 - CIS Division Projects - 01\iMIS Project\iMIS Code and Reports\iMIS 2017 Custom Code"
	GOTO NORELEASE
)

REM NOTE: Have do perform SUBST here because path name is too long for batch file processing otherwise!!!
IF EXIST B:. (SUBST B: /D)
IF NOT EXIST B:. (SUBST B: "\\jbv-prd-files\CIS\01 - CIS Division Projects - 01\iMIS Project\iMIS Code and Reports\iMIS 2017 Custom Code\Program Files (x86)")

set REPOS_ROOT=B:\ASI\iMIS\Net
set REPOS_DEPLOY_PATH=%REPOS_ROOT%\iParts\Custom\%PROJ_NAME%\

if     %DEPLOY2U%~==Release~ (
	IF EXIST WebForm*.aspx (
		xcopy /y /r WebForm*.aspx %REPOS_DEPLOY_PATH%
		echo "%DEPLOY2U% Copied WebForm*.aspx to %REPOS_DEPLOY_PATH%"
	)
	xcopy /y /r %PROJ_NAME%Display.ascx %REPOS_DEPLOY_PATH%
	xcopy /y /r %PROJ_NAME%ConfigEdit.ascx %REPOS_DEPLOY_PATH%
	xcopy /y /r %PROJ_NAME%Help.htm %REPOS_DEPLOY_PATH%
	echo "%DEPLOY2U% Copied %PROJ_NAME%Display.ascx to %REPOS_DEPLOY_PATH%"

	REM Only Deploy .dll files to U: when compiling for production
    xcopy /y /r %TARGETPATH% %REPOS_ROOT%\bin\
    xcopy /y /r %TARGETPATH%.config %REPOS_ROOT%\bin\
    xcopy /y /r %TARGETDIR%%PROJ_NAME%.pdb %REPOS_ROOT%\bin\
    echo "%DEPLOY2U% Copied %PROJ_NAME%.dll to %REPOS_ROOT%\bin\"
)

IF EXIST B:. (SUBST B: /D)

:NORELEASE

echo .
echo Parameters:
:PARMSHIFT
echo %0
shift
if %0~==~ goto THEND
goto PARMSHIFT

"$(ProjectDir)Deploy_iPart.bat" 
"$(ProjectDir)" 
"$(TargetName)"       REM "Ascension.Utilities.Email" 
"JBV-TST-IMIS-16" 
"$(Configuration)" 
"$(TargetDir)"
"$(TargetPath)"

:THEND
echo Post-Build actions for %PROJ_NAME% are complete.
ENDLOCAL
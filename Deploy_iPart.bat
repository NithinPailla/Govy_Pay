REM WEB_ROOT = path to your web root folder
set PROJ_DIR=%1
set PROJ_NAME=%2
set DEST_SERVER=%3
IF %DEST_SERVER%~==~ (SET DEST_SERVER=JBV-TST-IMIS-16)
REM call "$(ProjectDir)Deploy_iPart.bat" "$(ProjectDir)" "GovPay"

set WEB_ROOT=\\%DEST_SERVER%\c$\"Program Files (x86)"\ASI\iMIS\Net
set IPART_DEPLOY_PATH=%WEB_ROOT%\iParts\Custom\%PROJ_NAME%
set WEB_BIN=%WEB_ROOT%\bin
set PUBLISHER_BIN=\\%DEST_SERVER%\c$\AsiPlatform\Asi.Scheduler_iMIS\bin\

cd %PROJ_DIR%

REM Create iPart directory if it does not exist
IF NOT EXIST %IPART_DEPLOY_PATH% (MD %IPART_DEPLOY_PATH%)
xcopy /y /r %PROJ_NAME%Display.ascx %IPART_DEPLOY_PATH%
echo Copied %PROJ_NAME%Display.ascx to %IPART_DEPLOY_PATH%
xcopy /y /r %PROJ_NAME%ConfigEdit.ascx %IPART_DEPLOY_PATH%
xcopy /y /r %PROJ_NAME%Help.htm %IPART_DEPLOY_PATH%

xcopy /y /r bin\%PROJ_NAME%.dll %WEB_BIN%
xcopy /y /r bin\%PROJ_NAME%.dll.config %WEB_BIN%
xcopy /y /r bin\%PROJ_NAME%.pdb %WEB_BIN%
echo Copied %PROJ_NAME%.dll to %WEB_BIN%

xcopy /y /r bin\%PROJ_NAME%.dll %PUBLISHER_BIN%
xcopy /y /r bin\%PROJ_NAME%.dll.config %PUBLISHER_BIN%
xcopy /y /r bin\%PROJ_NAME%.pdb %PUBLISHER_BIN%
echo Copied %PROJ_NAME%.dll to %PUBLISHER_BIN%

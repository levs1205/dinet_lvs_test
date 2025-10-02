@echo off
echo === PROBANDO WINDOWS SERVICE ORDERS ===
echo.
echo INSTRUCCIONES:
echo - El servicio procesara ordenes cada 30 segundos
echo - Escribe 'q' y presiona Enter para salir
echo.
cd /d "c:\Code\Evalutation\OrdenesCompra\Legacy\WindowsServiceOrders\WindowsServiceOrders\bin\Debug"
WindowsServiceOrders.exe
pause
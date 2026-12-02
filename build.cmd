@echo off 
echo "random" > resources/FILLER.exe
echo "random" > resources/kernel.elf
del resources\kernel.elf
echo "random" > resources/kernel.elf

echo LNXOS builder 
echo If it rebuilds again. let it it will re-compile the resources inside it
cosmos build -c release
del resources\kernel.elf
echo "random" > resources/FILLER.exe
echo "random" > resources/FILLER.exe
echo "random" > resources/FILLER.exe
copy output-x64\lnkrnl.elf resources\kernel.elf
echo "random" > resources/patata.exe
echo "random" > resources/FILLER.exe

echo "random" > resources/FILLER.exe

echo "random" > resources/patata.exe

echo "random" > resources/patata.exe
echo "random" > resources/patata.exe
echo "random" > resources/patata.exe

echo "random" > resources/patata.exe
cosmos build -c release
echo "random" > resources/FILLER.exe
echo "random" > resources/FILLER.exe
echo "random" > resources/FILLER.exe
echo "random" > resources/FILLER.exe


#!/usr/bin/env bash

rm -rf ./Ultima/bin
rm -rf ./UOArchitect/OrbServerSDK/bin
rm -rf ./UOArchitect/PictureViewer/bin
rm -rf ./UOArchitect/UOArchitectInterfaces/bin
rm -rf ./UOArchitect/bin
rm -rf ./Region-Editor/bin
rm -rf ./UoFiddler/Controls/bin
rm -rf ./UoFiddler/bin
rm -rf ./WinControls2/bin
rm -rf ./Ultima/obj
rm -rf ./UOArchitect/OrbServerSDK/obj
rm -rf ./UOArchitect/PictureViewer/obj
rm -rf ./UOArchitect/UOArchitect/obj
rm -rf ./UOArchitect/UOArchitectInterfaces/obj
rm -rf ./Region-Editor/obj
rm -rf ./UoFiddler/ComparePlugin/obj
rm -rf ./UoFiddler/Controls/obj
rm -rf ./UoFiddler/FiddlerPlugin/obj
rm -rf ./UoFiddler/MapToImg/obj
rm -rf ./UoFiddler/MassImportPlugin/obj
rm -rf ./UoFiddler/MultiEditor/obj
rm -rf ./UoFiddler/UOPPacker/obj
rm -rf ./UoFiddler/UoFiddler/obj
rm -rf ./WinControls2/obj

msbuild UoFiddler.sln /p:Configuration=Release > UoFiddler.log 2>&1
msbuild UoFiddler.sln /p:Configuration=Debug > UoFiddler.log 2>&1
msbuild UOArchitect.sln /p:Configuration=Release > UOArchitect.log 2>&1
msbuild UOArchitect.sln /p:Configuration=Debug > UOArchitect.log 2>&1
msbuild RegionEditor.sln /p:Configuration=Release > RegionEditor.log 2>&1
msbuild RegionEditor.sln /p:Configuration=Debug > RegionEditor.log 2>&1
echo "UoFiddler build complete"
grep "Warning" UoFiddler.log
grep "Error" UoFiddler.log
echo "UOArchitect build complete"
grep "Warning" UOArchitect.log
grep "Error" UOArchitect.log
echo "RegionEditor build complete"
grep "Warning" RegionEditor.log
grep "Error" RegionEditor.log
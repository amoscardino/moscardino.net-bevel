#!/bin/sh

# This file exists only for Cloudflare pages to run, since `dotnet` is not available by default.

curl -sSL https://dot.net/v1/dotnet-install.sh > dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh -c 10.0 -InstallDir ./dotnet
./dotnet/dotnet --version
./dotnet/dotnet run -c Release -- --bevel-build dist

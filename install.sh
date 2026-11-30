set -e
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o out
mkdir -p ~/.local/bin
cp out/Fern ~/.local/bin/Fern
echo "Installed. Run: Fern"
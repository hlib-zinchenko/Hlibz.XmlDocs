#!/usr/bin/env bash
# Checks the packed packages the way consumers get them, which the tests can't: they reference
# the library projects. Builds, outside the repo, two projects:
#   Shared  a class library holding a documented record (nothing but GenerateDocumentationFile),
#   App     a console app referencing Shared and only Hlibz.XmlDocs.AI (Hlibz.XmlDocs comes with
#           it), which reads the record's summaries directly and through a JSON schema.
# App must describe Shared's record both from a plain build and published as a single file, where
# assemblies have no location on disk.
#
# Usage: check-packed-package.sh <directory holding the .nupkg files>
set -euo pipefail

artifacts="$(cd "$1" && pwd)"
package="$(ls "$artifacts"/Hlibz.XmlDocs.AI.[0-9]*.nupkg)"
version="$(basename "$package" .nupkg)"
version="${version#Hlibz.XmlDocs.AI.}"

# The physical path: restore drops a project reference reached through a symlink (macOS /var).
work="$(cd "$(mktemp -d)" && pwd -P)"
trap 'rm -rf "$work"' EXIT
# Its own package cache: the packed version must never land in the machine-wide one.
export NUGET_PACKAGES="$work/packages"

# The packages only from the fresh pack; Microsoft.Extensions.AI.Abstractions from nuget.org.
cat > "$work/nuget.config" <<EOF
<configuration>
  <packageSources>
    <clear />
    <add key="artifacts" value="$artifacts" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="artifacts">
      <package pattern="Hlibz.XmlDocs*" />
    </packageSource>
    <packageSource key="nuget.org">
      <package pattern="*" />
    </packageSource>
  </packageSourceMapping>
</configuration>
EOF

mkdir "$work/Shared" "$work/App"

cat > "$work/Shared/Shared.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>
</Project>
EOF

cat > "$work/Shared/Thing.cs" <<'EOF'
namespace Shared;

/// <summary>A thing worth describing.</summary>
/// <param name="Name">Gets the name of the thing.</param>
public sealed record Thing(string Name);
EOF

cat > "$work/App/App.csproj" <<EOF
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Hlibz.XmlDocs.AI" Version="$version" />
    <ProjectReference Include="../Shared/Shared.csproj" />
  </ItemGroup>
</Project>
EOF

cat > "$work/App/Program.cs" <<'EOF'
using System.Text.Json;
using Hlibz.XmlDocs;
using Microsoft.Extensions.AI;
using Shared;

string? type = XmlDocumentation.TypeSummary(typeof(Thing));
string schema = AIJsonUtilities.CreateJsonSchema(
    typeof(Thing),
    serializerOptions: AIJsonUtilities.DefaultOptions,
    inferenceOptions: AIJsonSchemaCreateOptions.Default.WithXmlDocumentation()).GetRawText();

bool described = type == "A thing worth describing."
                 && schema.Contains("\"The name of the thing.\"", StringComparison.Ordinal);
Console.WriteLine(described ? "Thing is described." : $"Thing isn't described: {type}{Environment.NewLine}{schema}");
return described ? 0 : 1;
EOF

echo "Checking Hlibz.XmlDocs.AI $version from $artifacts"
echo "Plain build:"
dotnet run --project "$work/App/App.csproj"

echo "Single file:"
dotnet publish "$work/App/App.csproj" \
  --use-current-runtime \
  --self-contained false \
  -p:PublishSingleFile=true \
  --output "$work/single"
"$work/single/App"

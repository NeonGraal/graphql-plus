using System.Diagnostics;
using System.Reflection;
using Shouldly;
using Xunit;

namespace GqlPlus.Packages;

public class GeneratorPackageTests
{
  private const string Schema = "category { Query }\noutput Query { }\n";

  private const string Source = """
    namespace GqlPlus.Consumer;

    [GqlpGenerator(GqlpGeneratorType.Interface)]
    public interface IGqlpInterfaceBase { }

    [GqlpGenerator(GqlpGeneratorType.Model)]
    public class GqlpModelBase { }
    """;

  [Fact]
  public async Task Build_ConsumerWithGeneratorPackage_GeneratesSource()
  {
    string version = Metadata("GqlPlusPackageVersion");
    string feed = Metadata("GqlPlusPackageFeed");
    string dir = Path.Combine(Path.GetTempPath(), "gqlplus-generator-package-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);

    try {
      await File.WriteAllTextAsync(Path.Combine(dir, "nuget.config"), NuGetConfig(feed), TestContext.Current.CancellationToken);
      await File.WriteAllTextAsync(Path.Combine(dir, "Consumer.csproj"), Project(version), TestContext.Current.CancellationToken);
      await File.WriteAllTextAsync(Path.Combine(dir, "Source.cs"), Source, TestContext.Current.CancellationToken);
      await File.WriteAllTextAsync(Path.Combine(dir, "Schema.graphql+"), Schema, TestContext.Current.CancellationToken);

      (int exitCode, string output) = await Build(dir);

      exitCode.ShouldBe(0, output);

      string[] generated = Directory.GetFiles(Path.Combine(dir, "generated"), "*.cs", SearchOption.AllDirectories)
        .Where(f => f.Contains("GqlpGenerator", StringComparison.Ordinal))
        .ToArray();
      generated.ShouldNotBeEmpty(output);
      generated.Select(File.ReadAllText).ShouldContain(t => t.Contains("Query", StringComparison.Ordinal));
    } finally {
      Directory.Delete(dir, true);
    }
  }

  private static string Metadata(string key)
    => typeof(GeneratorPackageTests).Assembly
      .GetCustomAttributes<AssemblyMetadataAttribute>()
      .Single(a => a.Key == key)
      .Value ?? throw new InvalidOperationException($"Missing assembly metadata '{key}'.");

  private static async Task<(int ExitCode, string Output)> Build(string dir)
  {
    ProcessStartInfo info = new("dotnet", "build --nologo") {
      WorkingDirectory = dir,
      RedirectStandardOutput = true,
      RedirectStandardError = true,
    };
    info.Environment["DOTNET_NOLOGO"] = "1";
    info.Environment["DOTNET_SKIP_FIRST_TIME_EXPERIENCE"] = "1";

    using Process process = Process.Start(info)!;
    Task<string> output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
    Task<string> error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
    await process.WaitForExitAsync(TestContext.Current.CancellationToken);

    return (process.ExitCode, await output + await error);
  }

  private static string NuGetConfig(string feed)
    => $"""
      <?xml version="1.0" encoding="utf-8"?>
      <configuration>
        <packageSources>
          <clear />
          <add key="local-packages" value="{feed}" />
          <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
        </packageSources>
        <packageSourceMapping>
          <packageSource key="local-packages">
            <package pattern="GqlPlus.*" />
          </packageSource>
          <packageSource key="nuget.org">
            <package pattern="*" />
          </packageSource>
        </packageSourceMapping>
      </configuration>
      """;

  private static string Project(string version)
    => $"""
      <Project Sdk="Microsoft.NET.Sdk">
        <PropertyGroup>
          <TargetFramework>netstandard2.0</TargetFramework>
          <LangVersion>latest</LangVersion>
          <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
          <CompilerGeneratedFilesOutputPath>generated</CompilerGeneratedFilesOutputPath>
        </PropertyGroup>
        <ItemGroup>
          <PackageReference Include="GqlPlus.Generators" Version="{version}" />
          <AdditionalFiles Include="Schema.graphql+" />
        </ItemGroup>
      </Project>
      """;
}

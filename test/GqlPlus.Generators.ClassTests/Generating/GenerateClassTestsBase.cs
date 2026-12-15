namespace GqlPlus.Generating;

public class GenerateClassTestsBase
  : SubstituteBase
{
  internal const string TestPrefix = "tst";

  internal static GqlpGeneratorContext Context(
    GqlpBaseType baseType = GqlpBaseType.Class,
    GqlpGeneratorType generatorType = GqlpGeneratorType.Model
  ) => new("testPath",
    new("testNamespace", TestPrefix)) {
    GeneratorName = "TestGenerator",
    GeneratorVersion = "1.0.0",
    GeneratorOptions = new("testNamespace.testClass", baseType, generatorType),
  };

  internal void SkipBuiltInTypes(params string[] typeNames)
  {
    string[] builtIn = [.. typeNames.Intersect(BuiltIn.Internal.Concat(BuiltIn.Basic).SelectMany(t => t.NameAndAliases()))];

    this.SkipIf(builtIn.Length > 0, $"The following built-in types were included in the test: {string.Join(", ", builtIn)}");
  }

  internal static IGenerator<T> GFor<T>()
    where T : IAstError
    => A.Of<IGenerator<T>>();
}

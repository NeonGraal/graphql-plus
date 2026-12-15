//HintName: test_alt-enum+Output_Dec.gen.cs
// Generated from {CurrentDirectory}alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAltEnumOutpDecoder : NullDecoder<testEnumAltEnumOutp>
{
  public string altEnumOutp { get; set; } = default!;

  internal static testEnumAltEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_enum_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_enum_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumAltEnumOutp>(testEnumAltEnumOutpDecoder.Factory);
}

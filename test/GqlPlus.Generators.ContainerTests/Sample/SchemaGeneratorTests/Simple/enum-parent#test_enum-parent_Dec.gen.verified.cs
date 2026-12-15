//HintName: test_enum-parent_Dec.gen.cs
// Generated from {CurrentDirectory}enum-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntDecoder : NullDecoder<testEnumPrnt>
{
  public string prnt_enumPrnt { get; set; } = default!;
  public string enumPrnt { get; set; } = default!;

  internal static testEnumPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntDecoder : NullDecoder<testPrntEnumPrnt>
{
  public string prnt_enumPrnt { get; set; } = default!;

  internal static testPrntEnumPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumPrnt>(testEnumPrntDecoder.Factory)
      .AddDecoder<testPrntEnumPrnt>(testPrntEnumPrntDecoder.Factory);
}

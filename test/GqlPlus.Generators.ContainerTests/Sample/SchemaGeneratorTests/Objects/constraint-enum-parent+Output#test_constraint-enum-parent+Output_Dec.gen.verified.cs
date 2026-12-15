//HintName: test_constraint-enum-parent+Output_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumPrntOutpDecoder : NullDecoder<testEnumCnstEnumPrntOutp>
{
  public string parentCnstEnumPrntOutp { get; set; } = default!;
  public string cnstEnumPrntOutp { get; set; } = default!;

  internal static testEnumCnstEnumPrntOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParentCnstEnumPrntOutpDecoder : NullDecoder<testParentCnstEnumPrntOutp>
{
  public string parentCnstEnumPrntOutp { get; set; } = default!;

  internal static testParentCnstEnumPrntOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_parent_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_enum_parent_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumCnstEnumPrntOutp>(testEnumCnstEnumPrntOutpDecoder.Factory)
      .AddDecoder<testParentCnstEnumPrntOutp>(testParentCnstEnumPrntOutpDecoder.Factory);
}

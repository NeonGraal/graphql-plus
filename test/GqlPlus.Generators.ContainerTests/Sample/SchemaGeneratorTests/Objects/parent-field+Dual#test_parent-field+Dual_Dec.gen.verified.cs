//HintName: test_parent-field+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}parent-field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntFieldDualDecoder : NullDecoder<ItestPrntFieldDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testPrntFieldDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntFieldDualDecoder : NullDecoder<ItestRefPrntFieldDualObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testRefPrntFieldDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_field_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_parent_field_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestPrntFieldDualObject>(testPrntFieldDualDecoder.Factory)
      .AddDecoder<ItestRefPrntFieldDualObject>(testRefPrntFieldDualDecoder.Factory);
}

//HintName: test_field-simple+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldSmplDualDecoder : NullDecoder<ItestFieldSmplDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFieldSmplDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_simple_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_simple_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldSmplDualObject>(testFieldSmplDualDecoder.Factory);
}

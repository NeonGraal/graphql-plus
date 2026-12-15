//HintName: test_field+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualDecoder : NullDecoder<ItestFieldDualObject>
{
  public string Field { get; set; } = default!;

  internal static testFieldDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldDualObject>(testFieldDualDecoder.Factory);
}

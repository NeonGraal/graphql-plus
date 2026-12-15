//HintName: test_field-descr+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDescrDualDecoder : NullDecoder<ItestFieldDescrDualObject>
{
  public string Field { get; set; } = default!;

  internal static testFieldDescrDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_descr_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_descr_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldDescrDualObject>(testFieldDescrDualDecoder.Factory);
}

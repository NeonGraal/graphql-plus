//HintName: test_field-type-descr+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldTypeDescrDualDecoder : NullDecoder<ItestFieldTypeDescrDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFieldTypeDescrDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_type_descr_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_type_descr_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldTypeDescrDualObject>(testFieldTypeDescrDualDecoder.Factory);
}

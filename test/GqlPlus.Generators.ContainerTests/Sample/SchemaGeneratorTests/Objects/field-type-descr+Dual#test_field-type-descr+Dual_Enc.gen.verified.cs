//HintName: test_field-type-descr+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldTypeDescrDualEncoder : IEncoder<ItestFieldTypeDescrDualObject>
{
  public IGqlpValue Encode(ItestFieldTypeDescrDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldTypeDescrDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_type_descr_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_type_descr_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldTypeDescrDualObject>(testFieldTypeDescrDualEncoder.Factory);
}

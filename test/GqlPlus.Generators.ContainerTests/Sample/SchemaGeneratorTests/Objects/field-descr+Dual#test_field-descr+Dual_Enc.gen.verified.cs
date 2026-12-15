//HintName: test_field-descr+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDescrDualEncoder : IEncoder<ItestFieldDescrDualObject>
{
  public IGqlpValue Encode(ItestFieldDescrDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldDescrDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_descr_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_descr_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldDescrDualObject>(testFieldDescrDualEncoder.Factory);
}

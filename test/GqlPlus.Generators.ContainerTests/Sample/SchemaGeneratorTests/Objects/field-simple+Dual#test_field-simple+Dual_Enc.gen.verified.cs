//HintName: test_field-simple+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldSmplDualEncoder : IEncoder<ItestFieldSmplDualObject>
{
  public IGqlpValue Encode(ItestFieldSmplDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldSmplDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_simple_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_simple_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldSmplDualObject>(testFieldSmplDualEncoder.Factory);
}

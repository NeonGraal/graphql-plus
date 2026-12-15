//HintName: test_field+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualEncoder : IEncoder<ItestFieldDualObject>
{
  public IGqlpValue Encode(ItestFieldDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldDualObject>(testFieldDualEncoder.Factory);
}

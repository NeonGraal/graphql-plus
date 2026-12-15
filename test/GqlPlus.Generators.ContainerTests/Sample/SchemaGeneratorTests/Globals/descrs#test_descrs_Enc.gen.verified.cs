//HintName: test_descrs_Enc.gen.cs
// Generated from {CurrentDirectory}descrs.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descrs;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDscrsEncoder : IEncoder<ItestDscrsObject>
{
  public IGqlpValue Encode(ItestDscrsObject input)
    => new GqlpUnit();

  internal static testDscrsEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_descrsEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descrsEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDscrsObject>(testDscrsEncoder.Factory);
}

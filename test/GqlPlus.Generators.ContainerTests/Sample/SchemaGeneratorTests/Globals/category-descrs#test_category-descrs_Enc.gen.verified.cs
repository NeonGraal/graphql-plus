//HintName: test_category-descrs_Enc.gen.cs
// Generated from {CurrentDirectory}category-descrs.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_descrs;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrDscrsEncoder : IEncoder<ItestCtgrDscrsObject>
{
  public IGqlpValue Encode(ItestCtgrDscrsObject input)
    => new GqlpUnit();

  internal static testCtgrDscrsEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_descrsEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_descrsEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrDscrsObject>(testCtgrDscrsEncoder.Factory);
}

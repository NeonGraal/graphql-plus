//HintName: test_category-output_Enc.gen.cs
// Generated from {CurrentDirectory}category-output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrOutpEncoder : IEncoder<ItestCtgrOutpObject>
{
  public IGqlpValue Encode(ItestCtgrOutpObject input)
    => new GqlpUnit();

  internal static testCtgrOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_outputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_outputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrOutpObject>(testCtgrOutpEncoder.Factory);
}

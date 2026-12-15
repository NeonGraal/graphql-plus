//HintName: test_category-output-optional_Enc.gen.cs
// Generated from {CurrentDirectory}category-output-optional.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_output_optional;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrOutpOptlEncoder : IEncoder<ItestCtgrOutpOptlObject>
{
  public IGqlpValue Encode(ItestCtgrOutpOptlObject input)
    => new GqlpUnit();

  internal static testCtgrOutpOptlEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_output_optionalEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_output_optionalEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrOutpOptlObject>(testCtgrOutpOptlEncoder.Factory);
}

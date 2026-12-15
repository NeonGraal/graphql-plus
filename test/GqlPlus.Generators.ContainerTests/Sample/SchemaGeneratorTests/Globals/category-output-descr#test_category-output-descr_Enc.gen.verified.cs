//HintName: test_category-output-descr_Enc.gen.cs
// Generated from {CurrentDirectory}category-output-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_output_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrOutpDescrEncoder : IEncoder<ItestCtgrOutpDescrObject>
{
  public IGqlpValue Encode(ItestCtgrOutpDescrObject input)
    => new GqlpUnit();

  internal static testCtgrOutpDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_output_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_output_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrOutpDescrObject>(testCtgrOutpDescrEncoder.Factory);
}

//HintName: test_category-descr_Enc.gen.cs
// Generated from {CurrentDirectory}category-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrDescrEncoder : IEncoder<ItestCtgrDescrObject>
{
  public IGqlpValue Encode(ItestCtgrDescrObject input)
    => new GqlpUnit();

  internal static testCtgrDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrDescrObject>(testCtgrDescrEncoder.Factory);
}

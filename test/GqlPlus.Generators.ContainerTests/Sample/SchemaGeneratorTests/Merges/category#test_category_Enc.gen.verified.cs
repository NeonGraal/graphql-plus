//HintName: test_category_Enc.gen.cs
// Generated from {CurrentDirectory}category.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrEncoder : IEncoder<ItestCtgrObject>
{
  public IGqlpValue Encode(ItestCtgrObject input)
    => new GqlpUnit();

  internal static testCtgrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_categoryEncoders
{
  public static IEncoderRepositoryBuilder Addtest_categoryEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrObject>(testCtgrEncoder.Factory);
}

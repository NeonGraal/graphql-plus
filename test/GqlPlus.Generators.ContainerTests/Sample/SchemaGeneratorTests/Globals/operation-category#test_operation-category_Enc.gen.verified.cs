//HintName: test_operation-category_Enc.gen.cs
// Generated from {CurrentDirectory}operation-category.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_category;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCatOprCtgrEncoder : IEncoder<ItestCatOprCtgrObject>
{
  public IGqlpValue Encode(ItestCatOprCtgrObject input)
    => new GqlpUnit();

  internal static testCatOprCtgrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operation_categoryEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_categoryEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprCtgrObject>(testCatOprCtgrEncoder.Factory);
}

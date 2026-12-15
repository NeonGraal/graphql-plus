//HintName: test_category-output-list_Enc.gen.cs
// Generated from {CurrentDirectory}category-output-list.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_output_list;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrOutpListEncoder : IEncoder<ItestCtgrOutpListObject>
{
  public IGqlpValue Encode(ItestCtgrOutpListObject input)
    => new GqlpUnit();

  internal static testCtgrOutpListEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_output_listEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_output_listEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrOutpListObject>(testCtgrOutpListEncoder.Factory);
}

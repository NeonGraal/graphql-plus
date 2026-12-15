//HintName: test_category-output-dict_Enc.gen.cs
// Generated from {CurrentDirectory}category-output-dict.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_output_dict;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrOutpDictEncoder : IEncoder<ItestCtgrOutpDictObject>
{
  public IGqlpValue Encode(ItestCtgrOutpDictObject input)
    => new GqlpUnit();

  internal static testCtgrOutpDictEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_output_dictEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_output_dictEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrOutpDictObject>(testCtgrOutpDictEncoder.Factory);
}

//HintName: test_category-mod_Enc.gen.cs
// Generated from {CurrentDirectory}category-mod.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_mod;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testCtgrModEncoder : IEncoder<ItestCtgrModObject>
{
  public IGqlpValue Encode(ItestCtgrModObject input)
    => new GqlpUnit();

  internal static testCtgrModEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_category_modEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_modEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrModObject>(testCtgrModEncoder.Factory);
}

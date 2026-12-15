//HintName: test_operation-domain-mods_Enc.gen.cs
// Generated from {CurrentDirectory}operation-domain-mods.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_domain_mods;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testCatOprDmnModsEncoder : IEncoder<ItestCatOprDmnModsObject>
{
  public IGqlpValue Encode(ItestCatOprDmnModsObject input)
    => new GqlpUnit();

  internal static testCatOprDmnModsEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_operation_domain_modsEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_domain_modsEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprDmnModsObject>(testCatOprDmnModsEncoder.Factory);
}

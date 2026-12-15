//HintName: test_descr-between_Enc.gen.cs
// Generated from {CurrentDirectory}descr-between.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_between;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDescrBtwnEncoder : IEncoder<ItestDescrBtwnObject>
{
  public IGqlpValue Encode(ItestDescrBtwnObject input)
    => new GqlpUnit();

  internal static testDescrBtwnEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_descr_betweenEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descr_betweenEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrBtwnObject>(testDescrBtwnEncoder.Factory);
}

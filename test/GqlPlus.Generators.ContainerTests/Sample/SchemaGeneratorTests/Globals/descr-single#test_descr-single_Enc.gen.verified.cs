//HintName: test_descr-single_Enc.gen.cs
// Generated from {CurrentDirectory}descr-single.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_single;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDescrSnglEncoder : IEncoder<ItestDescrSnglObject>
{
  public IGqlpValue Encode(ItestDescrSnglObject input)
    => new GqlpUnit();

  internal static testDescrSnglEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_descr_singleEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descr_singleEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrSnglObject>(testDescrSnglEncoder.Factory);
}

//HintName: test_descr_Enc.gen.cs
// Generated from {CurrentDirectory}descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDescrEncoder : IEncoder<ItestDescrObject>
{
  public IGqlpValue Encode(ItestDescrObject input)
    => new GqlpUnit();

  internal static testDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrObject>(testDescrEncoder.Factory);
}

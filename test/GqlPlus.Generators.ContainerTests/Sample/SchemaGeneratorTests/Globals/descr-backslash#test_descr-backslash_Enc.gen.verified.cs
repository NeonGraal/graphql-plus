//HintName: test_descr-backslash_Enc.gen.cs
// Generated from {CurrentDirectory}descr-backslash.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_backslash;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDescrBcksEncoder : IEncoder<ItestDescrBcksObject>
{
  public IGqlpValue Encode(ItestDescrBcksObject input)
    => new GqlpUnit();

  internal static testDescrBcksEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_descr_backslashEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descr_backslashEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrBcksObject>(testDescrBcksEncoder.Factory);
}

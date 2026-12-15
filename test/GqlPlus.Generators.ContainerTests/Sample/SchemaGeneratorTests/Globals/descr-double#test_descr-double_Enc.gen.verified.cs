//HintName: test_descr-double_Enc.gen.cs
// Generated from {CurrentDirectory}descr-double.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr_double;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDescrDblEncoder : IEncoder<ItestDescrDblObject>
{
  public IGqlpValue Encode(ItestDescrDblObject input)
    => new GqlpUnit();

  internal static testDescrDblEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_descr_doubleEncoders
{
  public static IEncoderRepositoryBuilder Addtest_descr_doubleEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDescrDblObject>(testDescrDblEncoder.Factory);
}

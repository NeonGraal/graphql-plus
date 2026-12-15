//HintName: test_object+Output_Enc.gen.cs
// Generated from {CurrentDirectory}object+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjOutpEncoder : IEncoder<ItestObjOutpObject>
{
  public IGqlpValue Encode(ItestObjOutpObject input)
    => new GqlpUnit();

  internal static testObjOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjOutpObject>(testObjOutpEncoder.Factory);
}

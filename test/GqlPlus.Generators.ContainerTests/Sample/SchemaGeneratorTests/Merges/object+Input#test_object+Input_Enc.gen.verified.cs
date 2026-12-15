//HintName: test_object+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjInpEncoder : IEncoder<ItestObjInpObject>
{
  public IGqlpValue Encode(ItestObjInpObject input)
    => new GqlpUnit();

  internal static testObjInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjInpObject>(testObjInpEncoder.Factory);
}

//HintName: test_object-alt-enum+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumInpEncoder : IEncoder<ItestObjAltEnumInpObject>
{
  public IGqlpValue Encode(ItestObjAltEnumInpObject input)
    => new GqlpUnit();

  internal static testObjAltEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_enum_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alt_enum_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAltEnumInpObject>(testObjAltEnumInpEncoder.Factory);
}

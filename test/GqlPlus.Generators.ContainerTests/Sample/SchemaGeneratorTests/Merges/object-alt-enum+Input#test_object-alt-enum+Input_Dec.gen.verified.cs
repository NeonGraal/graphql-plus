//HintName: test_object-alt-enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumInpDecoder : NullDecoder<ItestObjAltEnumInpObject>
{

  internal static testObjAltEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_alt_enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjAltEnumInpObject>(testObjAltEnumInpDecoder.Factory);
}

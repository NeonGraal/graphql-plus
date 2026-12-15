//HintName: test_alt-descr+Input_Dec.gen.cs
// Generated from {CurrentDirectory}alt-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDescrInpDecoder : NullDecoder<ItestAltDescrInpObject>
{

  internal static testAltDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_descr_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_descr_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltDescrInpObject>(testAltDescrInpDecoder.Factory);
}

//HintName: test_alt-simple+Input_Dec.gen.cs
// Generated from {CurrentDirectory}alt-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltSmplInpDecoder : NullDecoder<ItestAltSmplInpObject>
{

  internal static testAltSmplInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_simple_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_simple_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltSmplInpObject>(testAltSmplInpDecoder.Factory);
}

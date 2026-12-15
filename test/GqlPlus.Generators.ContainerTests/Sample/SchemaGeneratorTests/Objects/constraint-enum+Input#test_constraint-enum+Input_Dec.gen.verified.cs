//HintName: test_constraint-enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstEnumInpDecoder : NullDecoder<ItestCnstEnumInpObject>
{

  internal static testCnstEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstEnumInpDecoder<TType>
{
  public TType Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumInpDecoder : NullDecoder<testEnumCnstEnumInp>
{
  public string cnstEnumInp { get; set; } = default!;

  internal static testEnumCnstEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstEnumInpObject>(testCnstEnumInpDecoder.Factory)
      .AddDecoder<testEnumCnstEnumInp>(testEnumCnstEnumInpDecoder.Factory);
}

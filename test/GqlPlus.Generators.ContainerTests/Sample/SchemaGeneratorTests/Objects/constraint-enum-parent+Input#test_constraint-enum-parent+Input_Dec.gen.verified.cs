//HintName: test_constraint-enum-parent+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstEnumPrntInpDecoder : NullDecoder<ItestCnstEnumPrntInpObject>
{

  internal static testCnstEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstEnumPrntInpDecoder<TType>
{
  public TType Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumPrntInpDecoder : NullDecoder<testEnumCnstEnumPrntInp>
{
  public string parentCnstEnumPrntInp { get; set; } = default!;
  public string cnstEnumPrntInp { get; set; } = default!;

  internal static testEnumCnstEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParentCnstEnumPrntInpDecoder : NullDecoder<testParentCnstEnumPrntInp>
{
  public string parentCnstEnumPrntInp { get; set; } = default!;

  internal static testParentCnstEnumPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_parent_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_enum_parent_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstEnumPrntInpObject>(testCnstEnumPrntInpDecoder.Factory)
      .AddDecoder<testEnumCnstEnumPrntInp>(testEnumCnstEnumPrntInpDecoder.Factory)
      .AddDecoder<testParentCnstEnumPrntInp>(testParentCnstEnumPrntInpDecoder.Factory);
}

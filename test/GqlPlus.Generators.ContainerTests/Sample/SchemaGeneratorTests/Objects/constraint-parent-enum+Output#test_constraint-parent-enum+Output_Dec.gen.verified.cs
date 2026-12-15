//HintName: test_constraint-parent-enum+Output_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstPrntEnumOutpDecoder : NullDecoder<testEnumCnstPrntEnumOutp>
{
  public string parentCnstPrntEnumOutp { get; set; } = default!;
  public string cnstPrntEnumOutp { get; set; } = default!;

  internal static testEnumCnstPrntEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParentCnstPrntEnumOutpDecoder : NullDecoder<testParentCnstPrntEnumOutp>
{
  public string parentCnstPrntEnumOutp { get; set; } = default!;

  internal static testParentCnstPrntEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_parent_enum_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_parent_enum_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumCnstPrntEnumOutp>(testEnumCnstPrntEnumOutpDecoder.Factory)
      .AddDecoder<testParentCnstPrntEnumOutp>(testParentCnstPrntEnumOutpDecoder.Factory);
}

//HintName: test_constraint-enum+Output_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumOutpDecoder : NullDecoder<testEnumCnstEnumOutp>
{
  public string cnstEnumOutp { get; set; } = default!;

  internal static testEnumCnstEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_enum_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumCnstEnumOutp>(testEnumCnstEnumOutpDecoder.Factory);
}

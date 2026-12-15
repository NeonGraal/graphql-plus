//HintName: test_object-field-alias+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldAliasInpDecoder : NullDecoder<ItestObjFieldAliasInpObject>
{
  public ItestFldObjFieldAliasInp Field { get; set; } = default!;

  internal static testObjFieldAliasInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldAliasInpDecoder : NullDecoder<ItestFldObjFieldAliasInpObject>
{

  internal static testFldObjFieldAliasInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_alias_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_field_alias_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjFieldAliasInpObject>(testObjFieldAliasInpDecoder.Factory)
      .AddDecoder<ItestFldObjFieldAliasInpObject>(testFldObjFieldAliasInpDecoder.Factory);
}

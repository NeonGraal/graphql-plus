//HintName: test_object-field-type-alias+Output_Enc.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldTypeAliasOutpEncoder : IEncoder<ItestObjFieldTypeAliasOutpObject>
{
  public IGqlpValue Encode(ItestObjFieldTypeAliasOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldTypeAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_type_alias_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_field_type_alias_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjFieldTypeAliasOutpObject>(testObjFieldTypeAliasOutpEncoder.Factory);
}

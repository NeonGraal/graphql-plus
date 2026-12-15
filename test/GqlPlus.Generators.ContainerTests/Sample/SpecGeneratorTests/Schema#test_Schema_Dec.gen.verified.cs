//HintName: test_Schema_Dec.gen.cs
// Generated from {CurrentDirectory}Schema.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Schema;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ReqDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OptDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ListDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DictDecoder<TK,TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_MapDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ArrayDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_IfElseDecoder<TT>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_SetDecoder<TK>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_MaskDecoder<TK>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_KeyDecoder : NullDecoder<Itest_Key>
{

  internal static test_KeyDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class objectDecoder : NullDecoder<objectObject>
{

  internal static objectDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_SchemaDecoders
{
  public static IDecoderRepositoryBuilder Addtest_SchemaDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<Itest_Key>(test_KeyDecoder.Factory)
      .AddDecoder<objectObject>(objectDecoder.Factory);
}

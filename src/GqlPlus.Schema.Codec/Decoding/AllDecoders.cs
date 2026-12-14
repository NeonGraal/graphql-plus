namespace GqlPlus.Decoding;

public static class AllDecoders
{
  internal static IDecoderRepositoryBuilder AddSchemaDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .CommonDecoders()
      .SchemaDecoders();

  private static IDecoderRepositoryBuilder CommonDecoders(this IDecoderRepositoryBuilder builder)
    => builder
      .AddDecoder(BooleanDecoder.Factory)
      .AddDecoder(NumberDecoder.Factory)
      .AddDecoder(StringDecoder.Factory)
      .AddDecoder(ConstantDecoder.Factory)
      .AddDecoder(SimpleDecoder.Factory);

  private static IDecoderRepositoryBuilder SchemaDecoders(this IDecoderRepositoryBuilder builder)
    => builder
      .AddDecoder(EnumDecoder<CategoryOptionModel>.Factory)
      .AddDecoder(EnumDecoder<TypeKindModel>.Factory)
      .AddDecoder<INameFilterDecoder, string>(NameFilterModelDecoder.Factory)
      .AddDecoder(FilterModelDecoder.Factory)
      .AddDecoder(CategoryFilterModelDecoder.Factory)
      .AddDecoder(TypeFilterModelDecoder.Factory);
}

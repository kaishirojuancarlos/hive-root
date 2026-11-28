namespace hive.data;

using hive.data.constants;

public interface ConvertibleTo<Type>
{
	Type convert<T>()
		where T: Type;
}

public static class Conversions
{
	extension<Type>(Type instance)
		where Type: ConvertibleTo<byte[]>
	{
		public byte[] asByteArray
			=> instance.convert<byte[]>();
	}
	extension<Type>(Type instance)
		where Type : ConvertibleTo<string>
	{
		public string asString
			=> instance.convert<string>();
	}

	extension(char instance)
	{
		public string asString
			=> instance.ToString()
				?? $"{TextConstant.empty}";
	}
}

public interface Loggable
{
	string asLogString
	{
		get => this is { } value
			? this is ConvertibleTo<string> convertible
				? convertible.asString
				: this.ToString()
					?? nullIndicator
			: nullIndicator;
	}

	public static string nullIndicator = TextConstant.empty.asString;
}

using hive.io;
using hive.data;

Console.WriteLine("Hello, World!");
Console.WriteLine($"{sizeof(byte)}");

ByteStream stream = new ByteStream();
stream.write(new byte[] { 1, 2, 3, 4, 5 }, 0, 5);
stream.flush();
byte[] array = stream.asByteArray;
Console.WriteLine($"SIZE: {array.Length}");

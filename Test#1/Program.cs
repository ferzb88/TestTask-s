using Test_1;
var testString = "aaabbcccdde";
ArrayHandler arrayHandler = new ArrayHandler();
var result = arrayHandler.CompressString(testString);
Console.WriteLine(result);
var decompress = arrayHandler.DeCompressString(testString);
Console.WriteLine(decompress);
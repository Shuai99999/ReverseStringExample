// See https://aka.ms/new-console-template for more information
String name = "Shuai Gao";

String reverseName = reverseStringConvert(name);


Console.WriteLine(name + " written backwards is " + reverseName);

Console.ReadLine();
string reverseStringConvert(string name)
{
    String r = "";

    for (int i = name.Length - 1; i >= 0; i--)
    {
        r += name[i];
    }

    //for ( int i=0; i< name.Length; i++ )
    //{
    //    r = name[i] + r;
    //}

    return r;
}

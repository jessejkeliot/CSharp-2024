// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int k = 0;
string n = "acepigtag";
char[] box = n.ToCharArray();
for (int j = 0; j <= 8; j++)
{
    k = (j+4)%9;
    box[k] = box[j];
}
foreach (var item in box)
{
    Console.WriteLine(item);
}

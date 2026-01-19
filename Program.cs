// See https://aka.ms/new-console-template for more information
using ConsoleApptds.Constants;
using ConsoleApptds.FileWriter;
using ConsoleApptds.FileWriter.FileExecutable;
using ConsoleApptds.MOdels;


//WriteText writeText = new WriteText();
/*writeText.WriteToFile(@"D:\BHOutputFile.txt");
Console.WriteLine("BH File Created Successfully");*/
/*string contents = File.ReadAllText(@"E:\CHES55508F_26Q_202526_Q2");
string[] split = contents.Split('^');
int count = split.Length;
for (int i = 0; i < count; i++)
{
    Console.WriteLine($"Index {i}: {split[i]}");
}*/
//Console.WriteLine("Total Count: " + split[2]);
/*foreach (var item in split)
{
    Console.WriteLine(item);
}*/

BHModel bHModel = new BHModel();
TdsStateCodes tdsStateCodes = new TdsStateCodes();
string INP = Console.ReadLine();


//bHModel.stateName.stateCodes[setstate];
bHModel.Quarter = ConsoleApptds.Enums.Quarter.Q2;
Console.WriteLine(bHModel.Quarter);


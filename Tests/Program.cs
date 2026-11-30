using System.Linq;

int length = 10;

void PrintListInfo(List<int> List, string ListName)
{
    Console.WriteLine($"List {ListName}: " + String.Join(", ", List));
    Console.WriteLine($"List {ListName} length: " + List.Count);
    Console.WriteLine();
}

List<int> EvenList = Enumerable.Range(1, length)
    .Select(item => Random.Shared.Next(100))
    .Where(item => item % 2 == 0 && item > 0)
    .ToList();

PrintListInfo(EvenList, "Even");

bool Check (int i) => i % 2 != 0;
int Rand (int i, int n) => Random.Shared.Next(n);

List<int> OddList = Enumerable.Range(0, length)
    .Select(Rand).ToList();
    
OddList = 
    OddList
        .Where(Check)
        .ToList();

PrintListInfo(OddList, "Odd");

var AllList = Enumerable.Range(0, 1000)
    .Select(item => Rand(item, 1000))
    .ToList();

PrintListInfo(AllList, "All");

var EvenSelect = AllList.Where(item => item%2 == 0).ToList();
PrintListInfo(EvenSelect, "SelectedEven");
var OddSelect  = AllList.Where(item => item%2 != 0).ToList();
PrintListInfo(OddSelect, "SelectedOdd");
var AllOrder   = AllList.Order().ToList();
PrintListInfo(AllOrder, "AllSort");


var CascadeSelect = AllList
    .Where(item => item % 2 == 0)
    .Where(item => item % 10 != 0)
    .ToList();
PrintListInfo(CascadeSelect, "CascadeSelect"); 
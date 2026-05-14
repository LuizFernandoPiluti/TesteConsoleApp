// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;

int[] _array = [1, 3, 5, 7, 12];
int _target = 15;

Dictionary<int, int> dictInteiros = _array
         .Select((index, value) => new { index, value })
         .ToDictionary(pair => pair.value, pair => pair.index);

for (int i = 0; i < _array.Length; i++)
{
    int soma = _array.Where(v => v + _array[i] == _target).FirstOrDefault();
    if (soma > 0)
    {
        Console.WriteLine($"array - o indice é : {i}, o valor é: {_array[i]}");
    }

}


foreach (KeyValuePair<int, int> entrada in dictInteiros)
{
    int soma = dictInteiros.Values.Where(v => v + entrada.Value == _target).FirstOrDefault();
    if (soma > 0)
    {
        Console.WriteLine($"dict  - o indice é : {entrada.Key}, o valor é: {entrada.Value}");
    }

}

static IEnumerable<int> GetValues(Dictionary<int, int> dictinteiros, int target)
{
    List<int> listInt = new List<int>();

    foreach (KeyValuePair<int, int> entrada in dictinteiros)
    {
        int soma = dictinteiros.Values.Where(v => v + entrada.Value == target).FirstOrDefault();
        if (soma > 0)
        {
            listInt.Add(entrada.Key);
        }

    }

    return listInt;

}

var lst = GetValues(dictInteiros, _target);
foreach (var item in lst)
{
    Console.WriteLine($"Metodo -  indice é : {item}");
}
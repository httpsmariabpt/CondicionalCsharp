int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char sexo;
Console.WriteLine("Digite seu sexo (M/F): ");
char.TryParse(Console.ReadLine().ToUpper(), out sexo);
// TryParse tenta converter o valor, se não conseguir, atribui o valor padrão do tipo (0 para int, '\0' para char, etc)

//Estrutura condicional if-else 
Console.WriteLine("\n Verificação com if-else");

//Exemplo 1: Verificação da maioridade
// OU || - pelo menos uma condição deve ser verdadeira 
// && - todas as condiçôes devem ser verdadeiras 

if (idade >= 18 || sexo == 'F')
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa!");
}


bool temingresso = true; 
//Exemplo 02
if (temingresso && idade >= 18 || sexo == 'F' && idade >= 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa.");
}
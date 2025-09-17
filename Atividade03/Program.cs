//Exercicio 01: entrada em balada 
//using System.ComponentModel.Design;

//int idade;
//Console.WriteLine("Digite sua idade: ");
//int.TryParse(Console.ReadLine(), out idade);

//char sexo;
//Console.WriteLine("Digite seu sexo (M/F): ");
//char.TryParse(Console.ReadLine().ToUpper(), out sexo);

//char temingresso;
//Console.WriteLine("Você possui ingresso?: (T/F) ");
//char.TryParse(Console.ReadLine().ToUpper(), out temingresso);

//if (temingresso == 'T' && idade >= 18 || sexo == 'F' && idade >= 18)
//{
//    Console.ForegroundColor = ConsoleColor.Green;
//    Console.WriteLine("Olá, você pode entrar na festa!");
//}
//else
//{
//    Console.ForegroundColor = ConsoleColor.Red;
//    Console.WriteLine("Desculpe, você não pode entrar na festa.");
//}



//Exercicio 02: Desconto no cinema
//int idadeEstudante;
//char estudante;

//Console.WriteLine("Digite sua idade: ");
//int.TryParse(Console.ReadLine(), out idadeEstudante);

//Console.WriteLine("Você é estudante?: (T/F) ");
//char.TryParse(Console.ReadLine().ToUpper(), out estudante);

//if (idadeEstudante < 12 || estudante == 'T' || idadeEstudante < 60)
//{
//    Console.ForegroundColor = ConsoleColor.Green;
//    Console.WriteLine("Você para meia entrada!");
//}
//else
//{
//    Console.ForegroundColor = ConsoleColor.Red;
//    Console.WriteLine("Desculpe, você não tem direito a meia entrada!");
//}



//Exercicio 03: Acesso ao jogo online
//int idadeUsuario;
//char assinatura;

//Console.WriteLine("Digite sua idade: ");
//int.TryParse(Console.ReadLine(), out idadeUsuario);

//Console.WriteLine("Você possui assinatura?: (T/F) ");
//char.TryParse(Console.ReadLine().ToUpper(), out assinatura);


//if (assinatura == 'T' && idadeUsuario >= 16 || assinatura == 'F' && idadeUsuario >= 18)
//{
//    Console.ForegroundColor = ConsoleColor.Green;
//    Console.WriteLine("Você tem permissão para jogar!");
//}
//else
//{
//    Console.ForegroundColor = ConsoleColor.Red;
//    Console.WriteLine("Você não tem permissão para jogar!");
//}



//Exercicio 04: Aprovado, Recuperação ou Reprovado
double n1, n2, n3, resultado;

Console.WriteLine("Digite sua primeria nota: ");
n1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite sua primeria nota: ");
n2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite sua primeria nota: ");
n3 = Convert.ToDouble(Console.ReadLine());

resultado = (n1 + n2 + n3) / 3;
Console.WriteLine($"A média das notas é: {resultado:f2}");


if (resultado >= 7)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Aluno aprovado!");
}else if (resultado >= 5 && resultado <= 6.9)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Aluno em recuperação!");
}else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Aluno reprovado!");
}
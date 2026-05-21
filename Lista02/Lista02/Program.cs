//Exercício 1
Console.WriteLine("Digite o primeiro valor:");
int v1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo valor:");
int v2 = int.Parse(Console.ReadLine());
if (v1 > v2)
{
    Console.WriteLine("O maior valor é: " + v1);
}
else
{
    Console.WriteLine("O maior valor é: " + v2);
}

//Exercício 2
Console.Write("Digite o primeiro valor: ");
int v3 = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
int v4 = int.Parse(Console.ReadLine());
if (v3 > v4)
{
    Console.WriteLine("O maior valor é: " + v3);
}
else if (v4 > v3)
{
    Console.WriteLine("O maior valor é: " + v4);
}
else
{
    Console.WriteLine("Os valores são iguais");
}

//Exercício 3
Console.Write("Digite o primeiro valor: ");
int v5 = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
int v6 = int.Parse(Console.ReadLine());
Console.Write("Digite o terceiro valor: ");
int v7 = int.Parse(Console.ReadLine());
if (v5 > v6 && v5 > v7)
{
    Console.WriteLine("O maior valor é: " + v5);
}
else if (v6 > v5 && v6 > v7)
{
    Console.WriteLine("O maior valor é: " + v6);
}
else if (v7 > v5 && v7 > v6)
{
    Console.WriteLine("O maior valor é: " + v7);
}
else
{
    Console.WriteLine("Os valores são iguais");
}

//Exercício 4
Console.Write("Digite o valor da base do retângulo: ");
double b = double.Parse(Console.ReadLine());
Console.Write("Digite o valor da altura do retângulo: ");
double h = double.Parse(Console.ReadLine());
double area = b * h;
Console.WriteLine("A área do retângulo é: " + area);
if (area > 100)
{
    Console.WriteLine("Terreno grande");
}

//Exercício 5
Console.Write("Digite o valor da base do retângulo: ");
double b2 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor da altura do retângulo: ");
double h2 = double.Parse(Console.ReadLine());
double area2 = b2 * h2;
Console.WriteLine("A área do retângulo é: " + area2);
if (area2 > 100)
{
    Console.WriteLine("Terreno grande");
}
else
{
    Console.WriteLine("Terreno Pequeno");
}

//Exercício 6
Console.Write("Digite o peso da pessoa (em kg): ");
double peso = double.Parse(Console.ReadLine());
Console.Write("Digite a altura da pessoa (em m): ");
double altura = double.Parse(Console.ReadLine());
double imc = peso / (altura * altura);
if (imc < 18.5)
{
    Console.WriteLine("A pessoa está abaixo do peso");
}
else if (imc >= 18.5 && imc < 25)
{
    Console.WriteLine("A pessoa está com o peso ideal");
}
else
{
    Console.WriteLine("A pessoa está acima do peso");
}

//Exercício 7
Console.Write("Digite o valor do primeiro lado do triângulo: ");
double lado1 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do segundo lado do triângulo: ");
double lado2 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do terceiro lado do triângulo: ");
double lado3 = double.Parse(Console.ReadLine());
if (lado1 < lado2 + lado3 && lado2 < lado1 + lado3 && lado3 < lado1 + lado2)
{
    if (lado1 == lado2 && lado2 == lado3)
    {
        Console.WriteLine("Os lados formam um triângulo equilátero");
    }
    else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
    {
        Console.WriteLine("Os lados formam um triângulo isósceles");
    }
    else
    {
        Console.WriteLine("Os lados formam um triângulo escaleno");
    }
}
else
{
    Console.WriteLine("Os lados não formam um triângulo");
}

//Exercício 8
Console.Write("Digite o valor do primeiro lado do triângulo: ");
double ladoA = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do segundo lado do triângulo: ");
double ladoB = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do terceiro lado do triângulo: ");
double ladoC = double.Parse(Console.ReadLine());
if (ladoA < ladoB + ladoC && ladoB < ladoA + ladoC && ladoC < ladoA + ladoB)
{
    if (ladoA * ladoA == ladoB * ladoB + ladoC * ladoC || ladoB * ladoB == ladoA * ladoA + ladoC * ladoC || ladoC * ladoC == ladoA * ladoA + ladoB * ladoB)
    {
        Console.WriteLine("Os lados formam um triângulo retângulo");
    }
    else
    {
        Console.WriteLine("Os lados formam um triângulo não retângulo");
    }
}
else
{
    Console.WriteLine("Os lados não formam um triângulo");
}

//Exercício 9
Console.Write("Digite o sexo da pessoa (M/F): ");
string sexo = Console.ReadLine();
Console.Write("Digite o peso da pessoa (em kg): ");
double pesoPessoa = double.Parse(Console.ReadLine());
Console.Write("Digite a altura da pessoa (em m): ");
double alturaPessoa = double.Parse(Console.ReadLine());
double imcPessoa = pesoPessoa / (alturaPessoa * alturaPessoa);
if (sexo.ToUpper() == "M")
{
    if (imcPessoa < 20)
    {
        Console.WriteLine("A pessoa está abaixo do peso");
    }
    else if (imcPessoa >= 20 && imcPessoa < 25)
    {
        Console.WriteLine("A pessoa está com o peso ideal");
    }
    else
    {
        Console.WriteLine("A pessoa está acima do peso");
    }
}
else if (sexo.ToUpper() == "F")
{
    if (imcPessoa < 19)
    {
        Console.WriteLine("A pessoa está abaixo do peso");
    }
    else if (imcPessoa >= 19 && imcPessoa < 24)
    {
        Console.WriteLine("A pessoa está com o peso ideal");
    }
    else
    {
        Console.WriteLine("A pessoa está acima do peso");
    }
}
else
{
    Console.WriteLine("Sexo inválido");
}

//Exercício 10
Console.Write("Digite a primeira nota do aluno: ");
double nota1 = double.Parse(Console.ReadLine());
Console.Write("Digite a segunda nota do aluno: ");
double nota2 = double.Parse(Console.ReadLine());
double media = (nota1 + nota2) / 2;
if (media >= 5)
{
    Console.WriteLine("O aluno foi aprovado");
}
else
{
    Console.WriteLine("O aluno não foi aprovado");
}

//Exercício 11
Console.Write("Digite a primeira nota do aluno (P1): ");
double n1 = double.Parse(Console.ReadLine());
double notaNecessaria = (15 - n1) / 2;
if (notaNecessaria <= 0)
{
    Console.WriteLine("O aluno está aprovado");
}
else if (notaNecessaria > 10)
{
    Console.WriteLine("Reprovado. O aluno precisaria de {0}, mas a nota máxima é 10.", notaNecessaria);
}
else
{
    Console.WriteLine("O aluno precisa de {0} pontos na segunda prova para ser aprovado.", notaNecessaria);
}
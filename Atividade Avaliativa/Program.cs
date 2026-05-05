using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Avaliativa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = -1;

            Console.WriteLine(@"---------------------------------------------
");
            for (int i = 1; i <= 25; i++)
            {
                if (i < 10)
                {
                    Console.WriteLine($"   0{i}- Questão 0{i}");
                }
                else
                {
                    Console.WriteLine($"   {i}- Questão {i}");
                }


            }
            Console.WriteLine(@"
----------------------------------------------   
    0 - Sair
----------------------------------------------");


            do
            {
                Console.Write(@"
Escolha uma opção: ");
                opcao = Convert.ToInt32(Console.ReadLine());
                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite um número inteiro: ");
                        int numero = Convert.ToInt32(Console.ReadLine());

                        int numeroAntecessor = numero - 1;
                        int numeroSucessor = numero + 1;

                        Console.WriteLine($"O número antecessor de {numero} é: {numeroAntecessor} ");
                        Console.WriteLine($"O número sucessor de {numero} é: {numeroSucessor} ");
                        break;

                    case 2:
                        Console.WriteLine("Digite a primeira nota: ");
                        double nota1 = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Digite a segunda nota: ");
                        double nota2 = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Digite a terceira nota: ");
                        double nota3 = Convert.ToDouble(Console.ReadLine());

                        double media = (nota1 + nota2 + nota3) / 3;

                        Console.WriteLine($"A média das notas é: {Math.Round(media, 2)}");
                        break;

                    case 3:
                        Console.Write("Digite a temperatura em Celsius: ");
                        double celsius = Convert.ToDouble(Console.ReadLine());

                        double fahrenheit = celsius * 9 / 5 + 32;

                        Console.WriteLine($"A temperatura em Fahrenheit é: {Math.Round(fahrenheit, 2)}°F.");
                        break;

                    case 4:
                        Console.Write("Digite a importância de doláres: ");
                        double dolares = Convert.ToDouble(Console.ReadLine());

                        double prim_pessoa = dolares * 0.3;
                        double seg_pessoa = dolares * 0.38;
                        double terc_pessoa = dolares * 0.32;

                        Console.WriteLine($"Primeira pessoa: US$ {prim_pessoa:F2};");
                        Console.WriteLine($"Segunda pessoa: US$ {seg_pessoa:F2};");
                        Console.WriteLine($"Terceira pessoa: US$ {terc_pessoa:F2};");
                        break;

                    case 5:
                        double kgLatao, kgCobre, kgZinco;

                        Console.Write("Digite quantos quilos de Latão você quer: ");
                        kgLatao = Convert.ToDouble(Console.ReadLine());

                        kgCobre = kgLatao * 0.7;
                        kgZinco = kgLatao * 0.3;

                        Console.WriteLine($"Para {kgLatao} kg, usasse {kgCobre} kg de Cobre e {kgZinco} kg de Zinco.");
                        break;

                    case 6:
                        int num;

                        Console.WriteLine("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());

                        if (num > 20)
                        {
                            Console.WriteLine($"{num} é maior que 20.");
                        } else
                        {
                            Console.WriteLine($"{num} é menor ou igual a 20");
                        }


                        break;

                    case 7:
                        int num1, num2, soma;

                        Console.Write("Digite o primeiro número inteiro: ");
                        num1 = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Digite o outro número inteiro: ");
                        num2 = Convert.ToInt32(Console.ReadLine());

                        soma = num1 + num2;

                        if (soma > 10)
                        {
                            Console.WriteLine($"O resultado da soma foi: {soma}.");
                        } else
                        {
                            Console.WriteLine("Alerta: A soma foi menor ou igual que 10");
                        }


                        break;

                    case 8:
                        Console.WriteLine("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());

                        if (num % 2 == 0)
                        {
                            Console.WriteLine($"{num} é um número par.");
                        } else
                        {
                            Console.WriteLine($"{num} é um número ímpar.");
                        }

                        break;

                    case 9:
                        Console.WriteLine("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());

                        if (num > 0)
                        {
                            Console.WriteLine($"{num} é um número positivo.");
                        } else if (num < 0)
                        {
                            Console.WriteLine($"{num} é um número negativo.");
                        } else
                        {
                            Console.WriteLine("O número é zero.");
                        }

                        break;

                    case 10:
                        Console.Write("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());

                        if (num > 0 || num == 0)
                        {
                            double raiz = Math.Sqrt(num);
                            Console.WriteLine($"A raiz quadrada de {num} é {raiz}.");
                        } else
                        {
                            Console.WriteLine($"O quadrado perfeito de {num} é {num * num}");
                        }

                        break;

                    case 11:
                        int a, b, c, menor = -1, meio = -1, maior = -1;
                        Console.Write("Digite um número inteiro para ser valor de A: ");
                        a = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Digite um número inteiro para ser valor de B: ");
                        b = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Digite um número inteiro para ser valor de C: ");
                        c = Convert.ToInt32(Console.ReadLine());

                        if (a <= b && a <= c)
                        {
                            menor = a;

                            if (b <= c)
                            {
                                meio = b;
                                maior = c;
                            } else
                            {
                                meio = c;
                                maior = b;
                            }

                        } else if (b <= a && b <= c)
                        {
                            menor = b;

                            if (a <= c)
                            {
                                meio = a;
                                maior = c;
                            } else
                            {
                                meio = c;
                                maior = a;
                            }
                        } else if (c <= a && c <= b)
                        {
                            menor = c;

                            if (b <= a)
                            {
                                meio = b;
                                maior = a;
                            } else
                            {
                                meio = a;
                                maior = b;
                            }
                        } else
                        {
                            Console.WriteLine("Erro");
                        }

                        Console.WriteLine($"A ordem crescente ficou: {menor}, {meio}, {maior}");

                        break;

                    case 12:
                        maior = -1; meio = -1; menor = -1;
                        Console.Write("Digite o valor de A: ");
                        a = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Digite o valor de B: ");
                        b = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Digite o valor de C: ");
                        c = Convert.ToInt32(Console.ReadLine());

                        if (a <= b && a <= c)
                        {
                            menor = a;

                            if (b <= c)
                            {
                                meio = b;
                                maior = c;
                            } else
                            {
                                meio = c;
                                maior = b;
                            }

                        } else if (b <= a && b <= c)
                        {
                            menor = b;

                            if (a <= c)
                            {
                                meio = a;
                                maior = c;
                            } else
                            {
                                meio = c;
                                maior = a;
                            }
                        } else if (c <= a && c <= b)
                        {
                            menor = c;

                            if (b <= a)
                            {
                                meio = b;
                                maior = a;
                            } else
                            {
                                meio = a;
                                maior = b;
                            }
                        } else
                        {
                            Console.WriteLine("Erro");
                        }

                        Console.WriteLine($"A ordem decrescente ficou: {maior}, {meio}, {menor}");

                        break;

                    case 13:
                        Console.Write("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());

                        if (num == 5)
                        {
                            Console.WriteLine("O número é igual a 5.");
                        } else if (num == 200)
                        {
                            Console.WriteLine("O número é igual a 200.");
                        } else if (num == 400)
                        {
                            Console.WriteLine("O número é igual a 400.");
                        } else if (num >= 500 && num <= 1000)
                        {
                            Console.WriteLine("O número é maior que 500 e menor que 1000.");
                        } else
                        {
                            Console.WriteLine("O número não atende nenhum dos critérios.");
                        }


                        break;

                    case 14:
                        double x, y;
                        Console.Write("Digite o número X: ");
                        x = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Digite o número Y: ");
                        y = Convert.ToDouble(Console.ReadLine());

                        if (x > y)
                        {
                            Console.WriteLine("Raiz de X: " + Math.Sqrt(x));
                            Console.WriteLine("Quadro de Y: " + y * y);
                        } else if (y > x)
                        {
                            Console.WriteLine("Raiz de Y: " + Math.Sqrt(y));
                            Console.WriteLine("Quadro de X: " + x * x);
                        } else
                        {
                            Console.WriteLine("Os números são iguais.");
                        }


                        break;

                    case 15:

                        for (int i = 0; i <= 50; i++)
                        {
                            Console.Write(i + " ");
                        }

                        Console.WriteLine();
                        break;

                    case 16:
                        for (int i = 100; i <= 200; i++)
                        {
                            Console.Write(i + " ");
                        }

                        Console.WriteLine();
                        break;

                    case 17:
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.Write($"Digite número inteiro {i}: ");
                            int number = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine($"O quadrado de {number} é: {number * number}");
                        }

                        break;

                    case 18:
                        soma = 0;
                        for (int i = 1; i <= 100; i++)
                        {
                            Console.Write(i + " ");
                            soma = soma + i;
                        }

                        Console.WriteLine();
                        Console.WriteLine($"A soma dos números de 1 a 100 é: {soma}");

                        break;

                    case 19:
                        soma = 0;
                        for (int i = 1; i <= 100; i++)
                        {
                            int quadrado = i * i;
                            Console.WriteLine($"O quadrado de {i} é: {quadrado}");
                            soma = soma + quadrado;
                        }

                        Console.WriteLine();
                        Console.WriteLine($"A soma do quadrado dos números de 1 a 100 é: {soma}");
                        break;

                    case 20:
                        Console.Write("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());
                        for (int i = 1; i <= num; i++)
                        {
                            Console.Write(i * i + "");
                            if (i < num)
                            {
                                Console.Write(", ");

                            } else
                            {
                                Console.WriteLine(".");
                            }
                        }
                        break;

                    case 21:
                        int j = 4;
                        Console.Write("Digite um número inteiro: ");
                        num = Convert.ToInt32(Console.ReadLine());
                        for (int i = 1; i <= num; i++)
                        {
                            Console.Write($"{i}, {j}, {j}");
                            j++;

                            if (i < num)
                            {
                                Console.Write(", ");

                            } else
                            {
                                Console.WriteLine(".");
                            }
                        }

                        break;

                    case 22:
                        Console.Write("Quer que execute o procedimento de meses? (s/n): ");
                        string resposta = Console.ReadLine();
                        if (resposta.ToLower() == "s")
                        {
                            Questao22();
                        }
                        break;

                    case 23:
                        Questao23();
                        break;

                    case 24:
                        char letra = Alfabeto();
                        if (letra >= 'a' && letra <= 'z' || letra >= 'A' && letra <= 'Z')
                        {
                            Console.WriteLine($"{letra} é uma letra do alfabeto.");
                        } else
                        {
                            Console.WriteLine($"{letra} não é uma letra do alfabeto.");
                        }
                        break;

                    case 25:
                        menor = Menor();
                        if (menor == 0)
                        {
                            Console.WriteLine("São iguais");
                        } else
                        {
                            Console.WriteLine($"{menor} é o menor número");
                        }
                        break;
                    case 0:
                        Console.WriteLine("Saindo do programa...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

            } while (opcao != 0);

        }

        static void Questao22()
        {
            Console.Write("Digite um número inteiro entre 1 e 12: ");
            int mes = Convert.ToInt32(Console.ReadLine());

            switch (mes)
            {
                case 1:
                    Console.WriteLine("Janeiro");
                    break;
                case 2:
                    Console.WriteLine("Fevereiro");
                    break;
                case 3:
                    Console.WriteLine("Março");
                    break;
                case 4:
                    Console.WriteLine("Abril");
                    break;
                case 5:
                    Console.WriteLine("Maio");
                    break;
                case 6:
                    Console.WriteLine("Junho");
                    break;
                case 7:
                    Console.WriteLine("Julho");
                    break;
                case 8:
                    Console.WriteLine("Agosto");
                    break;
                case 9:
                    Console.WriteLine("Setembro");
                    break;
                case 10:
                    Console.WriteLine("Outubro");
                    break;
                case 11:
                    Console.WriteLine("Novembro");
                    break;
                case 12:
                    Console.WriteLine("Dezembro");
                    break;
                default:
                    Console.WriteLine("Número inválido.");
                    break;
            }
        }
        static void Questao23()
        {
            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();
            Console.WriteLine($@"============================================
UFMG – Universidade Federal de Minas Gerais
ICEx – Instituto de Ciências Exatas
Disciplina de Programação de Computadores
Nome: {nome}
============================================
");
        }
        static int Menor()
        {
            Console.Write("Digite um número: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite outro número: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            if (num < num2)
            {
                return num;

            } else if (num2 < num)
            {
                return num2;

            } else
            {
                return 0;
            }
        }
        static char Alfabeto()
        {
            Console.Write("Digite uma letra: ");
            char letra = Convert.ToChar(Console.ReadLine());
            return letra;
        }
    }
}

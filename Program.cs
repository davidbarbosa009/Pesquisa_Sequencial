using System.ComponentModel.Design;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Pesquisa Sequencial

            //Cdastrar 5 nomes em uma matriz unidimensional 
            // Var
            string[] nomes;
            int i;
            string resposta; // E a variavel que guardara o nome a ser pesquisado
            bool acha;

            nomes = new string[5];
            // Pedir os nomes (entrada)
            for (i = 0; i < 5; i++)
            {
                Console.WriteLine($"Escreva o{i + 1}ºnome:");
                nomes[i]=Console.ReadLine();
            }
            //Pesquisa Sequencial(processamento)
            Console.WriteLine("Qual nome voce quer pesquisar?");
            resposta = Console.ReadLine();
            acha=false;
            i = 0;

            while (i < 5 && acha == false)
            {
                if (resposta == nomes[i])
                {
                    acha = true;
                }
                else
                {

                    i++;

                }

            }
            // Mostrar a pesquisa (Saida)
            if (acha == true

            { Console.WriteLine($"{resposta}foi encontrado");
                Console.WriteLine(nomes[i]);
            }
            else
            {
                Console.WriteLine($"{resposta}não foi localizada");
            }

 

}
                   
                    
                
               

        }
    }
}

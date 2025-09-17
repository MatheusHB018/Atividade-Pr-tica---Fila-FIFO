// Program.cs
using System;

public class Program
{
    public static void Main(string[] args)
    {
        FilaClientes filaCinema = new FilaClientes();

        [cite_start]// 1. Inserindo clientes na fila [cite: 6]
        Console.WriteLine(">>> Adicionando clientes...");
        filaCinema.Inserir(new Cliente("Ana", 25, 30.00, false));
        filaCinema.Inserir(new Cliente("João", 17, 15.00, true));
        filaCinema.Inserir(new Cliente("Carlos", 30, 30.00, false));
        filaCinema.Inserir(new Cliente("Maria", 62, 15.00, true));

        [cite_start]// 2. Imprimindo todos os clientes na fila [cite: 9]
        filaCinema.Imprimir();

        [cite_start]// 3. Buscando por um cliente específico [cite: 8]
        Console.WriteLine("\n>>> Buscando clientes...");
        string nomeBusca = "Carlos";
        Cliente clienteEncontrado = filaCinema.Buscar(nomeBusca);
        if (clienteEncontrado != null)
        {
            Console.WriteLine($"Cliente '{nomeBusca}' encontrado na fila: {clienteEncontrado}");
        }
        else
        {
            Console.WriteLine($"Cliente '{nomeBusca}' não foi encontrado na fila.");
        }

        nomeBusca = "Pedro";
        clienteEncontrado = filaCinema.Buscar(nomeBusca);
        if (clienteEncontrado != null)
        {
            Console.WriteLine($"Cliente '{nomeBusca}' encontrado na fila: {clienteEncontrado}");
        }
        else
        {
            Console.WriteLine($"Cliente '{nomeBusca}' não foi encontrado na fila.");
        }


        [cite_start]// 4. Removendo clientes da fila [cite: 7]
        Console.WriteLine("\n>>> Removendo clientes...");
        filaCinema.Remover(); // Remove Ana
        filaCinema.Remover(); // Remove João

        // 5. Imprimindo a fila final
        filaCinema.Imprimir();

        // 6. Removendo os últimos clientes para esvaziar a fila
        Console.WriteLine("\n>>> Esvaziando a fila...");
        filaCinema.Remover(); // Remove Carlos
        filaCinema.Remover(); // Remove Maria
        filaCinema.Remover(); // Tenta remover da fila vazia

        // 7. Imprimindo a fila vazia
        filaCinema.Imprimir();
    }
}
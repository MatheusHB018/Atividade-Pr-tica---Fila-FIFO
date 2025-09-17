// FilaClientes.cs
using System;

public class FilaClientes
{
    public NoCliente Inicio { get; private set; }
    public NoCliente Fim { get; private set; }

    public FilaClientes()
    {
        Inicio = null;
        Fim = null;
    }

    public bool IsEmpty()
    {
        return Inicio == null;
    }

    [cite_start]// a) Implementa a operação de inserção de um cliente na fila. [cite: 6]
    public void Inserir(Cliente cliente)
    {
        NoCliente novoNo = new NoCliente(cliente);
        if (IsEmpty())
        {
            Inicio = novoNo;
            Fim = novoNo;
        }
        else
        {
            Fim.Proximo = novoNo;
            Fim = novoNo;
        }
        Console.WriteLine($"Cliente '{cliente.Nome}' inserido na fila.");
    }

    [cite_start]// b) Implementa a operação de remoção de um cliente da fila. [cite: 7]
    public Cliente Remover()
    {
        if (IsEmpty())
        {
            Console.WriteLine("A fila está vazia. Não é possível remover.");
            return null;
        }

        Cliente clienteRemovido = Inicio.Cliente;
        Inicio = Inicio.Proximo;

        if (Inicio == null)
        {
            Fim = null;
        }

        Console.WriteLine($"Cliente '{clienteRemovido.Nome}' removido da fila.");
        return clienteRemovido;
    }

    [cite_start]// c) Implementa a operação de consulta (busca) de um cliente. [cite: 8]
    public Cliente Buscar(string nomeCliente)
    {
        if (IsEmpty())
        {
            return null;
        }
        
        NoCliente atual = Inicio;
        while (atual != null)
        {
            if (atual.Cliente.Nome.Equals(nomeCliente, StringComparison.OrdinalIgnoreCase))
            {
                return atual.Cliente;
            }
            atual = atual.Proximo;
        }
        return null;
    }

    [cite_start]// d) Implementa a operação de percurso (impressão). [cite: 9]
    public void Imprimir()
    {
        if (IsEmpty())
        {
            Console.WriteLine("A fila do cinema está vazia.");
            return;
        }

        Console.WriteLine("\n--- Clientes na Fila do Cinema ---");
        NoCliente atual = Inicio;
        int posicao = 1;
        while (atual != null)
        {
            Console.WriteLine($"{posicao}º -> {atual.Cliente}");
            atual = atual.Proximo;
            posicao++;
        }
        Console.WriteLine("---------------------------------\n");
    }
}
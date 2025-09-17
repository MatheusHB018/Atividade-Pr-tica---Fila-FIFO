// NoCliente.cs
using System;

public class NoCliente
{
    public Cliente Cliente { get; set; }
    public NoCliente Proximo { get; set; }

    public NoCliente(Cliente cliente)
    {
        Cliente = cliente;
        Proximo = null;
    }
}
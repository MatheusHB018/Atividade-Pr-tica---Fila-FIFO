// Cliente.cs
using System;

public class Cliente
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public double ValorPagoIngresso { get; set; }
    public bool PagouMeia { get; set; }

    public Cliente(string nome, int idade, double valorPagoIngresso, bool pagouMeia)
    {
        Nome = nome;
        Idade = idade;
        ValorPagoIngresso = valorPagoIngresso;
        PagouMeia = pagouMeia;
    }

    // Sobrescreve o método ToString para facilitar a impressão dos dados.
    public override string ToString()
    {
        return $"Nome: {Nome}, Idade: {Idade}, Ingresso: R${ValorPagoIngresso:F2}, Pagou Meia: {(PagouMeia ? "Sim" : "Não")}";
    }
}
using System;
using ObjetosNegocio;
using RegrasNegocio;
using Excepcoes;

namespace GerirVendas
{
    class Program
    {
        static void Main(string[] args)
        {
            Clientes c1 = new Clientes(2, "Nuno", 213901111, 911111111, "rua joaquim ola");

            Produto a1 = new Produto(1, "Lenovo", 2, COMBOS.hard, new DateTime(2023, 10, 04));

            Campanhas d1 = new Campanhas(new DateTime(2021, 10, 04), new DateTime(2025, 10, 04), 2134123, 10);

            Vendedor v2 = new Vendedor(1, "Joaquim");

            Vendas v3 = new Vendas(1, v2, c1, a1, new DateTime(2015, 10, 1));

            try
            {
                Regras.AdicionarCliente(c1);
            }
            catch(InsercaoException e)
            {
                Console.WriteLine(e.Message);
            }

            try
            {
                Regras.VerificarCliente(2);
            }
            catch (InsercaoException e)
            {
                Console.WriteLine(e.Message);
            }

            try
            {
                Regras.AdicionarProduto(a1);
            }
            catch (InsercaoException e)
            {
                Console.WriteLine(e.Message);
            }

            try
            {
                Regras.AdicionarVendedor(v2);
            }
            catch (InsercaoException e)
            {
                Console.WriteLine(e.Message);
            }

            try
            {
                Regras.AdicionarVendas(v3);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }



        }
    }
}
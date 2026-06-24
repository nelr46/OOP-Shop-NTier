using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjetosNegocio;
using Excepcoes;

namespace Dadosa
{
    public class Dados
    {
        private static Clientes[] clien = new Clientes[10];
        private static int clientesCount = 0;

        
        public static bool AddCliente(Clientes cliente)
        {
            try
            {
                clien[clientesCount++] = cliente;
            }
            catch (InsercaoException e)
            {
                throw e;
            }
            return true;
        }

        public static bool ClienteExiste(int idCliente)
        {
            for (int i = 0; i < clientesCount; i++)
            {
                if (clien[i].ID == idCliente)
                { return true; }
            }
            return false;
        }

        private static Produto[] produtos = new Produto[10];
        private static int produtosCount = 0;

        public static bool AddProduto(Produto produto) 
        {
            try
            {
                produtos[produtosCount++] = produto;
            }
            catch (InsercaoException e)
            {
                throw e;
            }
            return true;
        }

        public static bool ProdutoExiste(int idProduto)
        {
            for (int i = 0; i < produtosCount; i++)
            {
                if (produtos[i].ID == idProduto)
                {
                    return true;
                }
            }
            return false;
        }

        private static Vendedor[] vendedores = new Vendedor[10];
        private static int vendedoresCount = 0;

        public static bool AddVendedor(Vendedor vendedor)
        {
            try
            {
                vendedores[vendedoresCount++] = vendedor;
            }
            catch (InsercaoException e)
            {
                throw e;
            }
            return true ;
        }

        public static bool VendedorExiste(int idVend)
        {
            for (int i = 0; i < vendedoresCount; i++)
            {
                if (vendedores[i].ID == idVend)
                    return true;
            }
            return false;
        }

        private static Vendas[] vendas = new Vendas[10];
        private static int vendasCount = 0;

        public static bool AddVenda(Vendas venda)
        {
            try
            {
                vendas[vendasCount++] = venda;
            }
            catch (InsercaoException e) 
            { 
                throw e; 
            }
            return true ;
        }

        public static Vendas[] ObterVendas()
        {
            Vendas[] vendasAtuauis = new Vendas[vendasCount];
            Array.Copy(vendas, vendasAtuauis, vendasCount);
            return vendasAtuauis;
        }

    }
}

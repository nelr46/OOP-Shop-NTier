using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dadosa;
using Excepcoes;
using ObjetosNegocio;

namespace RegrasNegocio
{
    public class Regras()
    {
        public static bool AdicionarCliente(Clientes clientes)
        {
            try
            {
                return Dados.AddCliente(clientes);
            }
            catch(InsercaoException e)
            {
                throw e;
            }
            
        }

        public static bool VerificarCliente(int verificacaoC)
        {
            try
            {
                return Dados.ClienteExiste(verificacaoC);
            }
            catch (InsercaoException e)
            {
                throw e;
            }
        }

        public static bool AdicionarProduto(Produto produto)
        {
            try
            {
                return Dados.AddProduto(produto);
            }
            catch (InsercaoException e)
            {
                throw e;
            }
            
        }

        public static bool VerificarProduto(int verificaP)
        {
            try
            {
                return Dados.ProdutoExiste(verificaP);
            }
            catch (InsercaoException e)
            {
                throw e;
            }
        }

        public static bool AdicionarVendedor(Vendedor vendedor)
        {
            try
            {
                return Dados.AddVendedor(vendedor);
            }
            catch (InsercaoException e)
            {
                throw e;
            }
        }

        public static bool AdicionarVendas(Vendas venda)
        {
            try
            {
                if (!Dados.VendedorExiste(venda.Vendedor.ID))
                {
                    throw new InsercaoException("Vendedor não encontrado!");
                }

                if (!Dados.ClienteExiste(venda.Cliente.ID))
                {
                    throw new InsercaoException("Cliente não encontrado!");
                }

                if (!Dados.ProdutoExiste(venda.Produto.ID))
                {
                    throw new InsercaoException("Produto não encontrado!");
                }

                return Dados.AddVenda(venda);
            }
            catch (InsercaoException e)
            {
                throw e;
            }
        }

    }
}

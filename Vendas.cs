using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetosNegocio
{
    public class Vendas
    {
        #region Attributes
        int idVenda;
        Vendedor vendedor;
        Clientes cliente;
        Produto produto;
        DateTime data;


        #endregion

        #region Methods

        #region Constructors

        public Vendas()
        {
            idVenda = 0;
            vendedor = new Vendedor();
            cliente = new Clientes();
            produto = new Produto();
            data = new DateTime();
        }

        public Vendas(int i, Vendedor v, Clientes c, Produto p, DateTime d)
        {
 
            idVenda = i;
            vendedor = v;
            cliente = c;
            produto = p;
            data = d;

        }


        #endregion

        #region Properties

        public int ID
        {
            get { return idVenda; }
            set { idVenda = value; }
        }

        public Vendedor Vendedor
        {
            get { return vendedor; }
            set { vendedor = value; }
        }

        public Clientes Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }

        public Produto Produto
        {
            get { return produto; }
            set { produto = value; }
        }

        public DateTime Data
        {
            get { return data; }
            set { data = value; }
        }
        #endregion

        #region OtherMethods

        #endregion

        #region Destructor
        ~Vendas()
        {

        }
        #endregion

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetosNegocio
{
    public class Vendedor
    {
        #region Attributes

        int idVend;
        string nome;

        #endregion

        #region Methods

        #region Constructors
        public Vendedor()
        {
            idVend = 0;
            nome = "";
        }

        public Vendedor(int i, string n)
        {
            idVend = i;
            nome = n;
        }
        #endregion

        #region Properties

        public int ID
        {
            get { return idVend; }
            set { idVend = value; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        #endregion

        #region OtherMethods



        #endregion

        #region Destructor
        ~Vendedor()
        {

        }
        #endregion

        #endregion


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetosNegocio
{
    public class Clientes
    {
        #region Attributes

        int idCliente;
        string nome;
        int nif;
        int tlm;
        string morada;

        #endregion

        #region Methods

        #region Constructors
        /// <summary>
        /// The default Constructor
        /// </summary>
        public Clientes()
        {
            idCliente = 0;
            nome = "";
            nif = 0;
            tlm = 0;
            morada = "";

        }

        public Clientes(int i, string n, int ni, int t, string m)
        {
            idCliente = i;
            nome = n;
            nif = ni;
            tlm = t;
            morada = m;
        }

        #endregion

        #region Properties
        public int ID
        {
            get { return idCliente; }
            set { idCliente = value; }
        }
        /// <summary>
        /// Gets or sets the name of the client
        /// </summary>
        /// <value>
        /// The Name
        /// </value>
        /// 
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        /// <summary>
        /// Gets or sets the NIF of the client
        /// </summary>
        /// <value>
        /// The NIF
        /// </value>
        public int Nif
        {
            get { return nif; }
            set { nif = value; }
        }
        /// <summary>
        /// Gets or sets the phone number of the client
        /// </summary>
        /// <value>
        /// The phone
        /// </value>
        public int Tlm
        {
            get { return tlm; }
            set { tlm = value; }
        }
        /// <summary>
        /// The adress of the client
        /// </summary>
        /// <value>
        /// The adress
        /// </value>
        public string Morada
        {
            get { return morada; }
            set { morada = value; }
        }

        #endregion

        #region Overrides 

        #endregion

        #region OtherMethods
        

        #endregion

        #region Destructor

        ~Clientes()
        {

        }

        #endregion

        #endregion
    }
}

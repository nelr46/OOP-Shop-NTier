using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Excepcoes
{
    public class InsercaoException : ApplicationException
    {
        #region Attributes
        #endregion

        #region Methods

        #region Constructors

        /// <summary>
        /// The default Constructor.
        /// </summary>
        public InsercaoException() : base("Inserção Inválida")
        {
        }

        public InsercaoException(string s) : base(s) { }


        public InsercaoException(string s, Exception e)
        {
            throw new InsercaoException("ERRO: " + s + " - " + e.Message);
        }
        #endregion


        #endregion
    }
}

using system;
namespace Calculos
{
/// <summary>
    /// Implementa operações aritméticas.
    /// </summary>
    internal class Aritmetica
    {
        ///<summary>
        /// operação soma  
        /// </summary>
        /// <returns> Retorna a soma de dois números.</returns> 
        
        public int Somar(int x, int y)
        {
            return x + y;
        }
        ///<summary>
        /// operação subtração 
        /// </summary>
        /// <returns> Retorna o resultado da subtração de dois números.</returns> 
        
        public int Subtrair(int x, int y)
        {
            return x - y;
        }
    }

}
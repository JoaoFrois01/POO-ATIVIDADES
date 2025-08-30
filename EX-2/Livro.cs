using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX_2
{
    class Livro
    {
        private string _titulo;
        private string _autor;
        private int _numeroPaginas;
        private List<int> _avaliacoes = new List<int>();

        /// <summary>
        /// Método construtor que inicializa as váriaveis da classe Livro.
        /// </summary>
        /// <param name="titulo">Descreve o nome do livro</param>
        /// <param name="autor">O nome do autor do livro</param>
        /// <param name="numeroPaginas">Um inteiro que mostra quantas páginas tem o livro</param>
        public Livro(string titulo, string autor, int numeroPaginas)
        {
            _titulo = titulo;
            _autor = autor;
            _numeroPaginas = numeroPaginas;
        }
        /// <summary>
        /// Método utilizado para adicionar uma avaliação no conjunto de avaliações.
        /// </summary>
        /// <param name="avaliacao">variável usada para avaliar o gosto do usuário sobre o livro em questão</param>
        /// <returns>bool</returns>
        public bool AdicionarAvaliacao(int avaliacao)
        {
            _avaliacoes.Add(avaliacao);
            return true;
        }
        /// <summary>
        /// Método utilizado para calcular a média das avaliações sobre o livro.
        /// </summary>
        /// <returns>bool/returns>
        public double CalcularMediaAvaliacao()
        {
            return _avaliacoes.Sum()/_avaliacoes.Count();
        }
        /// <summary>
        /// O método é utilizado para calcular o tempo estimado de leitura com base na amostra sobre uma página.
        /// </summary>
        /// <param name="minutosLeitura">Váriavel que representa em quantos minutos a pessoa leu uma página do livro.</param>
        /// <returns>string</returns>
        public string CalcularTempoLeitura(int minutosLeitura)
        {
            int horas = (minutosLeitura * _numeroPaginas) / 60;
            int minutos = (minutosLeitura * _numeroPaginas) % 60;
            return $"{horas}:{minutos}";
        }
        /// <summary>
        /// Relatório usado para mostrar todas os atributos da classe.
        /// </summary>
        /// <returns>string</returns>
        public string Relatorio()
        {
            return $"RELATORIO:\n\nTITULO: {_titulo}\nAUTOR: {_autor}\nNUMERO DE PÁGINAS: {_numeroPaginas}";
        }


    }
}

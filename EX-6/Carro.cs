using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX_3
{
    class Carro
    {
        private string _placa;
        private int _velocidadeMax;
        private int _velocidadeAtual;

        /// <summary>
        /// Método Construtor para inicializar as váriaveis da classe Carro.
        /// </summary>
        /// <param name="placa">Váriavel placa utilizada como identificador do carro</param>
        public Carro(string placa)
        {
            _placa = placa;
            _velocidadeAtual = 0;
            _velocidadeMax = 120;
        }
        /// <summary>
        /// Método usado para exibir a velocidade atual do veículo.
        /// </summary>
        /// <returns>int</returns>
        public int ExibirVelocidadeAtual()
        { return _velocidadeAtual; }

        /// <summary>
        /// Método usado internamente para atualizar a velocidade do veículo em questão
        /// </summary>
        /// <param name="velocidade"></param>
        /// <returns>int</returns>
        private int AtualizarVelocidade(int velocidade)
        {
            if (_velocidadeAtual + velocidade > _velocidadeMax)
                _velocidadeAtual = 120;
            else
                _velocidadeAtual += velocidade;
            return _velocidadeAtual;
        }
        /// <summary>
        /// Método utilizado para aumentar a velocidade do carro
        /// </summary>
        /// <param name="velocidade"></param>
        /// <returns>string</returns>
        public string Acelerar(int velocidade)
        {
            AtualizarVelocidade(velocidade);
            if (_velocidadeAtual == 120)
                return $"{ExibirVelocidadeAtual()}km/h , muita calma aí amigão.";
            return $"{ExibirVelocidadeAtual()}km/h";
        }
        /// <summary>
        /// Método utilizado para diminuir a velocidade do carro.
        /// </summary>
        /// <param name="freio"></param>
        /// <returns>string</returns>
        public string Frear(int freio)
        {
            AtualizarVelocidade((freio)*-1);
            return $"Freando... Velocidade reduzida para: {ExibirVelocidadeAtual()}km/h";
        }
    }
}

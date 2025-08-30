using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX_1
{
    class ContaBancaria
    {
        
        private int _idConta;
        private string _cpfProprietario;
        private double _limite;
        private double _saldo;
        private double _taxa;
        /// <summary>
        /// Método Construtor que irá inacializar os atributos da classe Conta
        /// </summary>
        /// <param name="idConta">ID da conta utilizado para ser o identificador, composto por 5 dígitos.</param>
        /// <param name="cpfProprietario"> O CPF do proprietário identifica o proprietário da conta</param>
        /// <param name="limite">O limite delimita o quanto o usuário pode sacar além do saldo atual</param>
        public ContaBancaria(int idConta, string cpfProprietario, double limite)
        {
            _idConta = idConta;
            _cpfProprietario = cpfProprietario;
            _limite = limite;
            _saldo = 0;
            _taxa = 0.03;
        }
        /// <summary>
        /// O método SacarDinheiro() será utilizado para retirar o dinheiro da conta. O método retorna um bool, verdadeiro se conseguir
        /// sacar e falso se não der certo.
        /// </summary>
        /// <param name="dinheiro">A variável dinheiro representa a quantia que deverá ser retirada da conta.</param>
        /// <returns>bool</returns>
        public bool SacarDinheiro(double dinheiro)
        {
            if (dinheiro > _saldo + _limite)
                return false;
            AtualizarSaldo(dinheiro * -1);
            return true;
        }
        /// <summary>
        /// O método DepositarDinheiro() será utilizado para agregar dinheiro ao saldo atual da conta.
        /// </summary>
        /// <param name="dinheiro">A variável dinheiro representa a quantia que deverá ser depositada da conta.</param>
        /// <returns>bool</returns>
        public bool DepositarDinheiro(double dinheiro)
        {
            double descontoTaxa = _saldo * _taxa;
            if (_saldo < 0)
                dinheiro += descontoTaxa;
            AtualizarSaldo(dinheiro);
            return true;
        }
        /// <summary>
        /// O método AtualizarSaldo() utilizado para de fato atualizar o parâmetro _saldo da conta bancária em questão.
        /// </summary>
        /// <param name="dinheiro">A variável dinheiro representa a quantia que deverá ser depositada/retirada da conta.</param>
        /// <returns>void/returns>
        private void AtualizarSaldo(double dinheiro)
        {
            _saldo += dinheiro;
        }

        /// <summary>
        /// O método relatório será utilizado para gerar todas as informações da conta bnacária.
        /// </summary>
        /// <returns>string</returns>
        public string Relatorio()
        {
            return $"RELATÓRIO DA CONTA\n\nID CONTA: {_idConta}\nCPF PROPRIETARIO: {_cpfProprietario}\nLIMITE: {_limite:C2} \nSALDO: {_saldo:C2}";
        }
    }
}

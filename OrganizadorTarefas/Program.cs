using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorTarefas
{
    internal class Program
    {
        static void Main(string[] args)
        { }
            public abstract class Tarefa
            {
            private string descricao;
            private bool concluida;

            public string Descricao
            {
                get { return descricao; }
                set { descricao = value; }
            }

            public bool Concluida
            { get { return concluida; }
            set { concluida = value; }
            }

            public Tarefa(string descricao) 
            {
                this.descricao = descricao;
                this.concluida = false;            
            }

            public void MarcarComoConcluida()
            {
                concluida = true;
            }

            public virtual void ExibirDados()
            {
                Console.WriteLine($"Descrição: {Descricao}");
                Console.WriteLine($"Concluída: {(Concluida ? "Sim" : "Não")}");
            }
        }
    }
}

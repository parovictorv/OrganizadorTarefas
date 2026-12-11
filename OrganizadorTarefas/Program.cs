using System;

namespace OrganizadorTarefas
{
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
        {
            get { return concluida; }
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

    public class TarefaPessoal : Tarefa
    {
        private string categoria;

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public TarefaPessoal(string descricao, string categoria) : base(descricao)
        {
            this.categoria = categoria;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Categoria: {Categoria}");
        }
    }

    public class TarefaEscolar : Tarefa
    {
        private string materia;
        private DateTime dataEntrega;

        public string Materia
        {
            get { return materia; }
            set { materia = value; }
        }

        public DateTime DataEntrega
        {
            get { return dataEntrega; }
            set { dataEntrega = value; }
        }

        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega) : base(descricao)
        {
            this.materia = materia;
            this.dataEntrega = dataEntrega;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Matéria: {Materia}");
            Console.WriteLine($"Data de Entrega: {DataEntrega:dd/MM/yyyy}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Tarefa tarefa1 = new TarefaPessoal("Limpar o quarto", "Casa");
            Tarefa tarefa2 = new TarefaEscolar("Entregar trabalho de POO", "Programação", new DateTime(2026, 12, 15));

            Console.WriteLine("=== ANTES DE CONCLUIR ===");
            Console.WriteLine("\nTarefa Pessoal:");
            tarefa1.ExibirDados();

            Console.WriteLine("\nTarefa Escolar:");
            tarefa2.ExibirDados();

            tarefa1.MarcarComoConcluida();

            Console.WriteLine("\n=== DEPOIS DE CONCLUIR ===");
            Console.WriteLine("\nTarefa Pessoal:");
            tarefa1.ExibirDados();

            Console.WriteLine("\nTarefa Escolar:");
            tarefa2.ExibirDados();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
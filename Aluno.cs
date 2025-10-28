class Aluno 
{
    List<string> Alunos = new List<string>();

    public string Nome { get; set; }
    public int Idade { get; set; }
    public int Nota { get; set; }


    public void AdicionarAluno(string nome)
    {
        Alunos.Add(nome);
    }

    public void MostrarAlunos()
    {
        foreach (var aluno in Alunos)
        {
            // para mostrar os alunos cadastrados
            Console.WriteLine(aluno);
            // nao esta aparecendo os alunos cadastrados
            // porque a lista esta vazia
            // para adicionar alunos na lista
            // voce precisa criar um metodo para isso

        }
    }
}
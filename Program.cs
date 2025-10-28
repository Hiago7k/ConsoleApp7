Aluno aluno = new Aluno();
Disciplina disciplina = new Disciplina();
Professor professor = new Professor();


aluno.Nome = "João";
aluno.Idade = 20;
aluno.Nota = 85;

aluno.AdicionarAluno(aluno.Nome);

disciplina.NomeDaDisciplina = "Matemática";
professor.Nome = "Dr. Silva";
professor.DisciplinasLescionadas = disciplina.NomeDaDisciplina;
Console.WriteLine($"O professor {professor.Nome} leciona a disciplina {professor.DisciplinasLescionadas}.");

Console.WriteLine("Alunos na materia");
aluno.MostrarAlunos();


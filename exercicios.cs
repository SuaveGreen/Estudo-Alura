//exercicios

int anoAtual = DateTime.Now.Year;
string nomeCompleto;
string anoNascimento;
//int anoInt;
//int idade = anoInt;

void NomeCompleto()
{
  Console.WriteLine("Digite seu nome:");
  nomeCompleto = Console.ReadLine()!;
  ValidacaoNomeCompleto();
}

void AnoNascimento()
{
  Console.WriteLine("Digite seu ano de nascimento:");
  anoNascimento = Console.ReadLine()!;
  int anoInt = int.Parse(anoNascimento);
  ValidacaoAnoNascimento();
}

void ValidacaoNomeCompleto()
{
  if (nomeCompleto == null || nomeCompleto.Length <= 2)
  {
    Console.WriteLine("Nome inválido");
    Thread.Sleep(4000);
    Console.Clear();
    NomeCompleto();
  }
  else
  {
    Console.WriteLine("Nome cadastrado!");
    Thread.Sleep(2000);
    Console.Clear();
  }
}

void ValidacaoAnoNascimento()
{

  if (anoNascimento == null || anoNascimento.Length <= 3 || int.Parse(anoNascimento) < 1950)
  {
    Console.WriteLine("Ano de nascimento inválido");
    Thread.Sleep(4000);
    Console.Clear();
    AnoNascimento();
  }
  else
  {
    Console.WriteLine("Ano de nascimento cadastrado!");
    Thread.Sleep(2000);
    Console.Clear();
  }
}

void ManipulandoDados()
{
  int anoInt = int.Parse(anoNascimento);
  int idade = anoAtual - anoInt;
  Console.WriteLine($"Olá {nomeCompleto}, você tem {idade} anos.");
}


NomeCompleto();
AnoNascimento();
ManipulandoDados();
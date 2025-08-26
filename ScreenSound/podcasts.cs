class Podcasts
{
    private List<Episodios> episodios = new();
    public Podcasts(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }
    public string Nome { get; }
    public string Host { get; }
    public int TotalEpisodios => episodios.Count;


    public void AdicionarEpisodio(Episodios episodio)
    {
        episodios.Add(episodio);
    }
    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast: {Nome} apresentado por: {Host}\n");
        foreach (Episodios episodio in episodios.OrderBy(e => e.Ordem))
        {
            Console.WriteLine(episodio.Resumo);
        }
        Console.WriteLine($"\n\nEste podcast possui {TotalEpisodios} episodios");
    }
}




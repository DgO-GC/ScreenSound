Episodios ep1 = new(2, "Técnicas de Facilitação", 45);
ep1.AdicionarConvidados("Joao");
ep1.AdicionarConvidados("Maria");


Episodios ep2 = new(1, "Técnicas de aprendizado", 45);
ep2.AdicionarConvidados("Fernando");
ep2.AdicionarConvidados("Marcus");
ep2.AdicionarConvidados("Ana");

Podcasts podcast = new("Aprendendo com podcasts", "Pedro");
podcast.AdicionarEpisodio(ep1);
podcast.AdicionarEpisodio(ep2);
podcast.ExibirDetalhes();
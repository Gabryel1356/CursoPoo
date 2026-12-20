using Ejercicios5;

AlbunFotos miAlbum1 = new AlbunFotos();
Console.WriteLine(miAlbum1.GetNumerosPaginas());

AlbunFotos miAlbum2 = new AlbunFotos(24);
Console.WriteLine(miAlbum2.GetNumerosPaginas());

SuperAlbunFotos miGranAlbum1 = new SuperAlbunFotos();
Console.WriteLine(miGranAlbum1.GetNumerosPaginas());
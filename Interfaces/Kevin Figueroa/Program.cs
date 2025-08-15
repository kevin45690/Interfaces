using Kevin_Figueroa;
Console.WriteLine("INTERFACES");
IClienteRepositorio clienteRepositorio = new ClienteRepositorio();

clienteRepositorio.agregar("Kevin");
clienteRepositorio.agregar("Josefa");
clienteRepositorio.agregar("Henry");

Console.WriteLine("Lisrta actual");

foreach (var item in clienteRepositorio.ObtenerTodos())
{
    Console.WriteLine(item);
}

clienteRepositorio.eliminar("Kevin");
Console.WriteLine("Lista Actualizada");

foreach(var item in clienteRepositorio.ObtenerTodos())
{
    Console.WriteLine(item);


}

Console.WriteLine("Interfaces Genericas");

Irepositorio<string> repoFrutas = new Repositorio<string>();
repoFrutas.Agregar("Anona");
repoFrutas.Agregar("Manzana");
repoFrutas.Agregar("Banana");
repoFrutas.Agregar("Kiwi");

foreach (var item in repoFrutas.ObtenerTodos())
{
    Console.WriteLine($"Fruta:{item}");
}

Irepositorio<Cliente> repoCliente = new Repositorio<Cliente>();
repoCliente.Agregar(new Cliente { Id = 1, Nombre = "Ramon Figueroa" });
repoCliente.Agregar(new Cliente { Id = 2, Nombre = "Alejandra Monge" });

foreach(var item in repoCliente.ObtenerTodos())
{
    Console.WriteLine($"cliente: {item.Id} - {item.Nombre}");
}
class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
}








if (args.Length == 0
    || args.Length > 4
    || args[0] != "--port"
    || int.TryParse(args[1], out _) == false
    || args[2] != "--origin"
    || Uri.IsWellFormedUriString(args[3], UriKind.Absolute) == false)
{
    Console.WriteLine("Please provide a valid command in this synthax: ");
    Console.WriteLine("--port <port number> --origin <url>");
}
else
{
    var port = int.Parse(args[1]);
    var origin = new Uri(args[3]);
    var proxy = new CachingProxy(port, origin);
    proxy.Start();
}

    Console.ReadLine();
return;
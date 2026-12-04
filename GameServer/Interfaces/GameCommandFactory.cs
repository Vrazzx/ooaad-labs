namespace GameServer.Interfaces;

public delegate ICommand GameCommandFactory(IDictionary<string, object> gameObject);

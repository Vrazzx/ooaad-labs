namespace GameServer.Interfaces;

public delegate TAdapter ObjectAdapterFactory<out TAdapter>(IDictionary<string, object> gameObject);

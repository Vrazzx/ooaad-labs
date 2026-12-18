namespace GameServer.Interfaces;

public delegate TAdapter UObjectAdapterFactory<out TAdapter>(IUObject gameObject);

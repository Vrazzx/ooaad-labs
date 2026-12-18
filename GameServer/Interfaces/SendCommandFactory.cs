namespace GameServer.Interfaces;

public delegate ICommand SendCommandFactory(ICommand command, ICommandReceiver receiver);

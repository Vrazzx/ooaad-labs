namespace GameServer.Interfaces;

internal interface IGameTickObserver
{
    void BeforeTick();
    void AfterTick();
}

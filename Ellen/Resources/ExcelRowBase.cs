namespace Ellen.Resources;

public abstract class ExcelRowBase
{
    public abstract uint GetId();
    public virtual void OnLoad() { }
    public virtual void OnFinalize(GameTableCatalog tables) { }
    public virtual void Validate(GameTableCatalog tables) { }
}

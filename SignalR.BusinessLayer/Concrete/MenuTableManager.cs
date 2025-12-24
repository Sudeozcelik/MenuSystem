using SignalR.EntityLayer.Entities;

public class MenuTableManager : IMenuTableService
{
    private readonly IMenuTableDal _menuTableDal;
    public MenuTableManager(IMenuTableDal menuTableDal) { _menuTableDal = menuTableDal; }
    public void TAdd(MenuTable t) => _menuTableDal.Insert(t);
    public void TDelete(MenuTable t) => _menuTableDal.Delete(t);
    public void TUpdate(MenuTable t) => _menuTableDal.Update(t);
    public MenuTable TGetByID(int id) => _menuTableDal.GetByID(id);
    public List<MenuTable> TGetListAll() => _menuTableDal.GetListAll();
}
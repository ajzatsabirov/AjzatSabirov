using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.UnitTests.Routing;

/* Тестовый контроллер-фикстур. Нужен, потому что RouteRegistry сканирует
 сборки через AppDomain.CurrentDomain.GetAssemblies(). Тестовый проект
 не ссылается на MiniHttpServer, поэтому реальные контроллеры (User, Auth)
 в AppDomain не загрузятся. Этот класс даёт RouteRegistry что регистрировать.*/
[Controller("testapi")]
public class TestableController
{
    [Get("data")]
    public string GetData() => "ok";

    [Post("submit")]
    public string Submit() => "ok";
}
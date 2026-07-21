# Constituci�n del Proyecto LegacyBarber 2.0
1. Todo el codigo debe escribirse en C# utilizando .NET 8.0.
2. El sistema debe respetar estrictamente la Arquitectura Limpia (Clean Architecture) separada en 4 capas: Dominio, Aplicacion, Infraestructura y Web.
3. La persistencia de datos se manejar� exclusivamente con Entity Framework Core apuntando a SQL Server.
4. El Frontend utilizar� ASP.NET Core MVC con Razor Views, implementando un dise�o Dark Theme responsivo.
5. No se permite l�gica de negocio en los Controladores; todo debe inyectarse mediante interfaces (Servicios).

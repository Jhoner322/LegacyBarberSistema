# Constitución del Proyecto CapponeSistema 2.0
1. Todo el código debe escribirse en C# utilizando .NET 8.0.
2. El sistema debe respetar estrictamente la Arquitectura Limpia (Clean Architecture) separada en 4 capas: Dominio, Aplicación, Infraestructura y Web.
3. La persistencia de datos se manejará exclusivamente con Entity Framework Core apuntando a SQL Server.
4. El Frontend utilizará ASP.NET Core MVC con Razor Views, implementando un diseño Dark Theme responsivo.
5. No se permite lógica de negocio en los Controladores; todo debe inyectarse mediante interfaces (Servicios).
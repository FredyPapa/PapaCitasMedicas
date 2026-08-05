# Sistema de Citas Médicas

Este proyecto es una solución backend desarrollada en **.NET 10.0** diseñada bajo un enfoque de **Domain-Driven Design (DDD)** y estructurada utilizando los principios de **Arquitectura Limpia (Clean Architecture)**. Proporciona una base sólida, escalable y mantenible para la gestión de citas médicas, pacientes, médicos, especialidades y pagos.

---

## 🏗️ Clean Architecture (Arquitectura Limpia)

El sistema está dividido en cuatro capas desacopladas, donde la dependencia siempre fluye hacia el centro (el Dominio):

```mermaid
graph TB
    subgraph Cliente / Postman
        Req[HTTP Request]
        Resp[HTTP Response]
    end

    subgraph API [Papa.CitasMedicas.API]
        Controller[AuthController / PacientesController / ...]
        Middleware[ExceptionHandlingMiddleware]
    end

    subgraph App [Papa.CitasMedicas.Application]
        Dispatcher[IDispatcher / Dispatcher]
        Pipeline["ValidationBehavior <IPipelineBehavior>"]
        Validators["IValidator <TRequest>"]
        Handlers[ICommandHandler / IQueryHandler]
    end

    subgraph Dom [Papa.CitasMedicas.Domain]
        Entities[Entidades: Paciente, Medico, Cita, Pago]
        VO[Value Objects: RangoTiempo, Importe]
        Events[Domain Events: CreatePacienteDomainEvent]
    end

    subgraph Infra [Papa.CitasMedicas.Infraestructure]
        EF[DbContext: CitasMedicasDbContext / AuthDbContext]
        Repos[Repositories / UnitOfWork]
        AuthServ[AuthService / UserService]
        DB[(Base de datos PostgreSQL)]
    end

    Req --> Controller
    Controller --> Middleware
    Controller --> Dispatcher
    Dispatcher --> Pipeline
    Pipeline -.-> Validators
    Pipeline --> Handlers
    Handlers --> Entities
    Handlers --> Repos
    Repos --> EF
    EF --> DB
    Controller --> Resp
```

### 🧱 Capas del Proyecto

1. **[Dominio (Domain)](./Papa.CitasMedicas.Domain)**:
   * Representa el núcleo del negocio.
   * Contiene las entidades, objetos de valor (Value Objects), enumeraciones, eventos de dominio y contratos básicos.
   * **Cero dependencias externas**: No depende de ningún framework, base de datos ni librerías de persistencia.

2. **[Aplicación (Application)](./Papa.CitasMedicas.Application)**:
   * Implementa los casos de uso del sistema.
   * Contiene los comandos (Commands), consultas (Queries), manejadores (Handlers), validadores (`IValidator`) y la lógica del despachador (`IDispatcher`).
   * Define las interfaces que la infraestructura debe implementar (Dependency Inversion).

3. **[Infraestructura (Infrastructure)](./Papa.CitasMedicas.Infraestructure)**:
   * Contiene los detalles tecnológicos del sistema.
   * Implementa el acceso a datos (Entity Framework Core con PostgreSQL), repositorios, patrones Unit of Work y servicios de infraestructura (autenticación JWT, cifrado de contraseñas, etc.).

4. **[API (API)](./Papa.CitasMedicas.API)**:
   * Punto de entrada de la aplicación.
   * Implementa los controladores HTTP expuestos, middlewares de manejo de excepciones y la configuración de arranque.

---

## 🎨 Enfoque DDD (Domain-Driven Design)

Se aplican conceptos clave de diseño guiado por el dominio para encapsular la lógica del negocio:

* **Entidades (Entities)**: Objetos con una identidad única (ID) y un ciclo de vida, como [Paciente.cs](./Papa.CitasMedicas.Domain/Entities/Paciente.cs), [Medico.cs](./Papa.CitasMedicas.Domain/Entities/Medico.cs), [Cita.cs](./Papa.CitasMedicas.Domain/Entities/Cita.cs) y [Pago.cs](./Papa.CitasMedicas.Domain/Entities/Pago.cs).
* **Objetos de Valor (Value Objects)**: Conceptos sin identidad propia, definidos únicamente por sus atributos y de naturaleza inmutable. Ejemplos:
  * [RangoTiempo.cs](./Papa.CitasMedicas.Domain/ValueObjects/RangoTiempo.cs) (Representa un período con fecha de inicio y fin).
  * [DocumentoIdentidad.cs](./Papa.CitasMedicas.Domain/ValueObjects/DocumentoIdentidad.cs) (Tipo y número de documento con validación estructural integrada).
  * [Importe.cs](./Papa.CitasMedicas.Domain/ValueObjects/Importe.cs) (Monto y moneda).
  * [NumeroCelular.cs](./Papa.CitasMedicas.Domain/ValueObjects/NumeroCelular.cs) (Código de país y número).
* **Eventos de Dominio (Domain Events)**: Mecanismos para notificar cambios de estado dentro del dominio a otras partes del sistema de manera desacoplada. Ejemplo: [CreatePacienteDomainEvent.cs](./Papa.CitasMedicas.Domain/Events/CreatePacienteDomainEvent.cs).
* **Entidad Base ([EntidadBase.cs](./Papa.CitasMedicas.Domain/Common/EntidadBase.cs))**: Clase padre para todas las entidades que unifica las propiedades de auditoría (fechas y usuarios de creación/modificación), el identificador único (`Guid`) y el manejo de los eventos de dominio en memoria.

---

## 🛠️ Patrones de Diseño Utilizados

* **CQRS (Command Query Responsibility Segregation)**:
  * Separación de responsabilidades: los comandos (`ICommand`) mutan el estado y las consultas (`IQuery`) obtienen información.
  * Despacho centralizado mediante un despachador personalizado ([Dispatcher.cs](./Papa.CitasMedicas.Application/Common/Services/CQRS/Dispatcher.cs)), desacoplando los controladores de los Handlers concretos.
* **Result Pattern ([Result.cs](./Papa.CitasMedicas.Domain/Common/Result.cs))**:
  * En lugar de lanzar excepciones para errores de lógica de negocio (lo cual es costoso), los métodos de la aplicación y el dominio devuelven objetos `Result` o `Result<T>` que encapsulan si la operación fue exitosa, el valor de retorno o un listado de errores estructurados.
* **Fábrica Estática (Static Factory Methods)**:
  * Las entidades no tienen constructores públicos. Para crearlas, se implementan métodos estáticos `Crear(...)` que actúan como fábricas y validan todas las precondiciones necesarias antes de instanciar el objeto, garantizando que el dominio nunca entre en un estado inválido.
* **Pipeline Behavior (Middleware de Aplicación)**:
  * Uso de [IPipelineBehavior.cs](./Papa.CitasMedicas.Application/Common/Contract/CQRS/IPipelineBehavior.cs) para interceptar peticiones.
  * La clase [ValidationBehavior.cs](./Papa.CitasMedicas.Application/Common/Services/CQRS/ValidationBehavior.cs) intercepta de forma transparente comandos y consultas, ejecutando los validadores correspondientes antes de que el Handler final reciba la petición.
* **Patrón Repositorio y Unit of Work**:
  * Abstracción del acceso a datos para desacoplar el motor de base de datos.
  * `IUnitOfWork` asegura que múltiples operaciones de base de datos se ejecuten dentro de una misma transacción (atómica).

---

## 🛡️ Principios SOLID Aplicados

* **S - Single Responsibility Principle (SRP)**:
  * Cada clase tiene una única responsabilidad. Por ejemplo, los validadores (e.g. [CreatePacienteCommandValidator.cs](./Papa.CitasMedicas.Application/Features/Pacientes/Create/CreatePacienteCommandValidator.cs)) solo contienen reglas de validación de entrada, mientras que los Handlers solo coordinan la ejecución del caso de uso.
* **O - Open/Closed Principle (OCP)**:
  * El sistema está abierto a la extensión pero cerrado a la modificación. El pipeline de comportamientos en el `Dispatcher` puede incorporar nuevos interceptores (como logging o caching) sin alterar los despachadores o controladores existentes.
* **L - Liskov Substitution Principle (LSP)**:
  * Los Handlers, Comandos y Consultas se pueden sustituir a través de sus abstracciones genéricas (`ICommand<TResult>`, `IQuery<TResult>`, `ICommandHandler<TCommand, TResult>`) sin romper el comportamiento del sistema.
* **I - Interface Segregation Principle (ISP)**:
  * Interfaces específicas y pequeñas. Los repositorios e interfaces de CQRS (`IValidator`, `IPipelineBehavior`) están segregados para que las clases cliente no implementen métodos que no necesitan.
* **D - Dependency Inversion Principle (DIP)**:
  * La capa de Aplicación define los contratos (Interfaces) de persistencia y servicios externos. La capa de Infraestructura implementa estas interfaces, asegurando que las reglas de negocio no dependan de la infraestructura.

---

## 💾 Base de Datos y Persistencia

* **Motor de Base de Datos**: **PostgreSQL** administrado mediante contenedores Docker (`docker-compose.yml`).
* **ORM**: **Entity Framework Core 10.0** utilizando un enfoque Code-First.
* **Manejo de Migraciones**: Automatizado a través de la CLI de dotnet ef.
* **Contextos de Base de Datos**:
  * `CitasMedicasDbContext`: Contexto principal para entidades de negocio del dominio.
  * `AuthDbContext`: Contexto especializado para la gestión de usuarios, roles e Identity de ASP.NET Core (`IdentityDbContext<UserIdentity>`).

---

## 🚀 Requisitos y Configuración Local

1. **Docker**: Asegurar tener Docker y Docker Compose activos. Levantar la base de datos PostgreSQL con:
   ```bash
   docker-compose up -d
   ```
2. **Ejecutar Migraciones**:
   Navegar al proyecto de Infraestructura y ejecutar la creación de base de datos y esquemas:
   ```bash
   dotnet ef database update --context CitasMedicasDbContext --project ../Papa.CitasMedicas.Infraestructure --startup-project ../Papa.CitasMedicas.API
   dotnet ef database update --context AuthDbContext --project ../Papa.CitasMedicas.Infraestructure --startup-project ../Papa.CitasMedicas.API
   ```
3. **Compilar y Ejecutar**:
   Compilar la solución desde la raíz:
   ```bash
   dotnet build
   ```
   Iniciar el servidor API localmente:
   ```bash
   dotnet run --project Papa.CitasMedicas.API
   ```

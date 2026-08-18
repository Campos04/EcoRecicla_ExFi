# Justificacion y modelado - EcoRecicla

## Enunciado

Se eligio el **Sistema de Gestion de Reciclaje** porque permite relacionar directamente la participacion de una comunidad con resultados medibles: materiales recuperados, kilogramos reciclados, puntos acumulados y recompensas. Ademas, se adapta bien a una solucion con entidades claras, relaciones entre tablas y reglas de negocio que pueden resolverse con programacion orientada a objetos.

En Costa Rica, la Ley N.o 8839 establece como objetivo regular la gestion integral de residuos y el uso eficiente de los recursos, e indica responsabilidades municipales relacionadas con clasificacion, recoleccion selectiva y disposicion final. Esto hace que un sistema comunitario de registro e incentivos tenga una relacion directa con una necesidad ambiental real.

A nivel ambiental, el Programa de las Naciones Unidas para el Medio Ambiente senala que los enfoques circulares basados en reduccion, reutilizacion y reciclaje ayudan a conservar recursos, reducir residuos y disminuir emisiones de gases de efecto invernadero. Por esa razon, un sistema que motive la separacion y registre resultados puede apoyar habitos de economia circular.

## Por que se eligio sobre las otras dos opciones

- **Monitoreo ambiental:** requiere sensores o datos simulados en tiempo real, limites por indicador y una capa de visualizacion mas compleja. Para un examen de C# Web Forms aumenta el alcance sin mejorar necesariamente la demostracion de CRUD y POO.
- **Gestion energetica de edificios:** implica horarios, equipos, modos, consumo y automatizaciones. Es una buena opcion, pero demanda mas reglas y estados para conseguir un prototipo coherente.
- **Gestion de reciclaje:** permite demostrar entidades, SQL relacional, operaciones CRUD, estadisticas, puntos, recompensas y transacciones con un flujo facil de explicar oralmente.

## Entidades y atributos

### Usuario
- IdUsuario: INT, PK
- Nombre: NVARCHAR(100)
- Correo: NVARCHAR(120), UNIQUE
- Comunidad: NVARCHAR(80)
- Activo: BIT
- FechaRegistro: DATETIME2

### MaterialReciclable
- IdMaterial: INT, PK
- Nombre: NVARCHAR(80)
- Categoria: NVARCHAR(50)
- PuntosPorKg: DECIMAL(8,2)
- Activo: BIT

### RegistroReciclaje
- IdRegistro: INT, PK
- IdUsuario: INT, FK
- IdMaterial: INT, FK
- CantidadKg: DECIMAL(10,2)
- PuntosObtenidos: INT
- FechaRegistro: DATE

### Recompensa
- IdRecompensa: INT, PK
- Nombre: NVARCHAR(100)
- Descripcion: NVARCHAR(180)
- PuntosRequeridos: INT
- Stock: INT
- Activa: BIT

### Canje
- IdCanje: INT, PK
- IdUsuario: INT, FK
- IdRecompensa: INT, FK
- PuntosUsados: INT
- FechaCanje: DATETIME2

## Relaciones

- Un **Usuario** puede tener muchos **RegistrosReciclaje**.
- Un **MaterialReciclable** puede aparecer en muchos **RegistrosReciclaje**.
- Un **Usuario** puede realizar muchos **Canjes**.
- Una **Recompensa** puede aparecer en muchos **Canjes**.

## Normalizacion

Las tablas separan usuarios, materiales, recompensas y movimientos. El saldo de puntos **no se guarda como un dato duplicado** en Usuarios; se calcula como puntos ganados menos puntos usados. Asi se evita que el saldo quede desactualizado. Los puntos obtenidos si se almacenan en cada registro para conservar el valor historico aplicado en el momento de la entrega, aunque despues cambie la tasa de puntos por kilogramo del material.

## POO 

- **Clase y objeto:** se crean objetos `User`, `RecyclableMaterial`, `RecyclingRecord` y `Reward` antes de guardar informacion.
- **Encapsulacion:** propiedades como `User.Name`, `User.Email` y `RecyclableMaterial.PointsPerKg` controlan internamente los valores recibidos.
- **Herencia:** las entidades heredan de `EntityBase`.
- **Abstraccion:** `EntityBase` define el comportamiento `GetDisplayName()` sin indicar como lo resolvera cada entidad.
- **Polimorfismo:** cada entidad sobrescribe `GetDisplayName()`; ademas `RecyclingService` trabaja con `IPointsCalculator`, permitiendo cambiar la forma de calcular puntos sin cambiar la pagina.
- **Interfaz:** `IPointsCalculator` define el contrato del calculo de puntos.

## Manejo de errores y datos

Las consultas usan parametros SQL para evitar concatenar valores recibidos desde formularios. Las operaciones de base de datos estan protegidas con `try-catch`, y el canje usa una transaccion para que la insercion del canje y la reduccion del stock se completen juntas o se reviertan juntas.

## Accesibilidad y usabilidad

La interfaz utiliza etiquetas asociadas a los campos, navegacion semantica, enlace para saltar al contenido, estados de foco visibles, mensajes de validacion y diseno adaptable. Se redujo JavaScript al minimo: una sola funcion de confirmacion antes de eliminar. Toda la logica de negocio, validacion principal, acceso a datos y navegacion se mantiene en C#; ademas, los controles de validacion de ASP.NET pueden proporcionar validacion cliente y servidor.

## Fuentes consultadas

1. Imprenta Nacional de Costa Rica. Ley N.o 8839, Ley para la Gestion Integral de Residuos: https://www.imprentanacional.go.cr/pub/2010/07/13/COMP_13_07_2010.html
2. Ministerio de Salud de Costa Rica. Separa y venceras: https://www.ministeriodesalud.go.cr/separayvenceras/
3. Programa de las Naciones Unidas para el Medio Ambiente. Circularity: https://www.unep.org/topics/finance-and-economic-transformations/scp-and-circularity/circularity

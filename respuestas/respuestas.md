# Evaluación de Conocimientos Básicos en Git, .NET 6 y Angular 15


### Git

**Explica la diferencia entre `git commit` y `git push`.**
git commit se utiliza para guardar los cambios en el historial local del repositorio. Esto significa que los cambios solo existen en tu entorno local, sin afectar a nadie más del equipo hasta que se compartan.

Por otro lado, git push es el comando que envía esos commits locales a un repositorio remoto. Al hacer un push, los cambios quedan disponibles para los demás colaboradores del proyecto, actualizando la rama remota.

**¿Cómo revertirías un cambio en Git?**
En Git existen varias formas de revertir un cambio, dependiendo del estado en el que se encuentre.
Si quieres deshacer un commit completo, una opción es git reset que permite mover la rama al commit anterior, logrando mantener o descartar los cambios. Otra alternativa es git revert, que no borra el historial sino que crea un nuevo commit que invierte los cambios realizados en un commit específico. 

**¿Qué es un merge conflict y cómo se resuelve?**
Ocurre cuando Git no puede combinar automáticamente los cambios de dos ramas porque en ambas se han modificado la misma parte de un archivo de manera distinta. Para solucionarla el desarrollador debe decidir qué contenido conservar, ya sea una de las versiones, una combinación de ambas o incluso una edición completamente nueva.

**¿Para qué sirve `git clone` y `git pull`?**
El comando git clone se utiliza para crear una copia completa de un repositorio remoto en tu máquina local. Al clonarlo, se descargan todos los archivos, ramas y el historial del proyecto. Normalmente se usa al iniciar en un proyecto por primera vez.

En cambio, git pull sirve para actualizar un repositorio local que ya existe, trayendo los cambios más recientes desde el remoto. Se utiliza con frecuencia cuando se colabora en equipo, asegurando que el código local esté sincronizado con el progreso de los demás.

### .NET 6

**¿Qué diferencia hay entre .NET Framework y .NET 6?**¨
.NET Framework es la versión clásica y más antigua, principalmente para aplicaciones de escritorio en Windows y servicios asociados al sistema operativo de Microsoft. 

Por su parte, .NET 6 pertenece a la evolución moderna, que unificó el desarrollo bajo una sola plataforma. Permite crear aplicaciones para Windows, Linux y macOS, además de entornos en la nube, web, móviles y microservicios.

**Explica qué es un controlador en ASP.NET MVC.**
un controlador se encarga de manejar las peticiones que llegan desde el navegador o el cliente. Funciona como un intermediario entre la vista  y el modelo. Cada controlador está compuesto por métodos, que responden a solicitudes específicas, procesan la información y determinan qué vista o resultado devolver.

**¿Qué es Entity Framework y para qué se utiliza?**
es un ORM desarrollado por Microsoft que permite trabajar con bases de datos de una forma más sencilla y orientada a objetos. En lugar de escribir directamente consultas SQL.

**¿Cómo manejarías excepciones en una aplicación .NET 6?**
En una aplicación .NET 6 el manejo de excepciones se puede hacer en diferentes niveles para asegurar que los errores no detengan el sistema y que se informe de manera adecuada al usuario o a los logs. A nivel de código, se usan bloques try-catch-finally para capturar excepciones específicas o generales y tomar decisiones, como mostrar un mensaje claro, reintentar una operación o liberar recursos en el bloque finally. Esto es útil cuando se quiere manejar de forma controlada errores predecibles en un módulo puntual.


### Angular 15

**¿Qué es un componente en Angular?**
un componente define una parte de la interfaz de usuario y su comportamiento asociado. Está compuesto por tres elementos principales: un archivo TypeScript que contiene la lógica, un archivo HTML que define la estructura visual y un archivo CSS/SCSS que controla el estilo. Cada componente se enfoca en una funcionalidad específica, lo que permite dividir la aplicación en piezas pequeñas, reutilizables y fáciles de mantener.

**Explica la diferencia entre `@Input()` y `@Output()`.**
se utilizan para la comunicación entre componentes, pero cada uno cumple un rol distinto.
@Input() fluye de padre → hijo (datos), mientras que @Output() fluye de hijo → padre (eventos).

**¿Qué es el `ngOnInit` y cuándo se usa?**
es un método especial que forma parte del ciclo de vida de un componente o directiva. Pertenece a la interfaz OnInit y se ejecuta automáticamente una sola vez, Se utiliza principalmente para realizar tareas de inicialización, como cargar información desde un servicio, configurar variables, preparar datos para la vista o suscribirse a observables.

**¿Qué es un servicio en Angular y cómo se inyecta?**
es una clase que contiene lógica reutilizable esta ligada al manejo de datos, comunicación con APIs, validaciones o cualquier funcionalidad que pueda compartirse entre varios componentes, Para usar un servicio, se aprovecha el mecanismo de inyección de dependencias de Angular. Primero, el servicio se crea con el decorador @Injectable() y normalmente se registra en el root para que esté disponible
ejemplo:
constructor(private productoService: ProductoService) {}
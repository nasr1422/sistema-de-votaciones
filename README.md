Sistema de Votaciones Estudiantiles
Descripción General

El presente proyecto consiste en el desarrollo de un Sistema de Votaciones Estudiantiles utilizando C#, Programación Orientada a Objetos y arquitectura en capas, con el objetivo de automatizar y gestionar procesos electorales dentro de instituciones educativas.

Este sistema permitirá administrar votaciones escolares de manera segura, organizada y eficiente, permitiendo registrar usuarios, candidatos, planchas electorales, estadísticas y resultados de votación en tiempo real.

Objeto de Estudio

Que el estudiante implemente todos los conocimientos adquiridos hasta la fecha en la creación de un proyecto de valor, reforzando:

Programación Orientada a Objetos
Arquitectura en capas
Manejo de bases de datos
Diseño de interfaces visuales
Uso de Git y GitHub
Desarrollo de aplicaciones en C#
Caso de Aprendizaje

Creación de un sistema de votaciones estudiantiles para colegios o cursos académicos.

El sistema debe permitir:

Registrar votaciones
Gestionar participantes
Administrar usuarios
Controlar planchas electorales
Mostrar estadísticas electorales
Generar reportes automáticos
Tecnologías Utilizadas
C#
.NET Framework / .NET
SQL Server / MariaDB / PostgreSQL
Arquitectura MVC
Programación Orientada a Objetos
Git
GitHub
Windows Forms o ASP.NET MVC
Requisitos del Proyecto
Arquitectura

El sistema debe:

Utilizar Programación Orientada a Objetos
Tener separación en capas
Mantener código limpio y organizado
Preferiblemente implementar el patrón MVC
Módulos del Sistema
Módulo #1 - Votaciones

En este módulo se mostrarán:

Candidatos
Planchas electorales
Opción de voto nulo

El usuario podrá realizar el proceso de votación de manera sencilla y segura.

Módulo #2 - Menú Principal

Contendrá las principales funciones del sistema:

Acceso a votaciones
Gestión de usuarios
Gestión de planchas
Reportes
Estadísticas
Configuración
Módulo #3 - Datos Generales de la Votación

Mostrará información como:

Votos emitidos
Padrón electoral
Participantes
Totales de votos
Tiempo restante
Posición electoral de los partidos
Estadísticas generales
Módulo #4 - Planchas Electorales

Permitirá:

Crear planchas electorales
Registrar candidatos
Registrar puestos
Agregar logo del partido
Editar información de partidos
Módulo #5 - Registro de Usuarios

Aquí se registrarán:

Votantes
Administradores
Participantes

Datos principales:

Nombre completo
Curso
Sección
Matrícula
Usuario
Contraseña
Rol
Módulo #6 - Login

Permitirá iniciar sesión según el rol del usuario.

Roles posibles:

Administrador
Votante
Supervisor
Módulo #7 - Panel de Votaciones

Panel dinámico que mostrará:

Porcentaje de votos emitidos
Porcentaje de votos nulos
Participación electoral
Gráficos estadísticos
Resultados en tiempo real
Reglas del Negocio

El sistema debe cumplir con las siguientes reglas:

Un usuario no puede votar más de dos veces.
Las votaciones no pueden ser manipuladas por terceros.
Un votante de un padrón X no puede votar en otro padrón.
La votación debe ser secreta.
Un partido podrá saber si una persona votó, pero no por quién votó.
Reportes del Sistema

El sistema debe generar:

Reporte de Plancha Ganadora
Total de votos
Porcentaje obtenido
Posición final
Estadísticas generales
Reporte de Integrantes del Partido
Lista de participantes
Puestos ocupados
Información general
Reporte General de Votos
Total de votos emitidos
Votos válidos
Votos nulos
Participación electoral
Reportes Generales
Listado de votantes
Participantes registrados
Usuarios del sistema
Historial electoral
Estructura del Proyecto
SistemaVotaciones/
│
├── CapaEntidad/
├── CapaDatos/
├── CapaNegocio/
├── CapaPresentacion/
├── BaseDeDatos/
└── Reportes/
Base de Datos

La base de datos almacenará:

Usuarios
Roles
Planchas electorales
Candidatos
Participantes
Votaciones
Resultados
Estadísticas
Instalación
1. Clonar el repositorio
git clone https://github.com/nasr1422/sistema-de-votaciones.git
2. Abrir el proyecto

Abrir la solución en Visual Studio.

3. Configurar la Base de Datos
Crear la base de datos.
Ejecutar los scripts SQL.
Configurar la cadena de conexión.
4. Ejecutar el Proyecto

Ejecutar desde Visual Studio presionando:

F5
Objetivo Académico

Este proyecto fue desarrollado como práctica académica para reforzar habilidades en:

Desarrollo de software
Programación Orientada a Objetos
Diseño de sistemas
Bases de datos
Arquitectura MVC
Git y GitHub
Trabajo estructurado en capas
Autor

Miguel Angel Vargas Rodriguez

Licencia

Proyecto desarrollado únicamente con fines educativos y académicos.

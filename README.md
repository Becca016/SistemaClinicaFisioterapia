# Sistema de Gestión de Clínica de Fisioterapia

Aplicación de escritorio desarrollada en C# y Windows Forms para gestionar las operaciones administrativas de una pequeña clínica de fisioterapia.

El proyecto tiene como objetivo facilitar la organización de pacientes, citas y usuarios, aplicando una arquitectura en capas y utilizando SQL Server como sistema de gestión de base de datos.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** .NET Framework 4.7.2
- **Interfaz gráfica:** Windows Forms
- **Base de datos:** Microsoft SQL Server
- **IDE:** Visual Studio 2019
- **Control de versiones:** Git y GitHub

## Arquitectura

El sistema está organizado mediante una arquitectura en capas para separar las responsabilidades y facilitar el mantenimiento del código.

- **CapaEntidad:** contiene las entidades del sistema.
- **CapaDatos:** gestiona el acceso a los datos y las operaciones con la base de datos.
- **CapaNegocio:** contiene la lógica y las reglas de negocio.
- **CapaPresentacion:** contiene los formularios y la interfaz gráfica.
- **SistemaFisioterapia:** proyecto ejecutable de la aplicación.

## Funcionalidades

El proyecto contempla los siguientes módulos:

- Inicio de sesión de usuarios.
- Gestión de usuarios.
- Cambio de contraseña.
- Gestión de pacientes.
- Gestión de citas.
- Agenda de citas.

## Seguridad

Se implementó el almacenamiento seguro de contraseñas mediante PBKDF2, utilizando salt aleatorio y derivación de claves para evitar almacenar contraseñas en texto plano.

## Estado del proyecto

Proyecto personal en desarrollo, orientado a la aplicación práctica de conocimientos de programación, bases de datos, arquitectura en capas y desarrollo de aplicaciones de escritorio.

## Desarrollo asistido por IA

Durante el desarrollo se utilizaron herramientas de inteligencia artificial con agentes para apoyar tareas de programación, revisión de código, análisis de errores y resolución de problemas técnicos.

La implementación, revisión y validación de los cambios se realizaron de manera incremental.

## Autora
Rebeca Lezcano

Proyecto desarrollado como parte de mi portafolio personal para demostrar conocimientos y habilidades en desarrollo de aplicaciones con C# y SQL Server.

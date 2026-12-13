# -- Nombre del Proyecto --
-- Escribe aquí la descripción del proyecto --

## Estructura de directorios
El proyecto se compone de los siguientes directorios principales:
* Analisis.- Contiene archivos referentes al análisis del proyecto.
* Base de datos.- Contiene archivos sobre la base de datos.
  * DBBackups.- Directorio utilizado para guardar backups de la base de datos. Este directorio es para uso exclusivo local del usuario y los archivos aquí contenidos serán ignorados por el repositorio.
  * Scripts.- Contiene scrips para la base de datos. Por ejemplo, para crear la base de datos, agregar datos iniciales, etc.
* Documentos.- Contiene documentos del proyecto. Por ejemplo: Manual de usuario, Documentos técnicos, etc.
* Imagenes.- Contiene imágenes utilizadas para el proyecto. Por ejemplo imágen de logotipos.
* Sistema.- Contiene el código fuente del proyecto. Dentro de este directorio se crearán los directorios para las diferentes soluciones pertenecientes al proyecto.

### Ignorar archivos en directorios temporales
Dentro del proyecto pueden existir directorios que contengan archivos que no sean o no deban ser agregados al repositorio y sean de uso exclusivo para el ambiente local de trabajo.
Para poder ignorar los archivos dentro de estos directorios se deberá agregar un archivo *.gitignore* que contenga lo siguiente:

**.gitignore:**
```
# Ignore everything
*

# But not these files...
!.gitignore
```
### Creado por:
[AntaresSoft](http://antaressoft.com/)
### Contacto:
[contacto@antaressoft.com](mailto://gabriel.marquez@antaressoft.com)

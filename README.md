# Reproducción de Proyectos Multimedia

Este repositorio contiene tres proyectos desarrollados para la materia **Desarrollo de Aplicaciones Multimedia (INF-263)**.

- **Proyecto A:** Clasificación de texturas (césped, tierra, cemento, asfalto) mediante firmas espectrales y distancia euclidiana.
- **Proyecto B:** Filtro de suavizado (Box Blur 3×3) para reducción de ruido.
- **Proyecto C:** Cover animado de "La Vaca Lola" con audio generado por IA (Gemini + Lala.ai) y sincronización rítmica.

A continuación se indican los pasos necesarios para ejecutar cada uno en tu máquina local.

---

## Requisitos previos generales

- **Sistema operativo:** Windows (para proyectos A y B), cualquier SO con servidor web (para proyecto C).
- **Software necesario:**
  - Visual Studio (2019 o posterior) con carga de trabajo "Desarrollo de escritorio .NET".
  - SQL Server (Express, Developer o LocalDB) para el Proyecto A.
  - Unity (versión 2021 LTS o superior) para abrir/compilar el Proyecto C.
  - Un servidor web local (Python, Node.js, IIS Express, etc.) para ejecutar la versión WebGL del Proyecto C.

---

## Proyecto A: Clasificador de Texturas (C# / Windows Forms)

### Estructura esperada
- Carpeta `ProyectoA/` con archivo `.sln` y código fuente.
- Base de datos SQL Server con tablas de firmas espectrales.

### Pasos para reproducir

1. **Abrir la solución**  
   Navega a la carpeta `ProyectoA` y haz doble clic en `ClasificadorTexturas.sln` (o ábrelo desde Visual Studio: `Archivo → Abrir → Proyecto/Solución`).

2. **Restaurar paquetes NuGet** (si los hay)  
   En Visual Studio, ve a `Herramientas → Administrador de paquetes NuGet → Restaurar paquetes`.

3. **Configurar la base de datos**  
   - Asegúrate de tener SQL Server en ejecución.  
   - En el archivo `App.config` o en la cadena de conexión del código, ajusta el `Data Source` (ej. `localhost\SQLEXPRESS`) y las credenciales.  
   - Ejecuta el script SQL para crear la base de datos y las tablas necesarias (por ejemplo, `Texturas` con columnas para matiz, saturación, valor, desviación estándar, etc.).

4. **Compilar y ejecutar**  
   - Presiona `F6` para compilar.  
   - Presiona `F5` (o haz clic en "Iniciar") para ejecutar la aplicación.

5. **Uso básico**  
   - Carga una imagen (botón "Abrir imagen").  
   - El programa dividirá la imagen en celdas, calculará la firma espectral de cada una y la comparará con las firmas almacenadas.  
   - Se mostrará un mapa temático coloreado y los porcentajes de cobertura.

> **Nota:** Si no tienes SQL Server, puedes usar SQL Server LocalDB (incluido con Visual Studio) o adaptar el código para usar archivos XML/JSON.

---

## Proyecto B: Filtro de Suavizado (C# / Windows Forms)

### Estructura esperada
- Carpeta `ProyectoB/` con solución de Visual Studio y formulario principal.

### Pasos para reproducir

1. **Abrir la solución**  
   Doble clic en `FiltroSuavizado.sln` dentro de la carpeta `ProyectoB`.

2. **Compilar**  
   Presiona `F6` o selecciona `Compilar → Compilar solución`.

3. **Ejecutar**  
   Presiona `F5` para iniciar la aplicación.

4. **Probar el filtro**  
   - Haz clic en "Cargar imagen" y selecciona una imagen (JPG, PNG, BMP).  
   - Pulsa el botón "Aplicar filtro de suavizado 3×3".  
   - Se mostrará la imagen resultante con el efecto Box Blur.  
   - Puedes guardar el resultado usando "Guardar imagen".

### Nota técnica
El algoritmo implementa una convolución con kernel de promedio 3×3 sobre los canales RGB. No se utiliza ninguna biblioteca externa; la manipulación se hace directamente con `Bitmap` y `GetPixel/SetPixel` (o `LockBits` para mejor rendimiento).

---

## Proyecto C: Cover "La Vaca Lola" (Unity WebGL)

### Estructura esperada
- Carpeta `ProyectoC/` que contiene la carpeta `Assets` y demás archivos de proyecto de Unity.
- Audio generado externamente (música instrumental + voz) y animación sincronizada.

### Opción 1: Ejecutar dentro del Editor de Unity

1. **Abrir el proyecto en Unity Hub**  
   - Abre Unity Hub → "Abrir proyecto" → selecciona la carpeta `ProyectoC`.  
   - Espera a que se importen todos los assets.

2. **Reproducir la escena**  
   - Asegúrate de que la escena principal (por ejemplo, `EscenaPrincipal.unity`) esté cargada.  
   - Pulsa el botón **Play** (triángulo) en la parte superior.  
   - La animación comenzará automáticamente con el audio sincronizado.

### Opción 2: Compilar a WebGL y levantar un servidor local

Esta es la forma recomendada si deseas distribuir la aplicación como página web.

#### 2.1 Compilar a WebGL desde Unity

1. En Unity, ve a `File → Build Settings`.  
2. Selecciona la plataforma **WebGL** y haz clic en "Switch Platform".  
3. Añade la escena principal a "Scenes in Build".  
4. Haz clic en **Build** y elige una carpeta vacía (por ejemplo, `BuildWebGL`).  
5. Espera a que termine la compilación. Se generarán archivos como `index.html`, archivos `.wasm`, `.js`, `.data`, etc.

#### 2.2 Levantar un servidor HTTP local

Para evitar problemas de CORS y política de archivos locales, debes servir la carpeta compilada mediante un servidor HTTP.

**Con Python (si está instalado):**
```bash
# Navega a la carpeta que contiene index.html
cd ruta/a/BuildWebGL

# Python 3
python -m http.server 8000

# Python 2
python -m SimpleHTTPServer 8000
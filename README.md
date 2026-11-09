# SecurityBatallon

Aplicación ASP.NET Web Forms para control de acceso de personal y vehículos, con reconocimiento biométrico ArcFace mediante un servicio FastAPI local.

## Arquitectura

- **Web:** ASP.NET Web Forms sobre .NET Framework 4.7.2 e IIS.
- **Biometría:** FastAPI, DeepFace y ArcFace en Python 3.11 x64.
- **Base de datos:** SQL Server. La aplicación y la API biométrica comparten la carpeta de fotos; no se copian imágenes a la carpeta de publicación.
- FastAPI escucha únicamente en `127.0.0.1`. En el despliegue de un solo servidor, IIS se comunica con la API local; no se publique el puerto 8000 en la red.

## Preparar el servicio biométrico

Requisitos:

- Windows x64 y CPython 3.11 x64.
- Acceso de escritura para la cuenta del servicio a las carpetas de fotos y de modelos.
- Acceso a Internet durante la primera inicialización para descargar los pesos oficiales de ArcFace.

Desde `ServicioBiometricoDeepFace`:

1. Ejecuta `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\preparar_entorno.ps1`. Crea `.venv`, instala las dependencias fijadas y ejecuta las pruebas.
2. Copia `.env.example` a `.env` y configura rutas persistentes fuera del directorio publicado. Asigna esas rutas a `DB_PATH`, `DEEPFACE_HOME` y `HAAR_CASCADE_PATH`. `DB_PATH` y `CapturasFacialesPath` deben señalar exactamente al mismo directorio absoluto.
3. Otorga permisos de lectura sobre las fotos y el clasificador Haar; concede escritura únicamente donde se guardan las capturas y los pesos de DeepFace.
4. Ejecuta `iniciar_servicio.bat` bajo la misma cuenta que usará FastAPI en producción. Espera hasta que `/api/v1/health` indique `status=ONLINE` y `model_ready=true`.
5. Mantén el servicio con una cuenta de Windows dedicada y una herramienta de administración de servicios aprobada por la organización. Configura inicio automático, reinicio ante fallos y persistencia de logs. No uses `--reload` en producción.

Comprobación de disponibilidad:

```powershell
Invoke-RestMethod http://127.0.0.1:8000/api/v1/health
```

La respuesta no incluye la ruta local de las imágenes. `STARTING` indica que el modelo aún se prepara; `DEGRADED` indica un error de inicialización. No se debe publicar la web ni habilitar el reconocimiento hasta que el modelo esté listo.

`MAX_IMAGE_BYTES` limita las imágenes recibidas. El servicio acepta JPEG y PNG. La API no habilita CORS ni documentación OpenAPI en modo de producción.
El umbral ArcFace debe validarse con el conjunto de datos y condiciones de captura del despliegue. ArcFace identifica similitud facial; no proporciona por sí solo detección de suplantación ni prueba de vida.

## Publicar la aplicación web

1. Instala IIS con ASP.NET 4.x y las características necesarias para ASP.NET Web Forms. Para compilar, instala Visual Studio Build Tools con las herramientas de compilación web y el Developer Pack de .NET Framework 4.7.2.
2. Restaura los paquetes NuGet y compila `ProyectoIndividual/ProyectoIndividual.csproj` con configuración `Release`.
3. Publica el proyecto web a un directorio dedicado usando el destino de publicación **Folder** de Visual Studio/Build Tools. No copies `CapturasFaciales`, `EvidenciaForense`, `.env`, `.venv` ni la caché `.deepface` al directorio público de IIS.
4. En `Web.config` publicado, reemplaza `REPLACE_WITH_SQL_SERVER` por el servidor SQL aprobado y `REPLACE_WITH_PERSISTENT_CAPTURE_DIRECTORY` por el mismo directorio absoluto configurado como `DB_PATH` para FastAPI. La transformación Release habilita cifrado y validación del certificado; configura una identidad de aplicación con los permisos mínimos sobre la base de datos. No desactives la validación del certificado en producción.
5. Configura el grupo de aplicaciones como **.NET CLR v4.0**, canalización **Integrated** y una identidad dedicada. Mantén secretos y cadenas de conexión fuera del código fuente y restringe los permisos del directorio publicado.
6. Configura HTTPS en IIS y verifica certificados, DNS, reglas de firewall y copias de seguridad de SQL Server y las imágenes biométricas. La captura de cámara del navegador requiere un contexto seguro HTTPS fuera de `localhost`.
7. Conserva `DeepFaceServiceUrl=http://127.0.0.1:8000` cuando la web y el servicio corran en el mismo servidor. Si se separan en distintos servidores, no expongas esta API sin autenticación, TLS y controles de red adecuados.

`Web.Release.config` quita el modo debug, configura errores remotos y cifra la conexión SQL. La cadena publicada contiene intencionalmente un marcador que debe sustituirse antes de desplegar.

## Desarrollo local

Desde la raíz del repositorio:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\ejecutar.ps1
```

El lanzador inicia el servicio biométrico, espera la preparación completa de ArcFace y luego usa IIS Express. Para crear el entorno Python reproducible, ejecuta primero `ServicioBiometricoDeepFace\preparar_entorno.ps1`. IIS Express es solo para desarrollo; la publicación debe usar IIS.

## Validaciones

```powershell
dotnet build .\ProyectoIndividual\ProyectoIndividual.csproj --configuration Release --no-restore
Set-Location .\ServicioBiometricoDeepFace
.\.venv\Scripts\python.exe -m unittest discover -s tests -v
```

La compilación del proyecto clásico de .NET Framework puede mostrar advertencias existentes por archivos C# incluidos más de una vez; deben atenderse en una revisión aparte si se desea limpiar el proyecto.

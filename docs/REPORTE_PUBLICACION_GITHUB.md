# REPORTE PUBLICACION GITHUB

## 1. Estado inicial del repositorio
- Carpeta: `C:\Users\Aleks Andrew\Videojuego`
- Rama local: `main`
- Ultimo commit local conocido al inicio: `c9f3def feat: create and polish Raranes 2D game`
- Remoto: `origin https://github.com/AndrewGranados/Videojuego-Raranes.git`
- `git status` inicial: arbol limpio, con dos archivos no rastreados en la raiz: `aleks123` y `aleks123.pub` (clave SSH generada previamente con nombre incorrecto).
- `git ls-remote origin refs/heads/main` inicial: sin salida (rama remota no publicada).
- `gh` no estaba instalado/disponible en el entorno.
- El repositorio contenia 563 archivos rastreados; el pack local pesaba ~39.72 MiB. `Builds/` estaba rastreado (157 archivos, ~123.17 MiB en disco), incluyendo binarios grandes como `UnityPlayer.dll` (~36.7 MB) y assets `.resS`.

## 2. Causa identificada o hipotesis mas probable del error HTTP 408
- Hipotesis principal: el push HTTPS fallo por el tamano/cantidad de objetos enviados, especialmente la build de Windows rastreada en Git (`Builds/` con binarios grandes). Los intentos previos reportados por el usuario mostraron `RPC failed; HTTP 408` y `send-pack: unexpected disconnect while reading sideband packet` tras ~39.71 MiB transferidos.
- Evidencia de apoyo: la lectura HTTPS al repo respondia (HTTP 301/ls-remote accesible), pero la rama `main` no aparecia en remoto. Un nuevo intento HTTPS con buffer/configuracion ampliada fallo con `curl 55 Send failure: Connection was reset` y la rama seguia sin publicarse.
- Tras retirar `Builds/` del seguimiento Git (manteniendo los archivos localmente) y crear un commit de limpieza, el push HTTPS completo y publico la rama.

## 3. Cambios realizados en la configuracion
- Se movieron las claves SSH generadas previamente desde la raiz del repo a la ubicacion estandar del usuario:
  - `aleks123` -> `%USERPROFILE%\.ssh\raranes_ed25519`
  - `aleks123.pub` -> `%USERPROFILE%\.ssh\raranes_ed25519.pub`
- No se sobrescribieron claves existentes en `.ssh`.
- Se agrego `Builds/` a `.gitignore` con comentario explicativo.
- Se ejecuto `git rm -r --cached --ignore-unmatch Builds` para dejar de rastrear la build sin eliminarla localmente.
- No se modifico configuracion global de Git, no se desactivo TLS, no se hizo force push, no se reinicializo Git.

## 4. Metodo de autenticacion y transporte utilizado, sin revelar secretos
- Autenticacion/transportes evaluados:
  - HTTPS remoto existente: lectura OK; push inicial/fallido por tamano/desconexion.
  - SSH con clave localizada (`raranes_ed25519`): probado en `github.com:22` y `ssh.github.com:443` con `IdentitiesOnly=yes`; ambos devolvieron `Permission denied (publickey)`. No se cambio el remoto a SSH porque la clave publica no estaba autorizada en GitHub.
- Metodo final usado para publicar: **HTTPS** contra `origin` (`https://github.com/AndrewGranados/Videojuego-Raranes.git`), usando credenciales del sistema/Git Credential Manager ya disponibles en el entorno, con `GIT_TERMINAL_PROMPT=0`, `http.version=HTTP/1.1` y `http.postBuffer=524288000`.
- No se expusieron claves privadas, tokens, contrasenas ni credenciales.

## 5. Archivos incluidos y excluidos
- Incluidos/publicados en el repo (seguimiento Git): `Assets/`, `Packages/`, `ProjectSettings/`, `README.md`, `docs/`, `Backups/`, `.gitignore`, codigo fuente, escenas, prefabs, recursos graficos/audio, pruebas/herramientas presentes en el proyecto.
- Excluidos del seguimiento/publicacion por `.gitignore` o por politica: `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `.vs/`, `.idea/`, `*.csproj`, `*.sln`, etc.
- `Builds/` fue **excluido del seguimiento Git** en el commit de limpieza y agregado a `.gitignore`; los archivos de build permanecen localmente en `Builds/Windows/`. Motivo: binarios grandes provocaban fallo de push HTTP 408/reset. Para distribuir la build, se recomienda GitHub Releases o Git LFS si se decide versionarla.
- No se incluyeron claves privadas, tokens ni archivos personales sensibles.

## 6. Comandos importantes ejecutados
```powershell
git status
git log -1 --oneline
git remote -v
git ls-remote origin refs/heads/main
git branch --show-current
git config --local --list
Get-Content .gitignore
git lfs ls-files
git count-objects -vH
git ls-files | Measure-Object -Line
git ls-remote --heads https://github.com/AndrewGranados/Videojuego-Raranes.git
gh repo view AndrewGranados/Videojuego-Raranes --json ...   # gh no disponible
git config --list --show-origin | Select-String "http|lfs|credential|ssl|ssh|pack|buffer|proxy"
# Inspeccion de archivos grandes rastreados / Builds
ssh -i "$env:USERPROFILE\.ssh\raranes_ed25519" -o IdentitiesOnly=yes -T git@github.com
ssh -i "$env:USERPROFILE\.ssh\raranes_ed25519" -o IdentitiesOnly=yes -p 443 -T git@ssh.github.com
# Movimiento de claves a %USERPROFILE%\.ssh\raranes_ed25519*
git -c http.version=HTTP/1.1 -c http.postBuffer=524288000 -c http.lowSpeedLimit=0 -c http.lowSpeedTime=999999 push -u origin main  # fallo: curl 55/reset
git rm -r --cached --ignore-unmatch Builds
# Actualizacion de .gitignore para ignorar Builds/
git add .gitignore
git commit -m "chore: stop tracking Windows build artifacts"
$env:GIT_TERMINAL_PROMPT='0'; git -c http.version=HTTP/1.1 -c http.postBuffer=524288000 push -u origin main  # exito
git ls-remote origin refs/heads/main
git rev-parse HEAD
git status
```

## 7. Hash del commit local y hash de la rama remota
- Commit local anterior preservado: `c9f3def2aa6afbbed4d666454daeed15ad04b87f` (`feat: create and polish Raranes 2D game`)
- Commit local actual/HEAD: `c6c8d4cbf9b0533da619a2c2c86e40eadbdc3bd8` (`chore: stop tracking Windows build artifacts`)
- Hash remoto `refs/heads/main`: `c6c8d4cbf9b0533da619a2c2c86e40eadbdc3bd8`
- Coincidencia local/remoto: **SI**

## 8. Resultado de la verificacion de GitHub
- `git ls-remote origin refs/heads/main` devuelve el hash `c6c8d4c...`, coincidente con `HEAD` local.
- `git status`: `On branch main`, `up to date with 'origin/main'`, working tree clean.
- Verificacion remota anonima de referencia: `git ls-remote https://github.com/AndrewGranados/Videojuego-Raranes.git refs/heads/main` devuelve el mismo hash.
- Archivos esenciales del proyecto presentes en Git: `Assets/`, `Packages/`, `ProjectSettings/`, `README.md`, `docs/` (confirmado por `git ls-files`).

## 9. Problemas pendientes, si los hubiera
- La build de Windows ya no se versiona en Git; queda local en `Builds/Windows/`. Si se desea publicarla en GitHub, conviene subirla como **GitHub Release asset** o evaluar Git LFS.
- La clave SSH localizada (`raranes_ed25519`) no esta autorizada en GitHub; el push se completo por HTTPS. Si se quiere usar SSH a futuro, hay que agregar la clave publica correspondiente en la cuenta de GitHub.
- `gh` CLI no esta instalado; la verificacion se hizo con Git/ls-remote.

## 10. Estado final
**PUBLICADO Y VERIFICADO**

Repositorio: https://github.com/AndrewGranados/Videojuego-Raranes
Rama: `main`
Commit publicado: `c6c8d4cbf9b0533da619a2c2c86e40eadbdc3bd8`

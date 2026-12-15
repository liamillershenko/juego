# Brecha AR

Proyecto Unity 6.3 LTS para Android con AR Foundation 6.3 y ARCore.

## Estado actual

El proyecto ya contiene:

- escena `Assets/Scenes/EscenaJuego.unity`;
- biblioteca `Assets/ReferenceImageLibrary.asset`;
- prefabs `Portal`, `Explorador` y `DronPlatillo`;
- los 8 scripts obligatorios;
- configuración Android ARM64/IL2CPP;
- APK generado en `Builds/BrechaAR.apk`.

## Abrir y probar

1. Abre Unity Hub.
2. Agrega la carpeta `juego`.
3. Usa Unity 6.3 LTS (`6000.3.30f1`).
4. Abre `Assets/Scenes/EscenaJuego.unity`.

En Unity puedes ejecutar:

- `Brecha AR > Validar escena`
- `Brecha AR > Construir APK`

La escena no puede reconocer pósters reales dentro del editor de Windows.
Para probar la Realidad Aumentada, instala el APK en un teléfono Android
compatible con ARCore.

## Instalar el APK

1. Copia `Builds/BrechaAR.apk` al teléfono.
2. Instala el archivo.
3. Permite el acceso a la cámara.
4. Imprime los pósters:
   - `Assets/Posters/poster_portal_imprimir_A4.png`
   - `Assets/Posters/poster_estacion_imprimir_A4.png`
5. Pégalos en paredes distintas.
6. Abre la app y apunta primero al póster del portal.

## Requisitos técnicos

- Android 10/API 29 o superior.
- ARCore compatible.
- Arquitectura ARM64.
- Cámara habilitada.
- Pósters impresos en A4 horizontal, papel mate y sin plastificar.

## Scripts obligatorios

- `GameManager.cs`
- `PortalPlacer.cs`
- `RechargeStation.cs`
- `EnemySpawner.cs`
- `Enemy.cs`
- `PlayerWeapon.cs`
- `PortalCore.cs`
- `DamageFlash.cs`

La jerarquía exacta se crea en `EscenaJuego.unity`. Los componentes están
conectados automáticamente por el generador.

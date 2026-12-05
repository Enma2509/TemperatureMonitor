# Temperature Monitor — PIC16F877A + LM35

Versión original probada durante el taller de Programación Avanzada, el 4 de diciembre de 2026. Prototipo educativo de monitoreo de temperatura ambiental, no es un dispositivo médico y no debe conectarse a personas.

## Estado al finalizar

Se construyó el circuito, se compiló y grabó el PIC, se verificó la salida USART en PuTTY, se ejecutó la aplicación Windows Forms con el circuito y se exportaron datos CSV. Se publicó y abrió el ejecutable independiente en Windows 11. Los dos LED alternan cada aproximadamente 500 ms como indicador de funcionamiento del PIC. El firmware hace una conversión ADC por muestra. Este paquete contiene únicamente la versión original; las propuestas de mejora posteriores no forman parte del sistema probado.

## Estructura

- `app/`: solución y código C# original.
- `firmware/mplab/Temperatura_PIC.X/`: proyecto MPLAB X original; se excluyen archivos generados de compilación y preferencias locales.
- `firmware/main.c`: copia idéntica del main.c real del proyecto MPLAB.
- `firmware/hex/`: HEX original recuperado del proyecto.
- `firmware/examples/`: ejemplos de pruebas iniciales reconstruidos a partir del historial, no copias verificadas de los archivos originales de esas etapas.
- `data/`: CSV originales de las pruebas.
- `docs/`: guías HTML históricas, herramientas, conexiones y estado de validación.
- `evidence/`: capturas disponibles de la versión original.
- `scripts/publish.cmd`: comando de publicación independiente.

## Arquitectura

```mermaid
flowchart LR
    A[LM35] --> B[Filtro RC]
    B --> C[PIC16F877A ADC 10 bits]
    C --> D[USART 9600 8N1]
    D --> E[Adaptación de nivel si corresponde]
    E --> F[HW-409 USB-UART]
    F --> G[C# Windows Forms]
    G --> H[Gráfica y estadísticas]
    G --> I[CSV]
```

## Entorno utilizado

MPLAB X 6.35, XC8 4.00, PIC16Fxxx_DFP 1.8.167, PK2CMD 1.20 con Device File 1.55, programador compatible con PICkit 2 (firmware 2.32.00), PuTTY, Visual Studio 2026, SDK .NET 11.0.100 para publicación, destino net8.0-windows, System.IO.Ports 8.0.0 y controlador CP210x. Ver [herramientas](docs/tools.md).

## Firmware

Abrir `firmware/mplab/Temperatura_PIC.X` en MPLAB X, seleccionar XC8 y PIC16F877A y usar Clean and Build. MPLAB puede regenerar sus archivos locales; no se ha probado una nueva compilación desde este archivo ZIP. También se conserva el HEX original en `firmware/hex/Temperatura_PIC.X.production.hex`.

Para programar con el método utilizado, desde la carpeta de PK2CMD:

```cmd
pk2cmd.exe -?V
pk2cmd.exe -PPIC16F877A -I
pk2cmd.exe -PPIC16F877A -F"C:\ruta\TemperatureMonitor\firmware\hex\Temperatura_PIC.X.production.hex" -M
pk2cmd.exe -PPIC16F877A -F"C:\ruta\TemperatureMonitor\firmware\hex\Temperatura_PIC.X.production.hex" -Y
```

Sustituir la ruta por la real. Comprobar Program Succeeded y Verify Succeeded. Desconectar la alimentación y el USB antes de manipular el PIC, verificar orientación en ZIF, no ignorar advertencias de tensión y cerrar el programa gráfico antes de usar PK2CMD. Confirmar niveles eléctricos del HW-409 antes de conectar. Ver [conexiones y protocolo](docs/hardware-protocol.md).

## Aplicación

Abrir `app/TemperatureMonitor.sln` en Visual Studio, restaurar NuGet y ejecutar. Cerrar PuTTY antes de conectar desde la aplicación. Con el circuito alimentado, conectar el HW-409, pulsar Refresh, seleccionar el COM correspondiente (COM6 en el equipo original), 9600 baudios, Connect y Start. Stop detiene el registro en el PC; Clear graph limpia los datos y Export CSV guarda las muestras.

## Ejecutable Windows 11 x64

Desde la raíz del repositorio, ejecutar en CMD:

```cmd
scripts\publish.cmd
```

El script utiliza la misma configuración de publicación independiente que se usó durante el taller y escribe en `dist/win-x64`. El EXE real probado permanece en `C:\Users\admin\Downloads\TemperatureMonitor_Final` en el equipo original y no se adjuntó al chat. Para conservarlo, copiar el ejecutable original a un ZIP separado y distribuirlo mediante GitHub Releases, no mediante el historial Git. No requiere instalar Visual Studio ni .NET por separado; el controlador del USB-UART puede ser necesario. No se ha probado el ejecutable en un segundo equipo.

## Evidencia y alcance

Ver [validación](docs/validation.md) para resultados y limitaciones. No se realizaron pruebas de calibración térmica con una referencia conocida ni se confirmó la tolerancia de RXD a 5 V. No se afirma cumplimiento de requisitos no comprobados. Las guías HTML son referencias históricas y pueden contener diferencias con el montaje final. Revisar permisos y privacidad antes de publicar guías o capturas. No se incluyen instaladores de terceros ni el enunciado institucional.

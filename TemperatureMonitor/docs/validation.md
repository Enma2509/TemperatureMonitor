# Estado final de validación — 4 de diciembre de 2026

## Trabajo realizado

- Alternancia de LED, prueba USART `Hello from PIC!`, compilación y programación con PK2CMD, recepción de ADC en PuTTY y visualización en Windows Forms: comprobadas durante el taller.
- Start, Stop, Clear graph y exportación CSV: funcionamiento reportado por el usuario.
- Publicación independiente Windows x64 con SDK 11.0.100 y apertura del EXE sin Visual Studio: reportadas por el usuario. Se aportó el segundo CSV tras la prueba de publicación.
- El archivo HEX recuperado es idéntico byte a byte al que se encontraba en `dist/default/production/` del proyecto MPLAB aportado.

## Registros experimentales originales

| Archivo | Muestras | Duración (s) | Frecuencia de recepción (Hz) | Saltos de índice |
|---|---:|---:|---:|---:|
| `temperature_20261204_222107.csv` | 5288 | 528.589 | 10.002 | 0 |
| `temperature_20261204_224930.csv` | 1146 | 114.477 | 10.002 | 0 |

Los datos superan 60 segundos de registro. Los tiempos se obtienen del PC y no miden independientemente el reloj del PIC. Temperaturas estimadas a partir de 5 V nominales, sin calibración.

## Límites del trabajo realizado

No se documentó una calibración con temperatura conocida, medición real de Vref, confirmación de tolerancia eléctrica del RXD del HW-409, prueba específica de tramas inválidas, desconexión/reconexión controlada ni ejecución en un segundo computador. El receptor limita los índices a 16 bits aunque el PIC transmite 32 bits. No se afirma que estos puntos se hayan resuelto. Las propuestas posteriores de modificación de firmware o aplicación no se incorporan a esta entrega.

Las capturas son del sistema original. No se incluyen el EXE original (permanece en el equipo del usuario), guía PDF final, video o enunciado institucional. No se ha recompilado el código ni reprogramado el PIC al preparar este archivo.

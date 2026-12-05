# Aplicación Windows Forms — versión original

Los archivos fuente de esta carpeta son los originales del taller. Abrir `TemperatureMonitor.sln` en Visual Studio con la carga de trabajo de escritorio .NET. El destino es `net8.0-windows`; NuGet restaura System.IO.Ports 8.0.0.

Protocolo: 9600, 8N1, ASCII `index,adc` terminado en CR/LF, 10 Hz nominales. El PIC transmite un contador uint32, aunque el receptor original admite solamente índices 0–65535. El firmware realiza una conversión ADC por período. Temperatura nominal: ADC × 500 / 1024 °C. El intervalo objetivo inicial de la aplicación es 20–24 °C, no un criterio clínico. Los LED del firmware original alternan, no representan estados de alerta.

Para instrucciones de conexión y publicación, consultar el [README principal](../README.md). No conectar el PIC directamente al RXD del adaptador sin comprobar compatibilidad eléctrica.

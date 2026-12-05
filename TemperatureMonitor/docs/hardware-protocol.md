# Hardware y protocolo

## Conexiones

| Señal | Conexión |
|---|---|
| VDD | PIC 11 y 32 a +5 V |
| VSS | PIC 12 y 31 a GND |
| MCLR | PIC 1 a +5 V mediante 10 kΩ |
| Oscilador | Cristal 20 MHz entre 13 y 14; 22 pF de cada extremo a GND |
| PGM | PIC 36 a GND mediante 10 kΩ (LVP ON) |
| Sensor | LM35 alimentado a 5 V, GND común; Vout por 1 kΩ a AN0/pin 2; 47 µF del nodo AN0 a GND (negativo a GND) |
| LED RB0 | RB0/pin 33, LED y resistencia 330 Ω a GND |
| LED RB1 | RB1/pin 34, LED y resistencia 330 Ω a GND |
| TX | RC6/pin 25 a RXD del HW-409 con adaptación de nivel apropiada si no se confirma tolerancia a 5 V |
| HW-409 | 5V y GND a rieles correspondientes; TXD sin conectar |

Usar desacoplo de 100 nF cercano a cada par VDD/VSS (recomendación de diseño; confirmar presencia física). Confirmar la corriente disponible del puerto y el voltaje real. Una única fuente de alimentación. No conectar a personas. Para programar mediante ZIF, retirar el PIC con ambas fuentes desconectadas. Para el RXD no se ha confirmado la variante de CP210x: el divisor propuesto fue 1 kΩ en serie y 1.5 kΩ del nodo RXD a GND (aprox. 3 V con entrada de 5 V); verificar niveles contra la ficha del módulo antes de usar. La comunicación exitosa no demuestra por sí sola tolerancia eléctrica.

## Adquisición

- ADC 10 bits, AN0, referencia VDD/VSS nominal 5 V, resultado justificado a la derecha.
- LM35: 10 mV/°C. Conversión de la aplicación: `T = adc * 500 / 1024` para 5 V nominales. Resolución nominal 0.4883 °C/cuenta. No equivale a exactitud.
- RC 1 kΩ y 47 µF: corte teórico 3.39 Hz. Atenuación limitada a 5 Hz; adecuada como filtrado básico para señales térmicas lentas, no garantía de ausencia de aliasing.
- Timer1: Fosc/4, prescaler 1:8, 62500 cuentas, precarga 3036 (0x0BDC). Período nominal 100 ms, más sobrecarga de software.
- Firmware original: una conversión ADC cada período.

## Tramas

9600 baudios, 8N1, sin control de flujo. ASCII `index,adc\r\n`, por ejemplo `152,51`. USART BRGH=1, SPBRG=129 con 20 MHz: 9615.38 baudios nominales (error +0.16%). `index` uint32, `adc` 0–1023. Máximo 17 bytes incluyendo CR/LF: 1700 bit/s a 10 Hz, 17.7% del enlace. El receptor original admite índices de 0 a 65535; el PIC utiliza uint32. Los registros más largos pueden superar este límite. El protocolo no tiene CRC ni identificador de arranque; no distingue todos los reinicios y no detecta todos los errores que producen tramas sintácticamente válidas.

## LED originales

RB0 y RB1 alternan cada cinco muestras (~500 ms). Indican actividad del PIC, no un estado de alerta térmica.

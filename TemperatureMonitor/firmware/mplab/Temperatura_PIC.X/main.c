
#include <xc.h>
#include <stdint.h>

// Configuration bits
#pragma config FOSC = HS
#pragma config WDTE = OFF
#pragma config PWRTE = ON
#pragma config BOREN = ON
#pragma config LVP = ON
#pragma config CPD = OFF
#pragma config WRT = OFF
#pragma config CP = OFF

#define _XTAL_FREQ 20000000

// ===============================
// USART - 9600 baud
// ===============================

void UART_Init(void) {
    TRISCbits.TRISC6 = 1;
    TRISCbits.TRISC7 = 1;

    TXSTA = 0x00;
    RCSTA = 0x00;

    SPBRG = 129;

    TXSTAbits.BRGH = 1;
    TXSTAbits.SYNC = 0;
    RCSTAbits.SPEN = 1;
    TXSTAbits.TXEN = 1;
}

void UART_Write(char data) {
    while (!PIR1bits.TXIF);
    TXREG = data;
}

void UART_Write_Number(uint32_t number) {
    char digits[10];
    uint8_t i = 0;

    do {
        digits[i++] = '0' + (number % 10);
        number /= 10;
    } while (number > 0);

    while (i > 0) {
        UART_Write(digits[--i]);
    }
}

// ===============================
// ADC - LM35 on AN0
// ===============================

void ADC_Init(void) {
    TRISAbits.TRISA0 = 1;

    // AN0 analog, VDD/VSS reference
    // Right justified, FOSC/64
    ADCON1 = 0xCE;

    // Channel AN0, ADC enabled
    ADCON0 = 0x81;

    __delay_us(30);
}

uint16_t ADC_Read(void) {
    __delay_us(30);

    // Start conversion
    ADCON0 |= 0x04;

    // Wait until conversion finishes
    while (ADCON0 & 0x04);

    return ((uint16_t)ADRESH << 8) | ADRESL;
}

// ===============================
// Timer1 - 100 ms
// ===============================

void Timer1_Start(void) {
    T1CON = 0x30;

    TMR1H = 0x0B;
    TMR1L = 0xDC;

    PIR1bits.TMR1IF = 0;

    T1CON = 0x31;
}

// ===============================
// Main program
// ===============================

void main(void) {
    uint16_t adc_value;
    uint32_t sample = 0;
    uint8_t led_counter = 0;
    uint8_t led_state = 1;

    PORTB = 0x00;

    TRISBbits.TRISB0 = 0;
    TRISBbits.TRISB1 = 0;

    UART_Init();
    ADC_Init();

    PORTB = 0x01;

    while (1) {
        Timer1_Start();

        // Read temperature sensor
        adc_value = ADC_Read();

        // Send sample number and ADC value
        UART_Write_Number(sample);
        UART_Write(',');
        UART_Write_Number(adc_value);
        UART_Write('\r');
        UART_Write('\n');

        sample++;

        // Alternate LEDs every 500 ms
        led_counter++;

        if (led_counter >= 5) {
            led_counter = 0;
            led_state = !led_state;

            PORTB = led_state ? 0x01 : 0x02;
        }

        // Wait for the next sample
        while (!PIR1bits.TMR1IF);
    }
}

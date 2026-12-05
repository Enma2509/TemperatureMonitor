#include <xc.h>
#include <stdint.h>
#pragma config FOSC = HS
#pragma config WDTE = OFF
#pragma config PWRTE = ON
#pragma config BOREN = ON
#pragma config LVP = ON
#pragma config CPD = OFF
#pragma config WRT = OFF
#pragma config CP = OFF
#define _XTAL_FREQ 20000000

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

void UART_Write_Text(const char *text) {
    while (*text != '\0') UART_Write(*text++);
}
void main(void) {
    PORTB = 0x00;
    TRISBbits.TRISB0 = 0;
    TRISBbits.TRISB1 = 0;
    UART_Init();
    while (1) {
        PORTB = 0x01;
        UART_Write_Text("Hello from PIC!\r\n");
        __delay_ms(500);
        PORTB = 0x02;
        __delay_ms(500);
    }
}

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
void main(void) {
    PORTB = 0x00;
    TRISBbits.TRISB0 = 0;
    TRISBbits.TRISB1 = 0;
    while (1) {
        PORTB = 0x01;
        __delay_ms(500);
        PORTB = 0x02;
        __delay_ms(500);
    }
}

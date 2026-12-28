bits 64
section .text

global Out8
Out8:
    mov al, dl
    mov dx, cx
    out dx, al
    ret

global In8
In8:
    mov dx, cx
    in al, dx
    ret
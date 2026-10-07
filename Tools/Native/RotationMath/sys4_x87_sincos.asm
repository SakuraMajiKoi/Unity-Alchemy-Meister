; Owned implementation of492E66 hardware sine/cosine primitive. Windows x64 ABI.
; Output [sin,cos]; preserve caller x87 control word and leave stack balanced.
.code
sys4_x87_controlword PROC
 sub rsp,16
 fnstcw word ptr [rsp]
 movzx eax,word ptr [rsp]
 add rsp,16
 ret
sys4_x87_controlword ENDP
sys4_x87_sincos PROC
 sub rsp,24
 movss dword ptr [rsp],xmm0
 fnstcw word ptr [rsp+8]
 mov ax,word ptr [rsp+8]
 and ax,0F0FFh
 or ax,003Fh
 mov word ptr [rsp+10],ax
 fldcw word ptr [rsp+10]
 fld dword ptr [rsp]
 fsincos
 fstp dword ptr [rdx+4]
 fstp dword ptr [rdx]
 fldcw word ptr [rsp+8]
 add rsp,24
 ret
sys4_x87_sincos ENDP
END

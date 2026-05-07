saldo = 1000.00
retiros = 0

print("== CAJERO AUTOMÁTICO ==")
print(f"Saldo disponible: S/{saldo:.2f}")

while True:
        try:
            monto = float(input("Monto a retirar (0 para salir): "))
        except ValueError:
            print("Error: ingrese un número válido.")
            continue

        if monto == 0:
            break

        if monto < 0:
            print("Error: monto inválido.")
        elif monto > saldo:
            print("Error: el monto excede el saldo disponible.")
        else:
            saldo -= monto
            retiros += 1
            print(f"Retiro exitoso. Nuevo saldo: S/{saldo:.2f}")

print("\n== RESUMEN ==")
print(f"Saldo restante: S/{saldo:.2f}")
print(f"Cantidad de retiros: {retiros}")
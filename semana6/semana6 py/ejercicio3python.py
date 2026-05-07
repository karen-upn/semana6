stock = 500
total_vendido = 0

venta = int(input("Unidades vendidas (0 para salir): "))

    # El ciclo continúa mientras no se ingrese el valor centinela 0
while venta != 0:
        # Validar que la venta no sea negativa
        if venta < 0:
            print("Error: cantidad no puede ser negativa.")
        # Validar que exista stock suficiente
        elif venta > stock:
            print(f"Error: stock insuficiente. Quedan {stock} unidades.")
        else:
            # Procesar la venta
            stock -= venta
            total_vendido += venta
            print(f"Venta registrada. Stock restante: {stock}")

        venta = int(input("\nUnidades vendidas (0 para salir): "))

    # Mostrar resultados finales
print("\n== RESUMEN ==")
print(f"Stock restante: {stock}")
print(f"Total vendido: {total_vendido}")

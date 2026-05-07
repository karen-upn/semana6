suma = 0
contador = 0
mayor = 0
menor = float('inf')  # Valor muy grande para iniciar el menor

nota = float(input("Ingrese nota (-1 para terminar): "))

    # El ciclo continúa mientras no se ingrese el valor centinela
while nota != -1:
        # Validar que la nota esté dentro del rango permitido
        if nota < 0 or nota > 20:
            print("Nota inválida. Debe estar entre 0 y 20.")
        else:
            # Solo las notas válidas se suman y se cuentan
            suma += nota
            contador += 1

            # Actualizar mayor y menor
            if nota > mayor:
                mayor = nota
            if nota < menor:
                menor = nota

        nota = float(input("Ingrese nota (-1 para terminar): "))

    # Mostrar resultados
if contador > 0:
        promedio = suma / contador
        print("\n== RESULTADOS ==")
        print(f"Cantidad de notas: {contador}")
        print(f"Nota más alta: {mayor}")
        print(f"Nota más baja: {menor}")
        print(f"Promedio: {promedio:.2f}")
else:
        print("No se ingresaron notas válidas.")
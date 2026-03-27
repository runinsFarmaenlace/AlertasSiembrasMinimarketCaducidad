# 📊 EJEMPLO VISUAL DEL EXCEL GENERADO
# Siembras_Caducar_YYYYMMDD_HHMMSS.xlsx

---

## 🎨 DISEÑO DEL ARCHIVO EXCEL

```
┌────────────────────────────────────────────────────────────────────────────────────────────┐
│ Fila 1: ⚠️ REPORTE DE SIEMBRAS PRÓXIMAS A CADUCAR                                        │
│         [FONDO AZUL #1976D2, TEXTO BLANCO, BOLD, 16pt, CENTRADO, CELDAS FUSIONADAS A-G]  │
├────────────────────────────────────────────────────────────────────────────────────────────┤
│ Fila 2: Fecha del reporte: 15/01/2024 07:00  [Itálica]                                   │
│ Fila 3: Total de registros: 25               [Bold]                                       │
│ Fila 4: [Vacía]                                                                           │
├──────────┬────────────────────┬──────────┬─────────────────────┬─────────────┬────────┬─────────┤
│ ID       │                    │          │                     │   Fecha     │        │  Días   │
│ Farmacia │     Farmacia       │  Código  │    Descripción      │ Caducidad   │ Nivel  │ Rest.   │
│ (string) │                    │          │                     │             │        │         │
│ [FONDO AZUL #2196F3, TEXTO BLANCO, BOLD, CENTRADO, BORDES, FILTROS ACTIVOS]             │
├──────────┼────────────────────┼──────────┼─────────────────────┼─────────────┼────────┼─────────┤
│ 001      │ Farmacia Centro    │ ABC123   │ Shampoo Head&Sho... │ 18/01/2024  │ HOGAR  │   🔴 3  │ <- ROJO
│ 012      │ Farmacia Norte     │ DEF456   │ Jabón Líquido Li... │ 19/01/2024  │ HOGAR  │   🔴 4  │ <- ROJO
│ 023      │ Farmacia Sur       │ GHI789   │ Papel Higiénico ... │ 20/01/2024  │ MINI   │   🔴 5  │ <- ROJO
│ 034      │ Farmacia Este      │ JKL012   │ Galletas Ritz 40... │ 21/01/2024  │ MINI   │   🟡 6  │ <- AMARILLO
│ 045      │ Farmacia Oeste     │ MNO345   │ Leche Entera Ula... │ 22/01/2024  │ MINI   │   🟡 7  │ <- AMARILLO
│... │ ...                │ ...      │ ...                 │ ...         │ ...    │   ...   │
│ 100      │ Farmacia Plaza     │ XYZ999   │ Agua Mineral Tes... │ 22/01/2024  │ MINI   │   🟡 7  │
├──────────┴────────────────────┴──────────┴─────────────────────┴─────────────┴────────┴─────────┤
│ [Fila vacía]                                                                              │
├────────────────────────────────────────────────────────────────────────────────────────────┤
│ Leyenda:  [Bold]                                                                          │
│ 🔴 CRÍTICO      │ ≤ 5 días  [FONDO ROJO #FF4444, TEXTO BLANCO, BOLD]                     │
│ 🟡 ADVERTENCIA  │ 6-7 días  [FONDO AMARILLO #FFEB3B, TEXTO NEGRO, BOLD]                  │
└────────────────────────────────────────────────────────────────────────────────────────────┘

Características adicionales:
• Paneles congelados (el header queda fijo al hacer scroll)
• Filtros automáticos en todas las columnas (flechitas desplegables)
• Ancho de columnas ajustado automáticamente para legibilidad
• Bordes en todas las celdas
• Formato de fecha: dd/mm/yyyy
```

---

## 📏 ANCHO DE COLUMNAS

| Columna | Ancho (caracteres) | Justificación |
|---------|-------------------|---------------|
| ID Farmacia | 15 | IDs como string "001", "012" (preserva ceros) |
| Farmacia | 30 | Nombres completos de farmacias |
| Código | 15 | Códigos alfanuméricos |
| Descripción | 50 | Nombres largos de productos |
| Fecha Caducidad | 18 | Formato dd/mm/yyyy con espacio |
| Nivel | 20 | "MINI MARKET" o "HOGAR" |
| Días Restantes | 18 | Número + " día(s)" |

---

## 🎨 PALETA DE COLORES

| Elemento | Color Hex | RGB | Uso |
|----------|-----------|-----|-----|
| Título | `#1976D2` | RGB(25, 118, 210) | Fondo título principal |
| Header tabla | `#2196F3` | RGB(33, 150, 243) | Fondo encabezados columnas |
| Crítico (≤5 días) | `#FF4444` | RGB(255, 68, 68) | Fondo días restantes ROJO |
| Advertencia (6-7) | `#FFEB3B` | RGB(255, 235, 59) | Fondo días restantes AMARILLO |

---

## 📐 ESTRUCTURA DE CELDAS

### Título (Fila 1):
```
Celdas: A1:G1 (fusionadas)
Valor: "⚠️ REPORTE DE SIEMBRAS PRÓXIMAS A CADUCAR"
Formato:
  - Font: Arial, 16pt, Bold
  - Relleno: Azul sólido #1976D2
  - Texto: Blanco
  - Alineación: Centro horizontal y vertical
  - Alto fila: 30 pixels
```

### Información (Filas 2-3):
```
A2: "Fecha del reporte: DD/MM/YYYY HH:mm" [Itálica]
A3: "Total de registros: X" [Bold]
```

### Encabezados (Fila 5):
```
A5-G5: [Azul #2196F3, Texto blanco, Bold, Centrado, Bordes, Alto 25px]
Valores: ID Farmacia | Farmacia | Código | Descripción | Fecha Caducidad | Nivel | Días Restantes
```

### Datos (Filas 6+):
```
Cada celda:
  - Bordes finos en todos los lados
  - Alineación: izquierda (texto), centro (números/fechas)
  
Columna G (Días Restantes):
  - Bold siempre
  - Si valor ≤ 5: Fondo rojo + texto blanco
  - Si valor 6-7: Fondo amarillo + texto negro
  - Si valor > 7: Sin color especial
```

### Leyenda (Después de datos + 2 filas):
```
Primera fila: "Leyenda:" [Bold]

Segunda fila:
  A: "🔴 CRÍTICO"
  B: "≤ 5 días"
  [Ambas celdas con fondo rojo #FF4444, texto blanco, bold]

Tercera fila:
  A: "🟡 ADVERTENCIA"
  B: "6-7 días"
  [Ambas celdas con fondo amarillo #FFEB3B, texto negro, bold]
```

---

## 🔍 FUNCIONALIDADES INTERACTIVAS

### Filtros automáticos habilitados:

```
Clic en flechita de "Nivel":
☐ (Seleccionar todo)
☑ MINI MARKET
☐ HOGAR

Clic en flechita de "Días Restantes":
☐ (Seleccionar todo)
☑ 3
☑ 4
☑ 5
☐ 6
☐ 7

→ Filtra solo registros críticos (≤5 días)
```

### Paneles congelados:

```
Al hacer scroll vertical:
  → El header (fila 5) se mantiene fijo visible
  → Puedes ver siempre los nombres de las columnas
```

### Ordenamiento:

```
Clic en header "Días Restantes":
  → Ordena de menor a mayor (más críticos primero)
  
Clic en header "Farmacia":
  → Ordena alfabéticamente
```

---

## 📦 TAMAÑO ESTIMADO DEL ARCHIVO

| Registros | Tamaño aprox |
|-----------|--------------|
| 10 registros | ~15 KB |
| 50 registros | ~25 KB |
| 100 registros | ~40 KB |
| 500 registros | ~150 KB |
| 1000 registros | ~280 KB |

**Ventaja**: Incluso con 1000 registros, el archivo es ligero para enviar por correo (límite típico: 10-25 MB).

---

## 🎯 PRÓXIMOS PASOS

1. ✅ Ejecutar la tarea manualmente para probar
2. ✅ Verificar que llegue el correo con Excel adjunto
3. ✅ Abrir Excel y validar formato y colores
4. ✅ Probar filtros y funcionalidades
5. ✅ Dejar programado para ejecución automática
6. ✅ Monitorear durante la primera semana

---

**¿Listo para desplegar?** 🚀 Tienes toda la documentación necesaria.

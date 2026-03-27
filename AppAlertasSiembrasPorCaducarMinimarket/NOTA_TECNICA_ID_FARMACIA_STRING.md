# 📝 NOTA TÉCNICA: ID Farmacia como String

---

## 🎯 CAMBIO IMPLEMENTADO

**Columna modificada:** `Id` → `IdFarmacia`  
**Tipo de dato:** `INT` → `VARCHAR(20)`

---

## ❓ RAZÓN DEL CAMBIO

Algunas farmacias tienen IDs que **empiezan con cero** en la tabla `Oficina`:

| ID Original (BD) | Como INT | Como STRING | ¿Se pierde info? |
|------------------|----------|-------------|------------------|
| `001` | `1` | `"001"` | ❌ INT pierde cero |
| `012` | `12` | `"012"` | ❌ INT pierde cero |
| `100` | `100` | `"100"` | ✅ Ambos iguales |
| `023` | `23` | `"023"` | ❌ INT pierde cero |

### Problema con INT:
```sql
SELECT CAST('001' AS INT) AS IdFarmacia
-- Resultado: 1 (se pierden los ceros)
```

### Solución con VARCHAR:
```sql
SELECT CAST(oficina AS VARCHAR(20)) AS IdFarmacia
-- Resultado: '001' (se preservan los ceros)
```

---

## 🔧 CAMBIOS TÉCNICOS REALIZADOS

### 1. Stored Procedure (sp_ObtenerSiembrasPorCaducar.sql)

**Antes:**
```sql
SELECT DISTINCT 
    si_idSiembra AS Id,  -- INT
    ...
```

**Después:**
```sql
SELECT DISTINCT 
    CAST(o.oficina AS VARCHAR(20)) AS IdFarmacia,  -- VARCHAR preserva ceros
    ...
ORDER BY 
    o.oficina,  -- Ordenar por ID Farmacia
    ...
```

### 2. SiembraNotificationService.cs

**Antes:**
```csharp
worksheet.Cells[currentRow, 1].Value = Convert.ToInt32(row["Id"]);
```

**Después:**
```csharp
worksheet.Cells[currentRow, 1].Value = row["IdFarmacia"].ToString();  // String
```

**Cambio en header:**
```csharp
string[] headers = { "ID Farmacia", "Farmacia", ... };  // Cambió de "ID Siembra"
```

**Ancho de columna ajustado:**
```csharp
worksheet.Column(1).Width = 15;  // Aumentado de 12 a 15 para strings
```

### 3. Excel generado

**Columna A:**
- **Tipo:** Texto (no número)
- **Formato:** Alineación a la izquierda (estándar para strings)
- **Ejemplos:** `"001"`, `"012"`, `"100"`, `"023"`

---

## ✅ VENTAJAS DEL CAMBIO

| Aspecto | Ventaja |
|---------|---------|
| Integridad de datos | ✅ Se preservan ceros iniciales |
| Identificación única | ✅ El ID exacto de la farmacia se muestra completo |
| Compatibilidad | ✅ Excel trata correctamente como texto |
| Búsqueda | ✅ Buscar "001" funciona correctamente |
| Ordenamiento | ✅ Orden alfabético respeta ceros ("001", "012", "100") |

---

## 🧪 PRUEBAS RECOMENDADAS

### Prueba 1: Verificar conversión en SP

```sql
-- Ejecutar SP y revisar columna IdFarmacia
EXEC [abst].[sp_ObtenerSiembrasPorCaducar] @dias_anticipacion = 7

-- Verificar que IDs como '001', '012' se muestran completos
-- Columna IdFarmacia debe ser VARCHAR, no INT
```

### Prueba 2: Validar Excel generado

```
Abrir Excel adjunto y verificar:
1. Columna "ID Farmacia" muestra: 001, 012, 023 (con ceros)
2. No muestra: 1, 12, 23 (sin ceros)
3. Las celdas están formateadas como texto
4. El ordenamiento es correcto: 001, 012, 023, 034, 045, 100
```

### Prueba 3: Filtros en Excel

```
Aplicar filtro en columna "ID Farmacia":
- Buscar "001" → Debe encontrar registros
- Buscar "1" → NO debe encontrar registros (porque es string "001")
```

---

## 📊 COMPARACIÓN: INT vs STRING

### Con INT (❌ INCORRECTO):
```
Excel mostraría:
┌────┬──────────┐
│ ID │ Farmacia │
├────┼──────────┤
│  1 │ Centro   │  <- Cero perdido (era "001")
│ 12 │ Norte    │  <- Cero perdido (era "012")
│ 23 │ Sur      │  <- Cero perdido (era "023")
│100 │ Plaza    │  <- Correcto
└────┴──────────┘
```

### Con STRING (✅ CORRECTO):
```
Excel mostrará:
┌──────────┬──────────┐
│ ID Farm. │ Farmacia │
├──────────┼──────────┤
│ 001      │ Centro   │  <- ✅ Cero preservado
│ 012      │ Norte    │  <- ✅ Cero preservado
│ 023      │ Sur      │  <- ✅ Cero preservado
│ 100      │ Plaza    │  <- ✅ Correcto
└──────────┴──────────┘
```

---

## 🔍 IMPACTO EN OTROS SISTEMAS

⚠️ **Importante:** Si otros sistemas usan el SP, verificar:

```sql
-- Sistemas que podrían estar usando el SP:
SELECT DISTINCT 
    OBJECT_NAME(object_id) AS ObjetoQueLoUsa,
    OBJECT_SCHEMA_NAME(object_id) AS Esquema
FROM sys.sql_expression_dependencies
WHERE referenced_id = OBJECT_ID('[abst].[sp_ObtenerSiembrasPorCaducar]')
```

Si otros sistemas esperan columna `Id` de tipo `INT`, considera:
1. Crear SP nuevo con otro nombre (ej: `sp_ObtenerSiembrasPorCaducar_v2`)
2. O agregar ambas columnas: `Id` (INT) y `IdFarmacia` (VARCHAR)

---

## ✅ VALIDACIÓN

- ✅ Stored Procedure actualizado
- ✅ SiembraNotificationService actualizado
- ✅ Documentación actualizada
- ✅ Compilación exitosa
- ✅ Listo para despliegue

---

**Fecha del cambio:** 2024  
**Motivo:** Preservar ceros iniciales en IDs de farmacia  
**Impacto:** Solo en sistema de alertas (nueva funcionalidad)

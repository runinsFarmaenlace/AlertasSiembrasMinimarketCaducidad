-- =============================================
-- Autor:           Sistema de Alertas Minimarket
-- Fecha Creación:  2024
-- Descripción:     Obtiene las siembras de productos de Minimarket 
--                  que están próximas a caducar según los días 
--                  de anticipación configurados.
--                  Retorna ID de Farmacia como VARCHAR para preservar 
--                  ceros iniciales (ej: "001", "012").
--                  
-- Propósito:       Consultar inventario de siembras con estado activo,
--                  categoría CONSUMO y niveles MINI MARKET/HOGAR
--                  que caduquen en el rango de días especificado.
--
-- Parámetros:      @dias_anticipacion - Días de anticipación para 
--                                       detectar caducidad (default: 7)
--
-- Nomenclatura:    Según POLITICA_OBJETOS_BDD.md Farmaenlace
-- =============================================

CREATE OR ALTER PROCEDURE [abst].[sp_ObtenerSiembrasPorCaducar]
    @dias_anticipacion INT = 7
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Variables internas según políticas (prefijo @v_)
    DECLARE @v_fecha_inicio DATE;
    DECLARE @v_fecha_fin DATE;
    
    -- Calcular rango de fechas
    SET @v_fecha_inicio = CONVERT(DATE, GETDATE());
    SET @v_fecha_fin = DATEADD(DAY, @dias_anticipacion, @v_fecha_inicio);
    
    BEGIN TRY
        -- Consulta principal de siembras próximas a caducar
        SELECT DISTINCT 
            CAST(o.oficina AS VARCHAR(20)) AS IdFarmacia,  -- Convertir a string para preservar ceros iniciales
            o.nombre AS Farmacia,
            si_codigo AS Codigo, 
            si_producto AS Descripcion,
            si_fecha_fin AS FechaCaducidad,
            n.nivel2 AS Nivel,
            -- Calcular días restantes hasta la caducidad
            DATEDIFF(DAY, @v_fecha_inicio, si_fecha_fin) AS DiasRestantes
        FROM 
            abst.tbl_SiembraInventario_det sd WITH(NOLOCK)
            INNER JOIN tbl_articulos a WITH(NOLOCK) 
                ON sd.si_codigo = a.codigo
            INNER JOIN tbl_niveles n WITH(NOLOCK) 
                ON n.cod_nivel_segmento = a.cod_nivel
            INNER JOIN [dbo].[SI_Articulo_Complemento] ac WITH(NOLOCK) 
                ON a.codigo = ac.arc_codigo
            INNER JOIN dbo.SI_Responsable_Articulo r WITH(NOLOCK) 
                ON ac.arc_id_responsable = r.rea_id_responsable
            INNER JOIN Oficina o WITH(NOLOCK) 
                ON si_idSiembra = o.oficina
        WHERE 
            si_estado = 'A' 
            AND r.rea_descripcion = 'CONSUMO'
            AND n.nivel2 IN ('MINI MARKET','HOGAR')
            AND si_fecha_fin BETWEEN @v_fecha_inicio AND @v_fecha_fin
        ORDER BY 
            o.oficina,  -- Ordenar por IdFarmacia
            si_fecha_fin, 
            si_codigo DESC;
            
    END TRY
    BEGIN CATCH
        -- Manejo de errores: retornar información del error
        SELECT 
            ERROR_NUMBER() AS ErrorNumber,
            ERROR_MESSAGE() AS ErrorMessage,
            ERROR_PROCEDURE() AS ErrorProcedure,
            ERROR_LINE() AS ErrorLine;
            
        -- Propagar error para que la aplicación lo capture
        THROW;
    END CATCH
    
END
GO

-- =============================================
-- PERMISOS: Otorgar permisos de ejecución al usuario de la aplicación
-- DESCOMENTAR Y AJUSTAR según el usuario de SQL que usa la aplicación:
-- =============================================
-- GRANT EXECUTE ON [abst].[sp_ObtenerSiembrasPorCaducar] TO [usuario_app_minimarket];
-- GO

-- =============================================
-- PRUEBA DEL STORED PROCEDURE
-- =============================================
-- Prueba con 7 días (default)
-- EXEC [abst].[sp_ObtenerSiembrasPorCaducar];

-- Prueba con 15 días personalizados
-- EXEC [abst].[sp_ObtenerSiembrasPorCaducar] @dias_anticipacion = 15;

-- Prueba con 3 días
-- EXEC [abst].[sp_ObtenerSiembrasPorCaducar] @dias_anticipacion = 3;

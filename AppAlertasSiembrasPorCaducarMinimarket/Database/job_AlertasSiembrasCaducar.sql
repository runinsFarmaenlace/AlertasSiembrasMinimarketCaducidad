-- =============================================
-- SQL SERVER AGENT JOB
-- Nombre: job_abst_AlertasSiembrasCaducar
-- Descripción: Ejecuta diariamente a las 07:00 la aplicación de 
--              notificación de siembras próximas a caducar
-- Nomenclatura: Según POLITICA_OBJETOS_BDD.md Farmaenlace
-- =============================================

USE [msdb]
GO

-- =============================================
-- PASO 1: Eliminar Job existente (si existe)
-- =============================================
IF EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'job_abst_AlertasSiembrasCaducar')
BEGIN
    EXEC msdb.dbo.sp_delete_job @job_name=N'job_abst_AlertasSiembrasCaducar', @delete_unused_schedule=1
    PRINT 'Job existente eliminado.'
END
GO

-- =============================================
-- PASO 2: Crear el Job
-- =============================================
BEGIN TRANSACTION

DECLARE @ReturnCode INT
SELECT @ReturnCode = 0

DECLARE @jobId BINARY(16)

EXEC @ReturnCode = msdb.dbo.sp_add_job 
    @job_name=N'job_abst_AlertasSiembrasCaducar', 
    @enabled=1, 
    @notify_level_eventlog=0, 
    @notify_level_email=2,              -- Notificar por email en caso de fallo
    @notify_level_netsend=0, 
    @notify_level_page=0, 
    @delete_level=0, 
    @description=N'Job para ejecutar aplicación de alertas de siembras próximas a caducar. Ejecuta el ejecutable .NET 8 que consulta SP y envía correos.', 
    @category_name=N'[Uncategorized (Local)]', 
    @owner_login_name=N'sa',            -- AJUSTAR según usuario propietario
    @job_id = @jobId OUTPUT

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- =============================================
-- PASO 3: Crear el Step (Paso del Job)
-- Nomenclatura: pas_<nombre>_01
-- =============================================
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep 
    @job_id=@jobId, 
    @step_name=N'pas_EjecutarAppAlertasSiembras_01', 
    @step_id=1, 
    @cmdexec_success_code=0, 
    @on_success_action=1,               -- Quit with success
    @on_success_step_id=0, 
    @on_fail_action=2,                  -- Quit with failure
    @on_fail_step_id=0, 
    @retry_attempts=2,                  -- 2 reintentos en caso de fallo
    @retry_interval=5,                  -- Esperar 5 minutos entre reintentos
    @os_run_priority=0, 
    @subsystem=N'CmdExec',              -- Ejecutar comando de sistema operativo
    @command=N'cd /d "C:\AppCaducarSiembrasConsumo" && AppAlertasSiembrasPorCaducarMinimarket.exe',  -- Cambia al directorio correcto primero
    @database_name=N'master',
    @output_file_name=N'C:\AppCaducarSiembrasConsumo\Logs\JobOutput.txt',  -- Captura salida del Job
    @flags=2                            -- Append output

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

EXEC @ReturnCode = msdb.dbo.sp_update_job 
    @job_id = @jobId, 
    @start_step_id = 1

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- =============================================
-- PASO 4: Crear Schedule (Programación)
-- Nomenclatura: pro_<nombre>_01
-- Ejecuta todos los días a las 07:00
-- =============================================
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule 
    @job_id=@jobId, 
    @name=N'pro_AlertasSiembrasDiaria_01', 
    @enabled=1, 
    @freq_type=4,                       -- Diario
    @freq_interval=1,                   -- Cada 1 día
    @freq_subday_type=1,                -- A una hora específica
    @freq_subday_interval=0, 
    @freq_relative_interval=0, 
    @freq_recurrence_factor=0, 
    @active_start_date=20240101,        -- AJUSTAR fecha de inicio
    @active_end_date=99991231, 
    @active_start_time=70000,           -- 07:00:00
    @active_end_time=235959

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- =============================================
-- PASO 5: Asignar Job al servidor local
-- =============================================
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver 
    @job_id = @jobId, 
    @server_name = N'(local)'

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

COMMIT TRANSACTION
PRINT '✅ Job creado exitosamente: job_abst_AlertasSiembrasCaducar'
PRINT '   Programado para ejecutar diariamente a las 07:00'
GOTO EndSave

QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
    PRINT '❌ Error al crear el Job. Transacción revertida.'
    
EndSave:
GO

-- =============================================
-- COMANDOS ÚTILES PARA ADMINISTRACIÓN DEL JOB
-- =============================================

-- Ver información del Job creado
-- SELECT * FROM msdb.dbo.sysjobs WHERE name = 'job_abst_AlertasSiembrasCaducar'

-- Ver historial de ejecuciones
-- EXEC msdb.dbo.sp_help_jobhistory @job_name = N'job_abst_AlertasSiembrasCaducar'

-- Ejecutar el Job manualmente (prueba)
-- EXEC msdb.dbo.sp_start_job @job_name = N'job_abst_AlertasSiembrasCaducar'

-- Deshabilitar el Job temporalmente
-- EXEC msdb.dbo.sp_update_job @job_name = N'job_abst_AlertasSiembrasCaducar', @enabled = 0

-- Habilitar el Job
-- EXEC msdb.dbo.sp_update_job @job_name = N'job_abst_AlertasSiembrasCaducar', @enabled = 1

-- Eliminar el Job completamente
-- EXEC msdb.dbo.sp_delete_job @job_name = N'job_abst_AlertasSiembrasCaducar'

-- =============================================
-- SCRIPT PARA RECREAR EL JOB CON CORRECCIONES
-- Ejecutar en SQL Server Management Studio
-- =============================================
-- Correcciones aplicadas:
-- 1. Comando usa 'cd /d' para cambiar al directorio correcto
-- 2. Agregado output_file_name para capturar logs del Job
-- 3. Flags=2 para append (no sobrescribir logs)
-- =============================================

USE [msdb]
GO

-- Eliminar Job existente
IF EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'job_abst_AlertasSiembrasCaducar')
BEGIN
    EXEC msdb.dbo.sp_delete_job @job_name=N'job_abst_AlertasSiembrasCaducar', @delete_unused_schedule=1
    PRINT '✅ Job existente eliminado.'
END
GO

-- Crear el Job con configuración corregida
BEGIN TRANSACTION

DECLARE @ReturnCode INT
SELECT @ReturnCode = 0

DECLARE @jobId BINARY(16)

EXEC @ReturnCode = msdb.dbo.sp_add_job 
    @job_name=N'job_abst_AlertasSiembrasCaducar', 
    @enabled=1, 
    @notify_level_eventlog=0, 
    @notify_level_email=2,
    @notify_level_netsend=0, 
    @notify_level_page=0, 
    @delete_level=0, 
    @description=N'Job para ejecutar aplicación de alertas de siembras próximas a caducar. Ejecuta el ejecutable .NET 8 que consulta SP y envía correos.', 
    @category_name=N'[Uncategorized (Local)]', 
    @owner_login_name=N'sa',
    @job_id = @jobId OUTPUT

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- PASO CORREGIDO con directorio de trabajo y output file
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep 
    @job_id=@jobId, 
    @step_name=N'pas_EjecutarAppAlertasSiembras_01', 
    @step_id=1, 
    @cmdexec_success_code=0, 
    @on_success_action=1,
    @on_success_step_id=0, 
    @on_fail_action=2,
    @on_fail_step_id=0, 
    @retry_attempts=2,
    @retry_interval=5,
    @os_run_priority=0, 
    @subsystem=N'CmdExec',
    @command=N'cd /d "C:\AppCaducarSiembrasConsumo" && AppAlertasSiembrasPorCaducarMinimarket.exe',
    @database_name=N'master',
    @output_file_name=N'C:\AppCaducarSiembrasConsumo\Logs\JobOutput.txt',
    @flags=2

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

EXEC @ReturnCode = msdb.dbo.sp_update_job 
    @job_id = @jobId, 
    @start_step_id = 1

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- Schedule diario a las 07:00
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule 
    @job_id=@jobId, 
    @name=N'pro_AlertasSiembrasDiaria_01', 
    @enabled=1, 
    @freq_type=4,
    @freq_interval=1,
    @freq_subday_type=1,
    @freq_subday_interval=0, 
    @freq_relative_interval=0, 
    @freq_recurrence_factor=0, 
    @active_start_date=20250115,
    @active_end_date=99991231, 
    @active_start_time=70000,
    @active_end_time=235959

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

EXEC @ReturnCode = msdb.dbo.sp_add_jobserver 
    @job_id = @jobId, 
    @server_name = N'(local)'

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

COMMIT TRANSACTION
PRINT '✅ Job recreado exitosamente con correcciones'
PRINT '   - Directorio de trabajo: C:\AppCaducarSiembrasConsumo'
PRINT '   - Output file: C:\AppCaducarSiembrasConsumo\Logs\JobOutput.txt'
GOTO EndSave

QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
    PRINT '❌ Error al crear el Job'
    
EndSave:
GO

-- Probar el Job inmediatamente
PRINT ''
PRINT '🧪 Ejecutando Job de prueba...'
EXEC msdb.dbo.sp_start_job @job_name = N'job_abst_AlertasSiembrasCaducar'
GO

-- Esperar 5 segundos y ver resultado
WAITFOR DELAY '00:00:05'
GO

-- Ver resultado de la ejecución
SELECT TOP 1
    CASE h.run_status
        WHEN 0 THEN '❌ FAILED'
        WHEN 1 THEN '✅ SUCCEEDED'
        WHEN 2 THEN '🔄 RETRY'
        WHEN 3 THEN '🚫 CANCELED'
        WHEN 4 THEN '⏳ IN PROGRESS'
    END AS Status,
    CONVERT(VARCHAR(10), CAST(h.run_date AS VARCHAR), 120) AS RunDate,
    STUFF(STUFF(RIGHT('000000' + CAST(h.run_time AS VARCHAR), 6), 5, 0, ':'), 3, 0, ':') AS RunTime,
    h.run_duration AS Duration_Seconds,
    h.message AS Message
FROM msdb.dbo.sysjobhistory h
INNER JOIN msdb.dbo.sysjobs j ON h.job_id = j.job_id
WHERE j.name = 'job_abst_AlertasSiembrasCaducar'
ORDER BY h.run_date DESC, h.run_time DESC
GO

PRINT ''
PRINT '📋 REVISAR ESTOS ARCHIVOS PARA VER DETALLES:'
PRINT '   1. C:\AppCaducarSiembrasConsumo\Logs\JobOutput.txt (output del Job)'
PRINT '   2. C:\AppCaducarSiembrasConsumo\Logs\Log_YYYYMMDD.txt (log de la app)'

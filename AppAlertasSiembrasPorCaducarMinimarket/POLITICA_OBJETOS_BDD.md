
# DEFINICIÓN DE OBJETOS DE BASE DE DATOS
# FARMAENLACE CIA. LTDA.




Contenido



# DEFINICIÓN DE OBJETOS DE BASE DE DATOS
El presente documento tiene como finalidad la estandarización en la definición de objetos de base de datos, mediante políticas y recomendaciones para la empresa FARMAENLACE CIA. LTDA.
Definición de Objetos.
En la definición de objetos de bases de datos tomar en cuenta las siguientes políticas que rigen para todo el documento.
Políticas Generales.
Los nombres de objetos de base de datos, que contengan la letra “ñ”, será reemplazada por “ni”.
Ejemplo: año = anio.
Los nombres de objetos de base de datos deben ser descriptivos y entendibles, aplicando  las nomenclaturas y políticas, si como resultado el  nombre es grotesco u ofensivo, estos deben ser reemplazados por nombres alternativos a criterio del creador, pero que este dentro del contexto de las normativas.
Todos los objetos de bases de datos deben definirse con nombres en singular, a excepción de los objetos “campos” y “tablas” que pueden estar en singular o plural.
Ejemplo: (nombre de campos)
o emp_cedula.- Refiere en singular, la cédula de un empleado.
o emp_nombres.- Refiere en plural, los nombres de un empleado.
Documentar los objetos de base de datos, al culminarse su creación.
En ningún caso se debe utilizar nombres autogenerados para los objetos de base de datos, por ejemplo: los constraints, índices.
El nombre de los objetos de base de datos no deben contener palabras reservadas o caracteres especiales, a excepción de guion bajo.
Los nombres de los objetos de base de datos deben estar en idioma Español.
Las tablas obligatoriamente deben tener la descripción del propósito de su creación.
Los campos de las tablas obligatoriamente deben tener la descripción del propósito de su creación. Se recomienda contestar las siguientes preguntas:
¿Cuál es el propósito del campo?
¿Cuáles son los valores permitidos?
¿Cuáles son los valores no permitidos?
¿Tiene alguna característica especial?
Definición de Base de Datos.
Para la definición del objeto base de datos se debe tener en cuenta lo siguiente:
Nomenclatura de base de datos.
El nombre de la base de datos debe estar antecedido por el prefijo ITE + guion bajo “_”  e irá unido al nombre de la base de datos.
El nombre de la base de datos se debe definir la primera letra Mayúscula y las resto en minúsculas.
En caso de que el nombre sea de más de una palabra estas irán unidas sin espacios y la primera letra de cada palabra en mayúscula.
Políticas.
El nombre de la base de datos debe reflejar de una forma global y clara el propósito de su creación y utilización.
Los nombres deben contener solo letras, no deben incluir números o signos especiales como ‘%’, ‘&’, ‘\’, ‘?’, ‘[’, tildes y demás.
Los nombres de base de datos deben ser en singular.
Ejemplos:
Definición de Esquemas.
Para la definición del objeto Esquema se debe tener en cuenta lo siguiente:
Nomenclatura de Esquemas.
El Nombre Completo de los esquemas se conforma de la siguiente manera:
Nombre del Esquema.
Nombre del esquema:
El Nombre del Esquema se debe definir en minúsculas.
El nombre debe tener un mínimo de 2 y un máximo de 5 caracteres.
Políticas.
Se creará un esquema por aplicación.
El nombre del esquema debe reflejar de forma global y clara el nombre de la aplicación o módulo.
Los nombres deben contener solo letras, no deben incluir números o signos especiales como ‘%’, ‘&’, ‘\’, ‘?’, ‘[’, tildes y demás, a excepción de guion bajo” _”.
Ejemplos:

Definición de Tablas.
Para la definición del objeto “tablas” en las bases de datos, se debe tener en cuenta lo siguiente:
Nomenclatura de tablas.-
El Nombre Completo de las tablas se conforma de la siguiente manera:
El prefijo tbl + guion bajo.
Prefijo de tipo información + guion bajo.
Nombre de la tabla.
Guion bajo + Sufijo de Cabecera-Detalle.

Prefijo de Tipo Información:
El prefijo de tipo información debe ir en minúsculas.
Las tablas que contengan información histórica, se las denominará tablas históricas y se utilizará el prefijo “his”.
Las tablas que contengan información de parámetros de configuraciones, se las denominará tablas de parametrización y se utilizará el prefijo “par”.
Las tablas que son definidas fijas en la base de datos y contengan información temporal, se utilizará el prefijo “tmp”.
Las tablas que registren información de eventos de sistemas, se las definirá tablas de Log’s y se utilizará el prefijo “log”.
Cuando se trate de una tabla de rompimiento se debe utilizar el prefijo “rel”.
Las tablas que no cumplan con los literales anteriores, no se aplica el “Prefijo de Tipo Información” en la nomenclatura.
Luego del prefijo de tipo de información se debe incluir un guion bajo.

Sufijo de Cabecera-Detalle:
El sufijo de Cabecera, tendrá el valor “cab”, cuando la tabla contenga registros de cabeceras de documentos u otros.
El sufijo de Detalle, tendrá el valor “det”, cuando la tabla contenga información de registros detalles de documentos u otros.
El sufijo de Cabecera-Detalle, no se aplica, en el caso de no cumplir con los literales anteriores de esta sección.
El sufijo de tipo Cabecera-Detalle debe ir la primera letra en mayúscula y las demás en minúsculas.
Antes del sufijo de Cabecera-Detalle se debe incluir un guion bajo.

Casos especiales:
Cuando varias tablas son detalles de una cabecera:
En la nomenclatura de tablas, luego del “Nombre de la Tabla”, incluir un identificador del detalle.
Identificador del detalle, puede ser una o varias palabras unidas; la primera letra de la palabra debe ser mayúscula y las demás en minúsculas.

Cuando la tabla es detalle del detalle:
En la nomenclatura de tablas, luego del “Sufijo de Detalle”, incluir un guion bajo + Identificador del segundo detalle.
Identificador del segundo detalle, puede ser una o varias palabras unidas; la primera letra de la palabra debe ser mayúscula y las demás en minúsculas.

Nombre de la tabla:
El Nombre de la tabla debe tener la primera letra en mayúscula y las demás en minúsculas.
Cuando el nombre de la tabla tenga más de una palabra, estas irán unidas sin espacios y cada palabra tendrá la primera letra en mayúscula.
Políticas.-
La tabla obligatoriamente debe pertenecer a un esquema diferente a “dbo”.
El nombre debe reflejar de una forma general y clara el propósito de su creación y utilización.
Los nombres deben contener solo letras, no deben incluir números o signos especiales.
En tablas de rompimiento, se debe tomar en cuenta que el nombre refleje la unión de las tablas.
En tablas que tengan sufijo de cabecera siempre debe tener relacionada por lo menos una tabla con el sufijo de detalle.
Las tablas detalle deben tener el mismo nombre de las tablas cabeceras a las que corresponden, solo se diferenciarán en el sufijo Cabecera-Detalle.
Ejemplos:


Definición de Campos.
Para la definición del objeto “campos” en las bases de datos se debe tener en cuenta lo siguiente:
Nomenclatura de campos.
El Nombre Completo de los campos se conforma de las siguientes partes:
El prefijo de la tabla + guion bajo.
Nombre del campo.

Prefijo de tabla: este prefijo se conforma mínimo de tres letras, describiendo el nombre de la tabla que representan.
Prefijo de tabla se define en minúsculas.
Luego del prefijo de la tabla se debe incluir un guion bajo.

Nombre del campo:
El Nombre de los campos se deben escribir en minúsculas.
Cuando el nombre del campo tenga más de una palabra estas irán unidas con guion bajo.
Políticas.
Al momento de crear los campos, si existe por lo menos un campo creado con un prefijo de tabla, este se debe respetar y seguir con el mismo prefijo.
Los nombres de los campos deben ser descriptivos de su contenido.
Los nombres pueden ser alfanuméricos, no deben incluir signos especiales.
Los nombres de los campos referenciados conservan sus nombres originales.
Los nombres de los campos deben tener un solo significado o interpretación entre tablas, excepción hecha de las claves.
o Para este segmento presentamos un ejemplo:
El nombre de los campos debe ser descriptivo y con un solo significado e interpretación entre tablas como por ejemplo el impuesto IVA.
Si ponemos el nombre de un campo igual a IVA, este puede tener varios significados como: el porcentaje del IVA, el valor del IVA, el total del IVA o si aplica o no IVA a un documento o artículo.
Para que el campo sea descriptivo de su contenido debemos poner los nombres como se sugiere en los siguientes ejemplos: doc_porcentaje_iva, doc_valor_iva, doc_total_iva y doc_aplica_iva.


Ejemplos:


Definición de Vistas, Procedimientos Almacenados, Funciones, Triggers, Indices y Jobs.
Para la definición de los objetos “vistas”, “procedimientos almacenados”, “funciones”, “triggers”,  “índices” y “jobs” en las bases de datos, se debe tener en cuenta lo siguiente:
Nomenclatura de Objetos.
El nombre Completo de los objetos Vistas, Procedimientos Almacenados, Funciones y Trigger se conforma de las siguientes partes:
El prefijo identificador de objeto + guion bajo.
Nombre de objeto.
Sufijo de objeto.
Los objetos Vistas, procedimientos almacenados, Funciones y Triggers, deben pertenecer a un esquema diferente a dbo.

El nombre Completo de los objetos JOB se conforma de las siguientes partes:
El prefijo identificador de objeto + guion bajo.
Nombre del esquema + guion bajo
Nombre de objeto.

El nombre Completo de los objetos Índices se conforma de las siguientes partes:
El prefijo identificador de objeto + guion bajo.
Nombre de objeto.

Prefijo identificador de objeto:
El prefijo identificador de objeto se debe escribir en minúsculas, y debe identificar el nombre del objeto.
Luego del prefijo identificador de objeto se debe incluir un guion bajo.

A continuación se presenta el listado de prefijos de objetos.


Nombre de objeto:
El Nombre debe tener la primera letra en mayúscula y las demás en minúsculas.
Cuando el nombre tenga más de una palabra, estas irán unidas sin espacios y cada palabra tendrá la primera letra en mayúscula.

Sufijo de objeto: los sufijos se aplican a los siguientes objetos.


Sufijo de tipo de Trigger: o El sufijo se debe escribir en mayúsculas y dependiendo del tipo de trigger se conforma de las siguientes siglas:
i = Insert, u = Update, d = Delete
El sufijo puede conformarse de 1, 2 o 3 siglas dependiendo de las instrucciones del tipo de trigger.
Antes del sufijo de tipo de trigger se debe incluir un guion bajo.
Nomenclatura parámetros, variables y objetos de Jobs.
Nomenclatura de parámetros.-
Los parámetros se utilizan en procedimientos almacenados y funciones, y su nombre completo se conforma de la siguiente manera:
Símbolo “@” (sintaxis del lenguaje).
Nombre de parámetro.
Nomenclatura de variables.-
Las variables se utilizan en procedimientos almacenados, funciones y triggers, y su nombre completo se conforma de la siguiente manera:
El prefijo “@v_” identificación de variable.
Nombre de variable.

Nombre de parámetro:
El nombre del parámetro se debe escribir en minúsculas.
Cuando el nombre tenga más de una palabra, estas irán unidas con guion bajo.

Nombre de variable:
El nombre de la variable se debe escribir en minúsculas.
Cuando el nombre tenga más de una palabra estas irán unidas con guion bajo.
Si el nombre referencia a un campo de la base de datos, poner el mismo nombre del campo antecedido del prefijo “@v_”.
Nomenclatura de objetos de Jobs.-
Los nombres completos de los objetos pasos, programaciones y alertas en Jobs, se conforma de la siguiente manera:
Prefijo objeto de Jobs + guion bajo.
Nombre de objeto de job + guion bajo.
Número de objeto de job.

Prefijo objeto de Job:
El prefijo objeto de Job se debe escribir la primera letra en minúsculas.

Los prefijos objetos de Jobs son los siguientes:


Nombre del Job:
Es el nombre completo del job.

Número de objeto de jobs:
El número de objetos de Jobs comienza en 1, y es incremental dependiendo del número de objetos del mismo tipo.
Logs.-
Al inicio de los objetos vistas, procedimientos almacenados, funciones y triggers, se debe registrar los siguientes logs como comentarios:
Log de Creación:
Autor: persona que creó el objeto.
Fecha de Creación: fecha de creación del objeto.
Descripción: es una descripción del funcionamiento del objeto.
Estado: tiene los siguientes valores.
Estable. - Cuando el objeto entre en producción.
Inestable. - Cuando el objeto está en desarrollo.
Log de Modificación:
Usuario: persona que hace la modificación en el objeto.
Fecha de Modificación: fecha de modificación del objeto.
Descripción: es una descripción breve del cambio que se realizó en el objeto.
Ejemplo de Logs:
# -- ======       LOG DE CREACIÓN        =========
-- Autor: Edgar Moreira Arteaga
-- Fecha Creación: 10-11-2008 (“dd-mm-aaaa”)
-- Descripción: aquí se debe describir por qué se creó el objeto.
-- Estado: Estable
-- =============================================
# -- ======       LOG DE MODIFICACIONES     ======
-- Autor: Antonio Quiña
-- Fecha Modificación: 22-03-2012
-- Descripción: Inicio de logs de modificación en el objeto.
--
-- Autor: Antonio Quiña
-- Fecha Modificación: 23-03-2012
-- Descripción: (ejemplo)se agregó campos adicionales en el objeto.
-- =============================================
Políticas.-
Los nombres deben reflejar de una forma general y clara el propósito de su creación.
Los nombres pueden ser alfanuméricos, no deben incluir signos especiales.
Los objetos Jobs deben tener por lo menos una programación y un paso.

Logs:
Cuando los objetos tengan el Estado =  Inestable, no se debe registrar el log de modificaciones.
Cuando los objetos tengan el Estado =  Estable, se debe registrar el log de modificaciones.
El estado = Inestable se utilizará únicamente en ambiente de pruebas para pasar a producción se debe pasar a estado Estable.
Una vez que el estado pasa al valor de Estable, este no podrá regresar a estado Inestable.
El estado se maneja solo en logs de creación.




Ejemplos.-
Ejemplo1  (nomenclaturas):

Ejemplo 2 (Definiciones):
Ejemplo de modo del Registro de Logs, que funciona para vistas, procedimientos almacenados, funciones y triggers.
Ejemplo de procedimiento almacenado, parámetros y variables.
# SET ANSI_NULLS ON
# GO
# SET QUOTED_IDENTIFIER ON
# GO
# -- ======         LOG DE CREACIÓN       ========
-- Autor: Antonio Quiña
-- Fecha Creación: 01-03-2012 (“dd-mm-aaaa”)
-- Descripción: procedimiento de ejemplo para documentación.
-- Estado: Estable.
-- =============================================
# -- ======       LOG DE MODIFICACIONES     ======
-- Autor: Antonio Quiña
-- Fecha Modificación: 22-03-2012
-- Descripción: Inicio de logs de modificación en el objeto.
--
-- Autor: Antonio Quiña
-- Fecha Modificación: 23-03-2012
-- Descripción: (ejemplo)se agrego campos adicionales en el objeto.
-- =============================================
CREATE PROCEDURE [dbo].[pa_dg_DocumentoDigitalizado]
-- Parámetros del procedimiento almacenado
@numero_documento integer,-- prefijo “@” + nombre del parámetro
# AS
# BEGIN
# SET NOCOUNT ON;
-- Variables procedimiento almacenado
DECLARE @v_ddi_numero integer –- Prefijo “@v_” + Nombre campo.     DECLARE @v_mensaje_numero_documento VARCHAR(50) –- Nomenclatura de variable.

SET @v_ddi_numero = @numero_documento
SET @v_mensaje_numero_documento = ' Documento número: ' + convert
(nvarchar, @p_ddi_numero )

-- Resultados que retorna
SELECT @v_mensaje_numero_documento AS Documentos,  ddi_subtotal
FROM dbo.DG_DocumentoDigitalizado
WHERE ddi_numero = @v_ddi_numero END
Definición de Referencias de Tablas.
Para la definición del objeto “Referencias de tablas” en las bases de datos, se mantiene la nomenclatura generada automáticamente por la utilidad de referencia de tablas en la administración de SQL.
Definición de Links Servers.
Para la definición del objeto “Links Servers” en las bases de datos, se debe tener en cuenta lo siguiente:
Nomenclatura de links servers.-
El nombre completo de links servers se conforma de las siguientes partes:
El prefijo “lnk” identificación de links servers.
Nombre de links servers  debe describir el propósito de su creación.

Nombre de links servers:
El Nombre del link server debe tener la primera letra en mayúscula y las demás en minúsculas.
Políticas. -
Los nombres de Links Servers debe reflejar de una forma general y clara el propósito de su creación.
Los nombres de Links Servers no deben incluir signos especiales.

Ejemplos de Links Servers:
Definición de Sinónimos.
Para la definición del objeto “Sinónimos” en las bases de datos, se debe tener en cuenta lo siguiente:
Nomenclatura de sinónimos.-
El Nombre Completo del sinónimo se conforma de la siguiente manera:
El prefijo “sin” identificación de sinónimo + guion bajo.
Nombre de la tabla original.

Ejemplo de Sinónimo:

Ejemplo General.
En las siguientes tablas se lista los prefijos, sufijos y nomenclaturas de la definición de todos los objetos de base de datos.
Prefijos de objeto: los sufijos se aplican a los siguientes objetos.

Sufijo de objeto:

Nomenclaturas de objetos de base de datos:

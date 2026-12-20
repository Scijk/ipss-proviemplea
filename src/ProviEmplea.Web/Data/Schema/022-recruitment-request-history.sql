-- Historial de estados y notas internas de las solicitudes de intermediación.
-- Reejecutable para instalaciones nuevas y existentes.

DECLARE
    table_count NUMBER;
    index_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO table_count
      FROM ALL_TABLES
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND TABLE_NAME = 'HISTORIAL_SOLICITUD_TALENTO';

    IF table_count = 0 THEN
        EXECUTE IMMEDIATE '
            CREATE TABLE HISTORIAL_SOLICITUD_TALENTO (
                ID_HISTORIAL VARCHAR2(36 CHAR) NOT NULL,
                ID_SOLICITUD VARCHAR2(36 CHAR) NOT NULL,
                ID_ESTADO_ANTERIOR NUMBER(10) NULL,
                ID_ESTADO_NUEVO NUMBER(10) NOT NULL,
                TIPO_EVENTO VARCHAR2(30 CHAR) NOT NULL,
                NOTA_INTERNA CLOB NULL,
                ID_ACTOR VARCHAR2(36 CHAR) NULL,
                FECHA_EVENTO TIMESTAMP(6) NOT NULL,
                CONSTRAINT PK_HIST_SOL_TAL PRIMARY KEY (ID_HISTORIAL),
                CONSTRAINT FK_HST_SOL_REQUEST FOREIGN KEY (ID_SOLICITUD)
                    REFERENCES SOLICITUDES_TALENTO (ID_SOLICITUD) ON DELETE CASCADE,
                CONSTRAINT FK_HST_SOL_PREV FOREIGN KEY (ID_ESTADO_ANTERIOR)
                    REFERENCES ESTADOS_SEGUIMIENTO (ID_ESTADO),
                CONSTRAINT FK_HST_SOL_NEW FOREIGN KEY (ID_ESTADO_NUEVO)
                    REFERENCES ESTADOS_SEGUIMIENTO (ID_ESTADO),
                CONSTRAINT FK_HST_SOL_ACTOR FOREIGN KEY (ID_ACTOR)
                    REFERENCES USUARIOS (ID_USUARIO) ON DELETE SET NULL
            )';
    END IF;

    SELECT COUNT(*)
      INTO index_count
      FROM ALL_INDEXES
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND INDEX_NAME = 'IX_HST_SOL_DATE';

    IF index_count = 0 THEN
        EXECUTE IMMEDIATE
            'CREATE INDEX IX_HST_SOL_DATE ON HISTORIAL_SOLICITUD_TALENTO (ID_SOLICITUD, FECHA_EVENTO)';
    END IF;
END;
/

INSERT INTO HISTORIAL_SOLICITUD_TALENTO (
    ID_HISTORIAL,
    ID_SOLICITUD,
    ID_ESTADO_ANTERIOR,
    ID_ESTADO_NUEVO,
    TIPO_EVENTO,
    NOTA_INTERNA,
    ID_ACTOR,
    FECHA_EVENTO
)
SELECT LOWER(
           SUBSTR(guid_hex, 1, 8) || '-' ||
           SUBSTR(guid_hex, 9, 4) || '-' ||
           SUBSTR(guid_hex, 13, 4) || '-' ||
           SUBSTR(guid_hex, 17, 4) || '-' ||
           SUBSTR(guid_hex, 21, 12)),
       request.ID_SOLICITUD,
       NULL,
       request.ID_ESTADO,
       'Solicitud creada',
       NULL,
       NULL,
       request.FECHA_SOLICITUD
  FROM (
      SELECT request.*,
             RAWTOHEX(SYS_GUID()) AS guid_hex
        FROM SOLICITUDES_TALENTO request
       WHERE NOT EXISTS (
           SELECT 1
             FROM HISTORIAL_SOLICITUD_TALENTO history
            WHERE history.ID_SOLICITUD = request.ID_SOLICITUD
       )
  ) request;

COMMIT;

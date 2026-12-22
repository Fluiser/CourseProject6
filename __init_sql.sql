
--просто справочники
CREATE TABLE MATERIAL_TYPE (
    _id INT PRIMARY KEY,
    name_type NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE VENDOR_CODE (
    _id INT IDENTITY(1,1) PRIMARY KEY,
    VENDOR_NAME NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE QUANTITY_TYPE (
    _id INT PRIMARY KEY,
    name_type NVARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE STATE_TYPE (
    _id INT PRIMARY KEY,
    name_type NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE DUTY_ROSTER_TYPE (
    _id INT PRIMARY KEY,
    name_type NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE TYPE_PRINTOUT_GLOSSARY (
    _bitcode INT PRIMARY KEY,
    name_type NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- и их информация.
INSERT INTO MATERIAL_TYPE (_id, name_type) VALUES
(0, N'Заполнение'),
(1, N'Москитные сетки'),
(2, N'Ограничения'),
(3, N'Основные профили'),
(4, N'Прочее');

INSERT INTO QUANTITY_TYPE (_id, name_type) VALUES
(0, N'М^2'),
(1, N'КГ.'),
(2, N'Компл.'),
(3, N'М^3'),
(4, N'Л.'),
(5, N'М.'),
(6, N'Мл.'),
(7, N'Шт.');

INSERT INTO STATE_TYPE (_id, name_type) VALUES
(0, N'не сделано'),
(1, N'в процессе'),
(2, N'выполнено с нарядом'),
(3, N'сделано, но не выполнено');

INSERT INTO DUTY_ROSTER_TYPE (_id, name_type) VALUES
(0, N'Демонтаж'),
(1, N'Доставка'),
(2, N'Установка'),
(3, N'Погрузка/Разгрузка'),
(4, N'Подъем на этаж'),
(5, N'Другое');

-- 1 << idx, 'тип'
INSERT INTO TYPE_PRINTOUT_GLOSSARY (_bitcode, name_type) VALUES
(2,       N'Армирование'),       
(4,       N'Дек. накладки'),     
(8,       N'Дист. рамки'),       
(16,      N'Заполнение'),        
(32,      N'М-сетка габариты'),  
(64,      N'М-сетка компл.'),    
(128,     N'М-сетка профиль'),   
(256,     N'Отливы'),            
(512,     N'Подоконники'),       
(1024,    N'Профили доп.'),      
(2048,    N'Профили осн.'),      
(4096,    N'Раскладки'),         
(8192,    N'Ручки'),             
(16384,   N'Стекло'),            
(32768,   N'Стеклопакеты'),      
(65536,   N'Стеклопакеты компл.'),
(131072,  N'Сэндвичи'),          
(262144,  N'Уплотнение'),        
(524288,  N'Фурнитура'),         
(1048576, N'Штапики');           
GO

CREATE TABLE Raw_material (
    _id INT IDENTITY(1,1) PRIMARY KEY,
    name_material NVARCHAR(255) NOT NULL,
    VENDOR_CODE_ID INT NULL, 
    quantity FLOAT NOT NULL DEFAULT 0,
    QUANTITY_TYPE_ID INT NOT NULL,
    description NVARCHAR(MAX) NULL,

    CONSTRAINT FK_Raw_material_vendor_code
        FOREIGN KEY (VENDOR_CODE_ID) REFERENCES VENDOR_CODE(_id),
    CONSTRAINT FK_Raw_material_quantity_type
        FOREIGN KEY (QUANTITY_TYPE_ID) REFERENCES QUANTITY_TYPE(_id)
);

CREATE TABLE Product (
    _id INT IDENTITY(1,1) PRIMARY KEY,
    sketch_id NVARCHAR(100) NULL,
    width FLOAT NULL,
    height FLOAT NULL,
    description NVARCHAR(MAX),
    
    STATE_TYPE_ID INT NOT NULL DEFAULT 0,
    DUTY_ROSTER_TYPE_ID INT NULL,

    CONSTRAINT FK_Product_state_type
        FOREIGN KEY (STATE_TYPE_ID) REFERENCES STATE_TYPE(_id),
    CONSTRAINT FK_Product_duty_roster_type
        FOREIGN KEY (DUTY_ROSTER_TYPE_ID) REFERENCES DUTY_ROSTER_TYPE(_id)
);

CREATE TABLE Product_components (
    _id INT IDENTITY(1,1) PRIMARY KEY,
    PRODUCT_ID INT NOT NULL,
    MATERIAL_TYPE_ID INT NOT NULL,
    quantity FLOAT NOT NULL DEFAULT 0,
    QUANTITY_TYPE_ID INT NOT NULL,
    frames FLOAT NOT NULL DEFAULT 0,         -- рамы, створки
    imporst FLOAT NOT NULL DEFAULT 0,        -- импосты, штульпы
    fitting_groove FLOAT NOT NULL DEFAULT 0, -- размер до фурнитуры паза
    arch_exntesion FLOAT NOT NULL DEFAULT 0, -- удлинение арки
    type_printout INT NOT NULL DEFAULT 0,    -- битовая маска (связь с TYPE_PRINTOUT_GLOSSARY побитовая)

    CONSTRAINT FK_Product_components_product
        FOREIGN KEY (PRODUCT_ID) REFERENCES Product(_id) ON DELETE CASCADE,
    CONSTRAINT FK_Product_components_material_type
        FOREIGN KEY (MATERIAL_TYPE_ID) REFERENCES MATERIAL_TYPE(_id),
    CONSTRAINT FK_Product_components_quantity_type
        FOREIGN KEY (QUANTITY_TYPE_ID) REFERENCES QUANTITY_TYPE(_id)
);
GO


CREATE NONCLUSTERED INDEX IX_Raw_material_name
    ON Raw_material (name_material);
GO


CREATE OR ALTER VIEW View_Raw_material AS
SELECT
    rm._id AS id,
    rm.name_material AS name,
    rm.quantity AS quantity,
    qt.name_type AS quantityType,
    rm.description AS description,
    vc.VENDOR_NAME AS vendorCode
FROM Raw_material rm
INNER JOIN QUANTITY_TYPE qt ON rm.QUANTITY_TYPE_ID = qt._id
LEFT JOIN VENDOR_CODE vc ON rm.VENDOR_CODE_ID = vc._id;
GO


CREATE OR ALTER VIEW View_Product AS
SELECT
    p._id AS productId,
    p.sketch_id AS sketchId,
    p.width AS width,
    p.height AS height,
	p.description as description,
    st.name_type AS status,
    drt.name_type AS dutyRoster,
    pc._id AS componentId,
    mt.name_type AS materialType,
    pc.quantity AS componentQuantity,
    qt.name_type AS componentQuantityType,
    pc.frames AS frames,
    pc.imporst AS imporst,
    pc.fitting_groove AS fittingGroove,
    pc.arch_exntesion AS archExtension,
    tp.typePrintoutNames AS typePrintout
FROM Product p
INNER JOIN STATE_TYPE st ON p.STATE_TYPE_ID = st._id
LEFT JOIN DUTY_ROSTER_TYPE drt ON p.DUTY_ROSTER_TYPE_ID = drt._id
LEFT JOIN Product_components pc ON p._id = pc.PRODUCT_ID
LEFT JOIN MATERIAL_TYPE mt ON pc.MATERIAL_TYPE_ID = mt._id
LEFT JOIN QUANTITY_TYPE qt ON pc.QUANTITY_TYPE_ID = qt._id
OUTER APPLY (
    SELECT STRING_AGG(g.name_type, N', ') AS typePrintoutNames
    FROM TYPE_PRINTOUT_GLOSSARY g
    WHERE (pc.type_printout & g._bitcode) <> 0
) tp;
GO
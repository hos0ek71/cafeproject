INSERT INTO Category (CategoryID, CategoryName) VALUES (1, 'COFFEE');
INSERT INTO Category (CategoryID, CategoryName) VALUES (2, 'BEVERAGES');
INSERT INTO Category (CategoryID, CategoryName) VALUES (3, 'TEA');
INSERT INTO Category (CategoryID, CategoryName) VALUES (4, 'BAKERY');

-- 메뉴 데이터 삽입 커피 
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (1, '아메리카노', 3000, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (2, '블랙커피', 3500, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (3, '카페라떼', 4500, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (4,'달달라떼', 5000, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (5, '바닐라라떼', 5000, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (6, '헤이즐넛라떼', 5000, 1, 100);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (7, '카라멜 마끼아또', 5000, 1, 100);

-- 메뉴 데이터 삽입 - 음료
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (8, '초코라떼', 5000, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (9, '딸기라떼', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (10, '요거트치노', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (11, '딸기요거트치노', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (12, '초코치노', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (13, '자몽치노', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (14, '청포도치노', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (15, '자몽에이드', 5500, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (16, '레몬에이드', 5000, 2, 50);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (17, '청포도에이드', 5000, 2, 50);

-- 메뉴 데이터 삽입 - 티
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (18, '밀크티', 4000, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (19, '복숭아 아이스티', 3500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (20, '레몬 아이스티', 3500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (21, '자몽차', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (22, '레몬차', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (23, '생강차', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (24, '캐모마일티', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (25, '허브스카이', 4000, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (26, '페퍼민트티', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (27, '크림 밀크티', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (28, '얼그레이티', 4500, 3, 30);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (29, '피치자두 우롱티', 5500, 3, 30);

-- 메뉴 데이터 삽입 - 빵
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (30, '허니브레드', 5500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (31, '크로크무슈', 4500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (32, '크로플', 5500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (33, '잉글리쉬 머핀 샌드위치', 4000, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (34, '티라미수', 5500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (35, '치즈케이크', 5500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (36, '깔루아 마카아토케익', 5800, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (37, '초코케이크', 5000, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (38, '카라멜도넛', 3500, 4, 20);
INSERT INTO MenuItem (MenuItemID, MenuName, Price, CategoryID, Stock) VALUES (39, '벨지안 초코도넛', 3500, 4, 20);
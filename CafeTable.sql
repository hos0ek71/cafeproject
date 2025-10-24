-- 1. 고객 테이블
CREATE TABLE Customer (
    Phone VARCHAR2(15) PRIMARY KEY,
    CustomerName VARCHAR2(100) NOT NULL,
    Email VARCHAR2(50),
    StampCount NUMBER DEFAULT 1 NOT NULL CHECK (StampCount >= 0)
);

-- 2. 메뉴 카테고리 테이블
CREATE TABLE Category (
    CategoryID NUMBER PRIMARY KEY, 
    CategoryName VARCHAR2(50) NOT NULL
);

-- 3. 메뉴 테이블
CREATE TABLE MenuItem (
    MenuItemID NUMBER PRIMARY KEY, 
    MenuName VARCHAR2(50) NOT NULL,
    Price NUMBER(10, 2) NOT NULL,
    CategoryID NUMBER NOT NULL,
    Stock NUMBER NOT NULL CHECK (Stock >= 0),
    FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID)
);

-- 4. 주문 테이블
CREATE TABLE Orders (
    OrderID NUMBER PRIMARY KEY,
    OrderDate DATE NOT NULL, 
    PayMethod VARCHAR2(10) NOT NULL CHECK (PayMethod IN ('CARD', 'CASH')),
    CustomerPhone VARCHAR2(15),
    OrderStatus VARCHAR2(20) DEFAULT 'Pending',
    FOREIGN KEY (CustomerPhone) REFERENCES Customer(Phone)
);

-- 5. 주문 상세 테이블
CREATE TABLE OrderDetails (
    OrderDetailID NUMBER PRIMARY KEY,
    OrderID NUMBER NOT NULL, 
    MenuItemID NUMBER NOT NULL,
    Quantity NUMBER NOT NULL, 
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (MenuItemID) REFERENCES MenuItem(MenuItemID)
);

-- 시퀀스 생성
CREATE SEQUENCE ORDER_SEQ
START WITH 1
INCREMENT BY 1
NOCACHE;

CREATE SEQUENCE ORDERDETAILS_SEQ
START WITH 1
INCREMENT BY 1
NOCACHE;
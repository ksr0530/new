-- ==========================================================
-- 무인 택배함 관리 시스템 DB 초기화 및 생성 스크립트
-- 관리자 계정: admin / admin1234, 보조 관리자: MGR001 / 9999
-- ==========================================================

-- 1. 기존 테이블 및 시퀀스 삭제
DROP TABLE SystemLogs CASCADE CONSTRAINTS PURGE
/
DROP TABLE Parcels CASCADE CONSTRAINTS PURGE
/
DROP TABLE Lockers CASCADE CONSTRAINTS PURGE
/
DROP TABLE Branches CASCADE CONSTRAINTS PURGE
/
DROP TABLE Users CASCADE CONSTRAINTS PURGE
/

DROP SEQUENCE seq_branch_id
/
DROP SEQUENCE seq_locker_id
/
DROP SEQUENCE seq_parcel_id
/
DROP SEQUENCE seq_log_id
/

-- 2. 시퀀스 생성
CREATE SEQUENCE seq_branch_id START WITH 6 INCREMENT BY 1 NOCACHE
/
CREATE SEQUENCE seq_locker_id START WITH 600 INCREMENT BY 1 NOCACHE
/
CREATE SEQUENCE seq_parcel_id START WITH 6 INCREMENT BY 1 NOCACHE
/
CREATE SEQUENCE seq_log_id    START WITH 6 INCREMENT BY 1 NOCACHE
/

-- 3. 테이블 생성
CREATE TABLE Users (
    user_id     VARCHAR2(20) PRIMARY KEY,
    name        VARCHAR2(50) NOT NULL,
    phone       VARCHAR2(20) NOT NULL,
    password    VARCHAR2(100) NOT NULL,
    role        VARCHAR2(20) DEFAULT 'USER',
    status      VARCHAR2(20) DEFAULT 'ACTIVE',
    CONSTRAINT chk_user_role CHECK (role IN ('USER', 'ADMIN', 'COURIER')),
    CONSTRAINT chk_user_status CHECK (status IN ('ACTIVE', 'INACTIVE', 'BANNED'))
)
/

CREATE TABLE Branches (
    branch_id   NUMBER PRIMARY KEY,
    branch_name VARCHAR2(100) NOT NULL,
    address     VARCHAR2(200),
    contact     VARCHAR2(20)
)
/

CREATE TABLE Lockers (
    locker_id     NUMBER PRIMARY KEY,
    branch_id     NUMBER,
    locker_size   VARCHAR2(10),
    location_desc VARCHAR2(100),
    status        VARCHAR2(20) DEFAULT 'EMPTY',
    CONSTRAINT fk_locker_branch FOREIGN KEY (branch_id) REFERENCES Branches(branch_id) ON DELETE SET NULL,
    CONSTRAINT chk_locker_status CHECK (status IN ('EMPTY', 'RESERVED', 'OCCUPIED', 'BROKEN'))
)
/

CREATE TABLE Parcels (
    parcel_id    NUMBER PRIMARY KEY,
    user_id      VARCHAR2(20),
    locker_id    NUMBER,
    auth_code    VARCHAR2(10),
    stored_at    DATE DEFAULT SYSDATE,
    expired_at   DATE,
    retrieved_at DATE,
    status       VARCHAR2(20) DEFAULT 'RESERVED',
    CONSTRAINT fk_parcel_user FOREIGN KEY (user_id) REFERENCES Users(user_id) ON DELETE SET NULL,
    CONSTRAINT fk_parcel_locker FOREIGN KEY (locker_id) REFERENCES Lockers(locker_id) ON DELETE SET NULL,
    CONSTRAINT chk_parcel_status CHECK (status IN ('RESERVED', 'STORED', 'RETRIEVED', 'EXPIRED'))
)
/

CREATE TABLE SystemLogs (
    log_id      NUMBER PRIMARY KEY,
    user_id     VARCHAR2(20),
    locker_id   NUMBER,
    type        VARCHAR2(30),
    description VARCHAR2(200),
    created_at  DATE DEFAULT SYSDATE,
    CONSTRAINT fk_log_user FOREIGN KEY (user_id) REFERENCES Users(user_id) ON DELETE SET NULL,
    CONSTRAINT fk_log_locker FOREIGN KEY (locker_id) REFERENCES Lockers(locker_id) ON DELETE SET NULL
)
/

-- 4. 초기 샘플 데이터 입력
-- 1) Users
INSERT INTO Users VALUES ('admin', '총괄관리자', '010-0000-0000', 'admin1234', 'ADMIN', 'ACTIVE')
/
INSERT INTO Users VALUES ('MGR001', '현장관리자', '010-9999-8888', '9999', 'ADMIN', 'ACTIVE')
/
INSERT INTO Users VALUES ('courier01', '김기사', '010-1111-2222', 'courier123', 'COURIER', 'ACTIVE')
/
INSERT INTO Users VALUES ('user01', '홍길동', '010-2222-3333', 'pass01', 'USER', 'ACTIVE')
/
INSERT INTO Users VALUES ('user02', '이순신', '010-4444-5555', 'pass02', 'USER', 'ACTIVE')
/
INSERT INTO Users VALUES ('user03', '강감찬', '010-6666-7777', 'pass03', 'USER', 'ACTIVE')
/

-- 2) Branches
INSERT INTO Branches VALUES (1, '부천대 본관점', '경기도 부천시 신흥로 56', '032-610-0114')
/
INSERT INTO Branches VALUES (2, '한길체육관점', '경기도 부천시 신흥로 56 한길관', '032-610-0115')
/
INSERT INTO Branches VALUES (3, '부천역 환승센터점', '경기도 부천시 부천로 1', '032-650-1234')
/
INSERT INTO Branches VALUES (4, '송내역 북부광장점', '경기도 부천시 송내대로 43', '032-660-5678')
/
INSERT INTO Branches VALUES (5, '신중동역점', '경기도 부천시 길주로 300', '032-320-9999')
/

-- 3) Lockers 기본 5개 (샘플 Parcels/Logs 참조용)
INSERT INTO Lockers VALUES (101, 1, 'M', '본관 1층 무인택배 부스', 'EMPTY')
/
INSERT INTO Lockers VALUES (102, 1, 'L', '본관 1층 무인택배 부스', 'OCCUPIED')
/
INSERT INTO Lockers VALUES (103, 1, 'S', '본관 1층 무인택배 부스', 'OCCUPIED')
/
INSERT INTO Lockers VALUES (104, 2, 'M', '체육관 입구 경비실 옆', 'BROKEN')
/
INSERT INTO Lockers VALUES (105, 3, 'L', '지하 1층 2번 출구', 'EMPTY')
/

-- 지점별 잔여함 자동 생성 (1번:20개, 2번:18개, 3번:16개, 4번:15개, 5번:14개)
BEGIN
    -- 1번 지점(부천대 본관점): 101호(EMPTY) + 19개 추가 = 잔여 20개
    FOR i IN 106..124 LOOP
        INSERT INTO Lockers VALUES (i, 1, CASE MOD(i, 3) WHEN 0 THEN 'S' WHEN 1 THEN 'M' ELSE 'L' END, '본관 1층 무인택배 부스', 'EMPTY');
    END LOOP;

    -- 2번 지점(한길체육관점): 18개 추가 = 잔여 18개
    FOR i IN 201..218 LOOP
        INSERT INTO Lockers VALUES (i, 2, CASE MOD(i, 3) WHEN 0 THEN 'S' WHEN 1 THEN 'M' ELSE 'L' END, '체육관 입구 경비실 옆', 'EMPTY');
    END LOOP;

    -- 3번 지점(부천역 환승센터점): 105호(EMPTY) + 15개 추가 = 잔여 16개
    FOR i IN 301..315 LOOP
        INSERT INTO Lockers VALUES (i, 3, CASE MOD(i, 3) WHEN 0 THEN 'S' WHEN 1 THEN 'M' ELSE 'L' END, '지하 1층 2번 출구', 'EMPTY');
    END LOOP;

    -- 4번 지점(송내역 북부광장점): 15개 추가 = 잔여 15개
    FOR i IN 401..415 LOOP
        INSERT INTO Lockers VALUES (i, 4, CASE MOD(i, 3) WHEN 0 THEN 'S' WHEN 1 THEN 'M' ELSE 'L' END, '북부광장 1번 출구', 'EMPTY');
    END LOOP;

    -- 5번 지점(신중동역점): 14개 추가 = 잔여 14개
    FOR i IN 501..514 LOOP
        INSERT INTO Lockers VALUES (i, 5, CASE MOD(i, 3) WHEN 0 THEN 'S' WHEN 1 THEN 'M' ELSE 'L' END, '신중동역 3번 출구', 'EMPTY');
    END LOOP;
END;
/

-- 4) Parcels
INSERT INTO Parcels VALUES (1, 'user01', 101, '111111', TO_DATE('2026-11-08 09:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-11 09:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-08 18:30:00', 'YYYY-MM-DD HH24:MI:SS'), 'RETRIEVED')
/
INSERT INTO Parcels VALUES (2, 'user02', 102, '748291', TO_DATE('2026-11-09 10:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-12 10:00:00', 'YYYY-MM-DD HH24:MI:SS'), NULL, 'STORED')
/
INSERT INTO Parcels VALUES (3, 'user03', 103, '123456', TO_DATE('2026-11-09 11:30:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-12 11:30:00', 'YYYY-MM-DD HH24:MI:SS'), NULL, 'STORED')
/
INSERT INTO Parcels VALUES (4, 'user01', 101, '333444', TO_DATE('2026-11-05 14:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-08 14:00:00', 'YYYY-MM-DD HH24:MI:SS'), NULL, 'EXPIRED')
/
INSERT INTO Parcels VALUES (5, 'user02', 105, '777888', TO_DATE('2026-11-09 15:00:00', 'YYYY-MM-DD HH24:MI:SS'), TO_DATE('2026-11-12 15:00:00', 'YYYY-MM-DD HH24:MI:SS'), NULL, 'RESERVED')
/

-- 5) SystemLogs (2번을 오류 로그로 변경 완료)
INSERT INTO SystemLogs VALUES (1, 'courier01', 101, '보관', '택배 보관 완료 (101호)', TO_DATE('2026-11-08 09:00:00', 'YYYY-MM-DD HH24:MI:SS'))
/
INSERT INTO SystemLogs VALUES (2, 'user01', 101, '오류', '보관함 잠금장치 통신 오류 감지', TO_DATE('2026-11-08 18:30:00', 'YYYY-MM-DD HH24:MI:SS'))
/
INSERT INTO SystemLogs VALUES (3, 'courier01', 102, '보관', '택배 보관 완료 (102호)', TO_DATE('2026-11-09 10:00:00', 'YYYY-MM-DD HH24:MI:SS'))
/
INSERT INTO SystemLogs VALUES (4, 'admin', NULL, '로그인', '관리자 대시보드 로그인', TO_DATE('2026-11-09 12:00:00', 'YYYY-MM-DD HH24:MI:SS'))
/
INSERT INTO SystemLogs VALUES (5, 'user01', 104, '오류', '보관함 문 열림 센서 오류 감지', TO_DATE('2026-11-09 14:00:00', 'YYYY-MM-DD HH24:MI:SS'))
/

COMMIT
/
--bai 2
-- Chạy với quyền sys
CREATE USER ltm_dns_prj IDENTIFIED BY 123;

-- Give session
GRANT
    CREATE SESSION
TO ltm_dns_prj;

-- Create table
GRANT
    CREATE TABLE
TO ltm_dns_prj;

GRANT connect, resource TO ltm_dns_prj;

ALTER USER ltm_dns_prj
    QUOTA 100M ON users

--Chuyển sang user LTM_DNS_PRJ

-- 1. Tạo bảng "User"
CREATE TABLE "User" (
    tendangnhap     VARCHAR2(100),
    matkhau         VARCHAR2(100),
    iduser          VARCHAR2(10) NOT NULL,
    email           VARCHAR2(200),
    ngaytaotaikhoan DATE,
    CONSTRAINT pk_user PRIMARY KEY ( iduser )
);

-- 2. Tạo bảng VPN (Tham chiếu đến "User")
CREATE TABLE vpn (
    id_vpn        NUMBER NOT NULL,
    iduser        VARCHAR2(10),
    profilename   VARCHAR2(80),
    serveraddress VARCHAR2(100),
    protocoltype  VARCHAR2(100),
    username      VARCHAR2(1000),
    password      VARCHAR2(1000),
    port          NUMBER,
    dnsserver     VARCHAR2(100),
    autoconnect   NUMBER(5), -- Ánh xạ từ smallint
    setdefault    NUMBER(2),
    CONSTRAINT pk_vpn PRIMARY KEY ( id_vpn ),
    CONSTRAINT fk_vpn_chucnangv_user FOREIGN KEY ( iduser )
        REFERENCES "User" ( iduser )
);

-- 3. Tạo bảng DiaChi (Tham chiếu đến "User")
CREATE TABLE diachi (
    iddiachi VARCHAR2(20) NOT NULL,
    iduser   VARCHAR2(10),
    tenmien  VARCHAR2(1000),
    thoigian TIMESTAMP,
    CONSTRAINT pk_diachi PRIMARY KEY ( iddiachi ),
    CONSTRAINT fk_diachi_chucnangh_user FOREIGN KEY ( iduser )
        REFERENCES "User" ( iduser )
);

ALTER TABLE vpn ADD (
    setdefault NUMBER(2)
) ADD (
    thoigian TIMESTAMP
);

-- 4. Tạo bảng ThongTin (Tham chiếu đến DiaChi)
CREATE TABLE thongtin (
    id_tti          VARCHAR2(20) NOT NULL,
    iddiachi        VARCHAR2(20),
    thongtinhienthi NCLOB,
    CONSTRAINT pk_thongtin PRIMARY KEY ( id_tti ),
    CONSTRAINT fk_thongtin_hienthith_diachi FOREIGN KEY ( iddiachi )
        REFERENCES diachi ( iddiachi )
);
CREATE TABLE basicinformation (
    id_bi           VARCHAR2(20) NOT NULL,
    id_tti          VARCHAR2(20) NOT NULL,
    domain_name     NVARCHAR2(2000),
    totalarecord    INT,
    totalaaaarecord INT,
    totalmxrecord   INT,
    totalnsrecord   INT,
    totaltxtrecord  INT,
    CONSTRAINT pk_basicinformation PRIMARY KEY ( id_bi ),
    CONSTRAINT fk_basicinformation1 FOREIGN KEY ( id_tti )
        REFERENCES thongtin ( id_tti )
)

CREATE TABLE a_aaaarecord (
    id_a_aaaarecord VARCHAR2(20) NOT NULL,
    id_tti          VARCHAR2(20) NOT NULL,
    addressfamily   NUMBER(1),       -- 0 = IPv4, 1 = IPv6
    ip              VARCHAR2(200),
    country         NVARCHAR2(100),
    city            NVARCHAR2(100),
    lat             VARCHAR2(100),
    lon             VARCHAR2(100),
    CONSTRAINT pk_a_aaaarecord PRIMARY KEY ( id_a_aaaarecord ),
    CONSTRAINT fk_a_aaaarecord1 FOREIGN KEY ( id_tti )
        REFERENCES thongtin ( id_tti )
);

CREATE TABLE mx_ns_txt_record (
    id_record   VARCHAR2(20),
    id_tti      VARCHAR2(20) NOT NULL,
    recordtype  VARCHAR2(100),
    recordvalue NVARCHAR2(2000),
    CONSTRAINT chk_record_type
        CHECK ( recordtype IN ( 'MX', 'TXT', 'NS' ) ),
    CONSTRAINT pk_mxnstxt_record PRIMARY KEY ( id_record ),
    CONSTRAINT fk_mxnstxt_record1 FOREIGN KEY ( id_tti )
        REFERENCES thongtin ( id_tti )
)

CREATE TABLE additionalinfo (
    id_additionalinfo VARCHAR2(20),
    id_tti            VARCHAR2(20) NOT NULL,
    infotype          VARCHAR2(20),
    infovalue         NCLOB,
    CONSTRAINT ck_infotype_additionnalinfo
        CHECK ( infotype IN ( 'Framework', 'Firewall', 'WhoIs' ) ),
    CONSTRAINT pk_additionalinfo PRIMARY KEY ( id_additionalinfo ),
    CONSTRAINT fk_additionalinfo FOREIGN KEY ( id_tti )
        REFERENCES thongtin ( id_tti )
)

CREATE TABLE subdomain (
    id_subdomain VARCHAR2(20),
    id_tti       VARCHAR2(20) NOT NULL,
    hostdomain   VARCHAR2(2000),
    ip           VARCHAR2(100),
    asn          VARCHAR2(1000),
    asnname      VARCHAR2(1000),
    revip        VARCHAR2(200),
    CONSTRAINT pk_subdomain PRIMARY KEY ( id_subdomain ),
    CONSTRAINT fk_subdomain FOREIGN KEY ( id_tti )
        REFERENCES thongtin ( id_tti )
)


-- User 1
INSERT INTO "User" (
    tendangnhap,
    matkhau,
    iduser,
    email,
    ngaytaotaikhoan
) VALUES ( 'nguyenvana',
           'password123',
           'U001',
           'nguyenvana@example.com',
           TO_DATE('2025-01-10', 'YYYY-MM-DD') );

-- User 2
INSERT INTO "User" (
    tendangnhap,
    matkhau,
    iduser,
    email,
    ngaytaotaikhoan
) VALUES ( 'tranb',
           'mypass!@#',
           'U002',
           'tranb@gmail.com',
           TO_DATE('2025-03-15', 'YYYY-MM-DD') );

-- User 3
INSERT INTO "User" (
    tendangnhap,
    matkhau,
    iduser,
    email,
    ngaytaotaikhoan
) VALUES ( 'lethic',
           'securepass',
           'U003',
           'lethic@yahoo.com',
           TO_DATE('2025-05-20', 'YYYY-MM-DD') );

-- User 4
INSERT INTO "User" (
    tendangnhap,
    matkhau,
    iduser,
    email,
    ngaytaotaikhoan
) VALUES ( 'phamvan.d',
           'admin123',
           'U004',
           'd.pham@outlook.com',
           TO_DATE('2025-10-01', 'YYYY-MM-DD') );

-- User 5 (Sử dụng ngày hiện tại)
INSERT INTO "User" (
    tendangnhap,
    matkhau,
    iduser,
    email,
    ngaytaotaikhoan
) VALUES ( 'admin',
           'root',
           'U005',
           'admin@internal.local',
           sysdate );

-- chay cai nay de ma hoa hash tat ca du lieu nhap vao. Luu y chỉ chạy 1 lần
CREATE OR REPLACE PROCEDURE sp_hashalluserpasswords IS
    v_count NUMBER := 0;
BEGIN
    UPDATE "User"
    SET
        matkhau = utl_raw.cast_to_varchar2(utl_encode.base64_encode(dbms_crypto.hash(
            src => utl_raw.cast_to_raw(matkhau), -- Chuyển mật khẩu (VARCHAR2) sang RAW
            typ => dbms_crypto.hash_sh256      -- Thuật toán SHA-256
        )))
    WHERE --IDUSER <> 'U6' AND
    -- Điều kiện an toàn: Chỉ hash những mật khẩu chưa được hash
    -- (Giả định rằng mật khẩu đã hash sẽ có độ dài 64 ký tự)
        length(matkhau) < 64; 
    
    -- Lấy số dòng vừa được cập nhật
    v_count := SQL%rowcount;
    COMMIT;
    dbms_output.put_line('Đã hash và cập nhật thành công '
                         || v_count
                         || ' mật khẩu.');
EXCEPTION
    WHEN OTHERS THEN
        dbms_output.put_line('Lỗi khi hash mật khẩu: ' || sqlerrm);
        ROLLBACK;
END;
/

EXEC sp_HashAllUserPasswords;

-- Bật output để xem thông báo
SET SERVEROUTPUT ON;


/*-- Cập nhật User 1
UPDATE "User"
SET
    matkhau = 'password123'
WHERE
    iduser = 'U001';

-- Cập nhật User 2
UPDATE "User"
SET
    matkhau = 'mypass!@#'
WHERE
    iduser = 'U002';

-- Cập nhật User 3
UPDATE "User"
SET
    matkhau = 'securepass'
WHERE
    iduser = 'U003';

-- Cập nhật User 4
UPDATE "User"
SET
    matkhau = 'admin123'
WHERE
    iduser = 'U004';

-- Cập nhật User 5
UPDATE "User"
SET
    matkhau = 'root',
    email = 'admin@gmail.com'
WHERE
    iduser = 'U005';

COMMIT;

-- 1. Các bảng con cấp thấp nhất (tham chiếu đến thongtin)
DELETE FROM subdomain;
DELETE FROM additionalinfo;
DELETE FROM mx_ns_txt_record;
DELETE FROM a_aaaarecord;
DELETE FROM basicinformation;

-- 2. Bảng thongtin (tham chiếu đến diachi)
DELETE FROM thongtin;

-- 3. Bảng diachi (tham chiếu đến User)
DELETE FROM diachi;

-- 4. Bảng vpn (tham chiếu đến User)
DELETE FROM vpn;

DELETE FROM "User" */
CREATE DATABASE QL_NhanVien;
GO
USE QL_NhanVien;
GO

CREATE TABLE Department (
    DeptId INT  PRIMARY KEY,
    DeptName NVARCHAR(100) NOT NULL
);
CREATE TABLE Employee (
    EmpId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(50),
    Salary DECIMAL(10,2),
    DeptId INT,
    FOREIGN KEY (DeptId) REFERENCES Department(DeptId)
);
INSERT INTO Department (DeptId, DeptName)
VALUES
(1, N'Kế toán'),
(2, N'Nhân sự'),
(3, N'Công nghệ thông tin'),
(4, N'Kinh doanh');

INSERT INTO Employee (FullName, Salary, DeptId)
VALUES
( N'Le Phi Long', 18000000, 1),
( N'Le Van Anh', 9500000, 2),
( N'Lê Thi Thu', 12000000, 3),
( N'Le Minh Khoi', 10000000, 4);



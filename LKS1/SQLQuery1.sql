CREATE TABLE Msmenu
(
MenuID Int PRIMARY KEY IDENTITY (1,1),
Name nVARCHAR (50),
Price Int,
Photo nVARCHAR(100)
)

CREATE TABLE Msmember
(
MemberID Int PRIMARY KEY IDENTITY (1,1),
Name nVARCHAR (50),
Email nVARCHAR (50),
Handphone nVARCHAR (13),
JoinDate DATE
)

CREATE TABLE Msemployee
(
EmployeeID Int PRIMARY KEY IDENTITY (1,1),
Name nVARCHAR (100),
Email nVARCHAR (50),
Password nVARCHAR (50),
Handphone nVARCHAR (13),
Position nVARCHAR (50)
)

CREATE TABLE Headorder
(
OrderID Int PRIMARY KEY IDENTITY (1,1),
EmployeeID Int,
MemberID Int,
Date DATE,
Payment nVARCHAR (50),
bank nVARCHAR (50),

FOREIGN KEY (EmployeeID) REFERENCES MsEmployee,
FOREIGN KEY (MemberID) REFERENCES Msmember
)

CREATE TABLE Detailorder
(
DetailID Int PRIMARY KEY IDENTITY (1,1),
OrderID Int,
MenuID Int,
Qty Int,
Price Int,
Status VARCHAR (10)

FOREIGN KEY (OrderID) REFERENCES Headorder,
FOREIGN KEY (MenuID) REFERENCES MsMenu
)



INSERT INTO Msemployee
VALUES('Cashier Davin', 'Cook@gmail.com', '123', '0812676361', 'Chef')

SELECT* FROM Msemployee

SELECT* FROM Msemployee WHERE Position = 'Chef' AND EmployeeID = 2

SELECT* FROM Msemployee WHERE Email = 'Chef@gmail.com'
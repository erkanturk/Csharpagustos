create database OkulDb
go
use OkulDb
go

create table Ogretmen(
Id int primary key identity(1,1),
Ad varchar(50),
Soyad varchar(50),
Yas int,
Brans varchar(50)
)
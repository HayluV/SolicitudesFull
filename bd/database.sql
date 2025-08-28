create database AdminSolicitudes;
use AdminSolicitudes;

create table Usuario(
	id int primary key identity(1,1) not null,
	username VARCHAR(500) unique not null,
	password varchar(500) not null,
	date_add datetime not null,
	date_update datetime not null,
	status bit,
);
create table Solicitud(
	id int primary key identity(1,1) not null,
	idUser int foreign key references usuario(id),
	detalle text not null,
	date_add datetime not null,
	date_update datetime not null,
	modifico bit,
	status bit
)
create table Historial(
	id int primary key identity(1,1) not null,
	idSolicitud int foreign key references solicitud(id),
	motivo text not null,
	idUserDelete int foreign key references usuario(id),
	date_add datetime not null,
	status bit
)

drop database if exists serviceAdmin;
create database serviceAdmin;
use serviceAdmin;

create table cliente (
codCliente int primary key,
nombre varchar(90),
direccion varchar(50),
tel varchar(15),
email varchar(50)
) Engine=InnoDB;

create table service(
codService int primary key,
codCliente int,
fecha date,
nomProducto varchar(50),
modelo varchar(50),
descrip varchar(100),
descripFalla varchar(100),
revisado bool,
repuesto varchar(80),
costoRepuesto int,
reparado bool,
entregado bool,
constraint fk_cliente foreign key (codCliente) references cliente(codCliente)
) Engine=InnoDB;

create table presupuesto(
codPresupuesto int primary key,
codService int,
costo int,
manoDeObra int,
gananciaTotal int,
aceptado bool,
constraint fk_service foreign key (codService) references service(codService)
) Engine=InnoDB;

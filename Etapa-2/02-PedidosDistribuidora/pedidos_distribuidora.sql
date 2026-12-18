-- Objetivo: criar uma estrutura que permita cadastramento de fornecedores, produtos e pedidos
-- Requisitos: Permitir que um pedido contenha diversos produtos, impedir que o mesmo produto seja registrado mais de uma vez no mesmo pedido

use estudos_mysql;

create table fornecedores (
	id int auto_increment primary key,
    nome varchar(70) not null, 
    contato varchar(15) not null unique
);

create table produtos (
	id int auto_increment primary key,
    nome varchar(70) not null, 
    descricao varchar(100),
    preco_unitario decimal(10,2) not null check (preco_unitario >= 0),
    estoque int not null default 0 check (estoque >= 0)
);

create table pedidos (
	id int auto_increment primary key,
	fornecedores_id int not null,
    data_pedido date not null,
    situacao boolean not null default true,
    foreign key (fornecedores_id) references fornecedores(id) on delete restrict on update cascade -- chave estrangeira e ações referenciais para preservar o estado original dos registros associados a esse fornecedor
);

create table itens_pedido (
	id int auto_increment primary key,
    pedidos_id int not null,
    produtos_id int not null,
    preco_atual decimal(10,2) not null check (preco_atual >= 0),
    quantidade int not null check (quantidade > 0),
    foreign key (pedidos_id) references pedidos(id),
    foreign key (produtos_id) references produtos(id),
    unique (pedidos_id, produtos_id)
);

-- inserção de registros nas quatro tables
insert into fornecedores (nome, contato) 
values
	('Empresa A', '1199999999'),
    ('Empresa B', '1999999999'),
    ('Empresa C', '1119999999');

insert into produtos (nome, descricao, preco_unitario, estoque) 
values 
	('Produto A', '', 29.99, 5),
    ('Produto B', 'Produto de tal funcionalidade', 99.99, 2),
    ('Produto C', '', 10, 0);
    
insert into pedidos (fornecedores_id, data_pedido, situacao)
values 
	(1, '2026-12-01', default),
    (2, '2025-11-23', false),
    (1, '2022-01-28', true);
    
insert into itens_pedido (pedidos_id, produtos_id, preco_atual, quantidade)
values
	(2, 1, 33, 2),
    (2, 2, 111, 1),
    (1, 3, 10, 3);
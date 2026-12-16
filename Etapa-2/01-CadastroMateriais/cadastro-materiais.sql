-- objetivo: construir uma tabela que permita cadastramento de materiais de construção
-- os materiais devem ter id, nome, descrição, preço unitário, estoque, data_cadastro, situação
-- regras: todo material precisa de um nome, preço e estoque não podem ser negativos

-- criação da tabela de materiais
create table materiais (
	id int auto_increment primary key,
    nome varchar(70) not null,
    descricao varchar(100),
    preco_unitario decimal(10,2) not null check(preco_unitario >= 0),
    estoque int not null default 0 check(estoque >= 0),
    data_cadastro date not null,
    situacao boolean not null default true
);

-- no código acima, é criado as colunas e posteriormente as constraints (regras)

-- adicionando 5 registros à tabela
insert into materiais(nome, descricao, preco_unitario, estoque, data_cadastro, situacao) 
values
('Tijolo', '', 30, 10000, '2026-12-16', false),
('Areia', '', 90, 100, '2026-12-18', false),
('Cimento', '', 120, 0, '2026-01-19', true),
('Brita', '', 80, 20, '2026-12-20', true),
('Madeira', '', 99.99, 12, '2026-11-04', false);

-- consultando todas os registros da table de materiais
select * from materiais;
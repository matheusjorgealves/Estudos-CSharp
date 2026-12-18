-- Objetivo: Criar tabelas que permitam o cadastramento de equipamentos e o histórico de manutenções dos equipamentos
-- Requisitos: Deve ser possível distinguir equipamentos disponíveis para uso, eqipamentos em manutenção e equipamentos desativados

use estudos_mysql; -- utilizando esse database

create table equipamentos (
	id int auto_increment primary key,
    nome varchar(70) not null,
    descricao varchar(100),
    data_aquisicao date not null,
    situacao enum ('disponivel', 'manutencao', 'desativado') not null
);

create table manutencoes_realizadas (
	id int auto_increment primary key,
    equipamentos_id int not null,
    data_servico date not null,
    descricao varchar(100) not null,
    custo decimal(10,2) not null check (custo >= 0),
    foreign key (equipamentos_id) references equipamentos(id) on delete restrict on update cascade
);

-- inserções no banco de dados
insert into equipamentos (nome, descricao, data_aquisicao, situacao)
values
	('Equipamento 1', '', '2021-06-12', 'desativado'),
	('Equipamento 2', '', '2011-01-30', 'disponivel'),
    ('Equipamento 3', 'Equipamento para realizar x tarefa', '2026-03-31', 'manutencao');
    
insert into manutencoes_realizadas (equipamentos_id, data_servico, descricao, custo)
values 
	(1, '2023-09-09', 'Serviço de manutenção no equipamento x', 349.56),
    (1, '2024-02-13', 'Serviço de correção de manutenção no equipamento x', 40.00),
    (3, '2026-05-07', 'Serviço de manutenção para restaurar o equipamento x', 780);
    
-- consulta ao registro de id 1
select * from manutencoes_realizadas where equipamentos_id = 1;

-- atualização no registro das manutenções realizadas
update manutencoes_realizadas
set 
	equipamentos_id = 1,
	data_servico = '2023-09-09',
    descricao = 'Serviço de manutenção no equipamento x',
    custo = 350
where id = 1;

-- atualização no registro dos equipamentos
update equipamentos
set
	nome = 'Equipamento A', 
    data_aquisicao = '2021-06-12',
    situacao = 'disponivel'
where id = 1;
    
-- exclusão de equipamento
delete from equipamentos where id = 2;

/*exclusão que seria inválida por conta da ação de referência restrict
delete from equipamentos where id = 3; */

-- consulta final ao equipamento e a table das manutenções
select equipamentos.id, equipamentos.nome, equipamentos.descricao, equipamentos.data_aquisicao, equipamentos.situacao, 
	manutencoes_realizadas.id, manutencoes_realizadas.equipamentos_id, manutencoes_realizadas.data_servico, 
    manutencoes_realizadas.descricao, manutencoes_realizadas.custo
    from equipamentos 
    inner join manutencoes_realizadas
    on equipamentos.id = manutencoes_realizadas.equipamentos_id;
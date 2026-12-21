-- Objetivo: Criar e inserir dados nas tabelas da construtora e da obra, consultar quanto foi gasto em cada obra e organizar os registros do maior para o menor

use estudos_mysql;

DROP TABLE IF EXISTS despesas_obras;
DROP TABLE IF EXISTS obras;
DROP TABLE IF EXISTS construtoras;

-- criação das tabelas
create table construtoras (
	id int auto_increment primary key, 
    nome varchar(100) not null,
    cnpj varchar(30) not null,
    contato varchar(30) not null
);

create table obras (
	id int auto_increment primary key,
    construtora_id int not null,
    nome varchar(100) not null,
    cep varchar(10) not null,
    valor_base decimal(10,2) not null,
    status enum ('planejamento', 'andamento', 'entregue'),
    foreign key (construtora_id) references construtoras(id) on delete cascade on update cascade
);

create table despesas_obras (
	id int auto_increment primary key,
    obra_id int not null,
    descricao varchar(100) not null,
    valor_despesa decimal(10,2) not null,
    foreign key (obra_id) references obras(id)
);

-- inserção dos registros - os dados são fake e foram gerados por uma IA
insert into construtoras (nome, cnpj, contato)
values 
	('Construtora Horizonte', '12.345.678/0001-90', '(11) 98765-4321'),
    ('Engenharia & Arte', '23.456.789/0001-01', '(21) 97654-3210'),
    ('Vértice Incorporadora', '34.567.890/0001-12', '(31) 96543-2109'),
    ('Aliança Construções', '45.678.901/0001-23', '(41) 95432-1098'),
    ('Solidez Engenharia', '56.789.012/0001-34', '(51) 94321-0987'),
	('Pilar Urbano', '67.890.123/0001-45', '(61) 93210-9876')
;

insert into obras (construtora_id, nome, cep, valor_base, status)
values
	(1, 'Residencial Parque das Flores', '01310-100', 2500000.00, 'entregue'),
    (1, 'Edifício Comercial Alpha', '04538-132', 4800000.50, 'andamento'),
    (2, 'Condomínio Vista Mar', '22041-001', 3200000.00, 'andamento'),
    (3, 'Centro Empresarial Savassi', '30140-071', 5150000.75, 'planejamento'),
    (4, 'Residencial Araucária', '80420-090', 1800000.00, 'entregue'),
    (5, 'Complexo Logístico Sul', '90010-150', 6400000.00, 'andamento'),
    (6, 'Torre Brasília', '70040-010', 3950000.25, 'planejamento'),
	(2, 'Shopping Botafogo', '22250-040', 8900000.00, 'entregue')
;

insert into despesas_obras (obra_id, descricao, valor_despesa)
values
    (1, 'Compra de cimento e argamassa - Lote 01', 45000.00),
    (2, 'Acabamento elétrico e fiação interna', 32500.50),
    (1, 'Pintura externa e impermeabilização', 28900.00),
    (2, 'Escavação e fundação profunda', 180000.00),
    (2, 'Aço estrutural e vigas metálicas', 245000.75),
    (1, 'Aluguel de guindaste - Mês 01', 35000.00),
    (1, 'Terraplanagem e nivelamento do terreno', 62000.00),
    (3, 'Blocos estruturais e tijolos cerâmicos', 54300.00),
    (2, 'Instalação hidráulica e tubulações', 41200.80),
    (4, 'Estudo topográfico e sondagem de solo', 15000.00),
    (4, 'Aprovação de projeto arquitetônico e taxas', 22500.00),
    (3, 'Pisos porcelanatos e revestimentos', 68000.00),
    (5, 'Esquadrias de alumínio e vidros temperados', 85400.25),
    (6, 'Concretagem de piso industrial de alta resistência', 310000.00),
    (6, 'Estrutura pré-moldada de galpão', 420000.00),
    (6, 'Sistema de combate a incêndio e sprinklers', 95000.50),
    (2, 'Licenciamento ambiental e laudos técnicos', 18500.00),
    (1, 'Instalação de escadas rolantes e elevadores', 450000.00),
    (3, 'Sistema central de ar-condicionado', 380000.00),
    (5, 'Paisagismo e pavimentação do estacionamento', 112000.00)
;

-- consulta principal
select obras.id, obras.nome, obras.cep, obras.valor_base, obras.status, sum(despesas_obras.valor_despesa) as total_gasto
from obras inner join despesas_obras
	on obras.id = despesas_obras.obra_id
group by obras.id
order by total_gasto desc;

-- consulta adicional
-- Objetivo: mostrar as construtoras que mais constroem obras e ordena-las por ordem de valor gasto na obra
select construtoras.id, construtoras.nome, construtoras.cnpj, construtoras.contato, count(distinct obras.id) as quantidade_obras, sum(despesas_obras.valor_despesa) as total_gasto
from construtoras inner join obras
	on construtoras.id = obras.construtora_id
    inner join despesas_obras
    on obras.id = despesas_obras.obra_id
group by construtoras.id
order by total_gasto desc;
-- Objetivo: Realizar consultas em um banco já existente, com fornecedores e pedidos cadastrados

use estudos_mysql;

-- consulta aos fornecedores e aos pedidos realizados com associações deles
select fornecedores.nome as nome_fornecedor, pedidos.id as id_pedido, pedidos.data_pedido, pedidos.descricao, pedidos.valor_total, 
	pedidos.status from fornecedores 
	inner join pedidos 
		ON fornecedores.id = pedidos.fornecedor_id;
    
-- consulta todos os fornecedores, quando não houver pedido, essa informação deve ficar evidente no resultado
select fornecedores.nome as nome_fornecedor, pedidos.id as id_pedido,
    case 
		when pedidos.id is null then 'Sem pedidos'
        else 'Possui pedidos'
	end as situacao_pedidos
	from fornecedores
	left join pedidos
		on fornecedores.id = pedidos.fornecedor_id;

-- consulta os pedidos realizados por um fornecedor específico, organizado do mais recente para o mais antigo
select fornecedores.nome as nome_fornecedor, pedidos.id as id_pedido, pedidos.data_pedido, pedidos.descricao, pedidos.valor_total,
	pedidos.status from fornecedores 
    inner join pedidos
		on fornecedores.id = pedidos.fornecedor_id
	where fornecedores.id = 1
    order by pedidos.data_pedido desc;
    
-- consulta pedidos realizados dento de um período específico, exibindo o nome do fornecedor e os dados do pedido, ordenados pela data
select fornecedores.nome as nome_fornecedor, pedidos.id as id_pedido, pedidos.data_pedido, pedidos.descricao, pedidos.valor_total,
	pedidos.status from fornecedores
    inner join pedidos
		on fornecedores.id = pedidos.fornecedor_id
        where pedidos.data_pedido >= '2026-06-01' and pedidos.data_pedido <= '2026-07-20'
        order by pedidos.data_pedido desc;
        
-- consulta fornecedores que não possuam vínculo com nenhum pedido
select * from fornecedores
	left join pedidos
		on fornecedores.id = pedidos.fornecedor_id
	where pedidos.id is null; 
    
-- consulta os pedidos cujo valor é superior a uma faixa específica, mostrando também o nome do fornecedor responsável
select fornecedores.nome as nome_fornecedor, pedidos.id as id_pedido, pedidos.data_pedido, pedidos.descricao, pedidos.valor_total,
	pedidos.status from fornecedores
    inner join pedidos
		on fornecedores.id = pedidos.fornecedor_id
	where pedidos.valor_total > 1000
    order by pedidos.valor_total desc;
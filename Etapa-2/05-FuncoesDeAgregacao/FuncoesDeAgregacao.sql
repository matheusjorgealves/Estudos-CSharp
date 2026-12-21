-- Objetivo: Realizar consultas que envolvam funções de agregação

use estudos_mysql;

-- consulta cada fornecedor e o valor total das compras realizadas com ele, os fornecedores devem aparecer uma única vez
select fornecedores.id, fornecedores.nome, fornecedores.cnpj, fornecedores.categoria, fornecedores.telefone, sum(pedidos.valor_total)
from fornecedores inner join pedidos
	on fornecedores.id = pedidos.fornecedor_id
group by fornecedores.id; -- agrupa os registros pelo id dos fornecedores

-- consulta que apresente cada fornecedor, a quantidade de pedidos relizados e o valor médio dos pedidos
select fornecedores.id, fornecedores.nome, fornecedores.cnpj, fornecedores.categoria, fornecedores.telefone, count(pedidos.fornecedor_id), avg(pedidos.valor_total)
from fornecedores left join pedidos
	on fornecedores.id = pedidos.fornecedor_id
group by fornecedores.id;

-- consulta o maior e o menor valor de pedido de cada fornecedor
select fornecedores.id, fornecedores.nome, min(pedidos.valor_total) as valor_minimo, max(pedidos.valor_total) as valor_maximo
from fornecedores left join pedidos
	on fornecedores.id = pedidos.fornecedor_id
group by fornecedores.id;

-- consulta o id, nome e a quantidade de pedidos de cada fornecedor com pelo menos três pedidos realizados
select fornecedores.id, fornecedores.nome, count(pedidos.fornecedor_id) as quantidade_pedidos
from fornecedores inner join pedidos 
	on fornecedores.id = pedidos.fornecedor_id
group by fornecedores.id
having quantidade_pedidos >= 3; -- valida valores dos agrupamentos, funciona como o where

-- consulta o total de compras realizadas e o valor total, dentro de um período específico, agrupado por fornecedor
select fornecedores.id, fornecedores.nome, fornecedores.cnpj, fornecedores.categoria, fornecedores.telefone, count(pedidos.fornecedor_id), sum(pedidos.valor_total)
from fornecedores inner join pedidos
	on fornecedores.id = pedidos.fornecedor_id
where pedidos.data_pedido >= '2020-01-01' and pedidos.data_pedido <= '2026-12-31'
group by fornecedores.id;

-- consulta que mostre os status existentes em pedidos, sem repetir um mesmo status
select distinct status from pedidos; -- distinct elimina as duplicatas

-- consulta o total de compras e o valor total por fornecedor, exibindo apenas os fornecedores que ultrapassem um limite específico
select fornecedores.id, fornecedores.nome, fornecedores.cnpj, fornecedores.categoria, fornecedores.telefone, count(pedidos.fornecedor_id) as total_de_compras, sum(pedidos.valor_total) as valor_total
from fornecedores inner join pedidos
	on fornecedores.id = pedidos.fornecedor_id
group by fornecedores.id
having valor_total > 4000; 
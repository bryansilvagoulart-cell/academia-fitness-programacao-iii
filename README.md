# Sistema de Gerenciamento de Academia Fitness

Trabalho desenvolvido para a disciplina de Programação III.

## Aluno

Bryan Goulart Silva  
RA: 02320205  
UNIVAP - 2026

## Tecnologias utilizadas

- C#
- .NET MAUI
- MySQL
- MongoDB
- SQLite
- QuestPDF
- LiveCharts2
- Newtonsoft.Json

## Funcionalidades

- Login de usuário
- Dashboard
- Cadastro, edição, exclusão e pesquisa de alunos
- Upload de foto do aluno
- Exportação de alunos em JSON
- Importação de alunos via JSON
- Exportação de logs em XML
- Geração de relatório PDF
- Gráfico de alunos por faixa etária
- Logs de auditoria no MongoDB
- Configurações locais no SQLite

## Banco de dados

O banco principal utiliza MySQL.  
Importar o arquivo `academia_fitness.sql` no MySQL Workbench antes de executar o sistema.

O MongoDB é utilizado para logs no banco:

`academia_fitness_logs`

Collection:

`logs`

O SQLite é criado automaticamente pelo sistema para configurações locais.

## Observação

A senha do MySQL deve ser ajustada no arquivo `ConexaoMySql.cs` conforme o ambiente da máquina onde o projeto será executado.
CREATE TABLE funcionarios (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(30)    ,
  funcao VARCHAR(20)    ,
  cpf VARCHAR(14)    ,
  telefone VARCHAR(14)    ,
  rua VARCHAR(30)    ,
  numero INTEGER    ,
  salario DECIMAL    ,
  matricula INTEGER    ,
  setor VARCHAR(20)      ,
PRIMARY KEY(codigo));





CREATE TABLE servicos (
  codigo INTEGER  NOT NULL   IDENTITY ,
  status_2 VARCHAR(10)    ,
  tipo VARCHAR(25)      ,
PRIMARY KEY(codigo));





CREATE TABLE tipo_equipamento (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(20)      ,
PRIMARY KEY(codigo));





CREATE TABLE clientes (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(30)    ,
  cpf VARCHAR(14)    ,
  telefone VARCHAR(14)    ,
  rua VARCHAR(30)    ,
  numero INTEGER    ,
  data_cadastro DATE    ,
  data_nascimento DATE    ,
  email VARCHAR(20)      ,
PRIMARY KEY(codigo));





CREATE TABLE equipamentos (
  codigo INTEGER  NOT NULL   IDENTITY ,
  tipo_equipamento_codigo INTEGER  NOT NULL  ,
  status_2 VARCHAR(20)      ,
PRIMARY KEY(codigo, tipo_equipamento_codigo)  ,
  FOREIGN KEY(tipo_equipamento_codigo)
    REFERENCES tipo_equipamento(codigo));



CREATE INDEX equipamentos_FKIndex1 ON equipamentos (tipo_equipamento_codigo);



CREATE INDEX IFK_Rel_08 ON equipamentos (tipo_equipamento_codigo);



CREATE TABLE chamados (
  codigo INTEGER  NOT NULL   IDENTITY ,
  equipamentos_codigo INTEGER  NOT NULL  ,
  funcionarios_codigo INTEGER  NOT NULL  ,
  equipamentos_tipo_equipamento_codigo INTEGER  NOT NULL  ,
  servicos_codigo INTEGER  NOT NULL  ,
  descricao VARCHAR(200)    ,
  data_abertura DATE    ,
  hora_abertura TIME    ,
  data_fechamento DATE    ,
  hora_fechamento TIME      ,
PRIMARY KEY(codigo, equipamentos_codigo, funcionarios_codigo, equipamentos_tipo_equipamento_codigo, servicos_codigo)      ,
  FOREIGN KEY(equipamentos_codigo, equipamentos_tipo_equipamento_codigo)
    REFERENCES equipamentos(codigo, tipo_equipamento_codigo),
  FOREIGN KEY(funcionarios_codigo)
    REFERENCES funcionarios(codigo),
  FOREIGN KEY(servicos_codigo)
    REFERENCES servicos(codigo));



CREATE INDEX chamados_FKIndex1 ON chamados (equipamentos_codigo, equipamentos_tipo_equipamento_codigo);

CREATE INDEX chamados_FKIndex2 ON chamados (funcionarios_codigo);

CREATE INDEX chamados_FKIndex3 ON chamados (servicos_codigo);



CREATE INDEX IFK_Rel_06 ON chamados (equipamentos_codigo, equipamentos_tipo_equipamento_codigo);

CREATE INDEX IFK_Rel_07 ON chamados (funcionarios_codigo);

CREATE INDEX IFK_Rel_09 ON chamados (servicos_codigo);



CREATE TABLE reservas (
  codigo INTEGER  NOT NULL   IDENTITY ,
  servicos_codigo INTEGER  NOT NULL  ,
  equipamentos_tipo_equipamento_codigo INTEGER  NOT NULL  ,
  equipamentos_codigo INTEGER  NOT NULL  ,
  funcionarios_codigo INTEGER  NOT NULL  ,
  clientes_codigo INTEGER  NOT NULL  ,
  data_2 DATE    ,
  hora_inicio TIME    ,
  hora_fim TIME      ,
PRIMARY KEY(codigo, servicos_codigo, equipamentos_tipo_equipamento_codigo, equipamentos_codigo, funcionarios_codigo, clientes_codigo)        ,
  FOREIGN KEY(servicos_codigo)
    REFERENCES servicos(codigo),
  FOREIGN KEY(equipamentos_codigo, equipamentos_tipo_equipamento_codigo)
    REFERENCES equipamentos(codigo, tipo_equipamento_codigo),
  FOREIGN KEY(funcionarios_codigo)
    REFERENCES funcionarios(codigo),
  FOREIGN KEY(clientes_codigo)
    REFERENCES clientes(codigo));



CREATE INDEX reservas_FKIndex1 ON reservas (servicos_codigo);

CREATE INDEX reservas_FKIndex2 ON reservas (equipamentos_codigo, equipamentos_tipo_equipamento_codigo);

CREATE INDEX reservas_FKIndex3 ON reservas (funcionarios_codigo);

CREATE INDEX reservas_FKIndex4 ON reservas (clientes_codigo);



CREATE INDEX IFK_Rel_02 ON reservas (servicos_codigo);

CREATE INDEX IFK_Rel_10 ON reservas (equipamentos_codigo, equipamentos_tipo_equipamento_codigo);

CREATE INDEX IFK_Rel_11 ON reservas (funcionarios_codigo);

CREATE INDEX IFK_Rel_12 ON reservas (clientes_codigo);





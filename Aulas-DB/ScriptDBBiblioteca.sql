CREATE TABLE clientes (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(40)    ,
  email VARCHAR(40)    ,
  CPF VARCHAR(12)    ,
  rua VARCHAR(40)    ,
  cep INTEGER(8)    ,
  bairro VARCHAR(30)      ,
PRIMARY KEY(codigo));





CREATE TABLE editoras (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(30)      ,
PRIMARY KEY(codigo));





CREATE TABLE autores (
  codigo INTEGER  NOT NULL   IDENTITY ,
  email VARCHAR(30)    ,
  nome VARCHAR(30)      ,
PRIMARY KEY(codigo));





CREATE TABLE categorias (
  codigo INTEGER  NOT NULL   IDENTITY ,
  nome VARCHAR(20)      ,
PRIMARY KEY(codigo));





CREATE TABLE livros (
  ISBN INTEGER  NOT NULL   IDENTITY ,
  autores_codigo INTEGER  NOT NULL  ,
  categorias_codigo INTEGER  NOT NULL  ,
  editoras_codigo INTEGER  NOT NULL  ,
  edicao VARCHAR(10)    ,
  custo INTEGER(7,2)    ,
  titulo VARCHAR(30)      ,
PRIMARY KEY(ISBN, autores_codigo, categorias_codigo)      ,
  FOREIGN KEY(editoras_codigo)
    REFERENCES editoras(codigo),
  FOREIGN KEY(autores_codigo)
    REFERENCES autores(codigo),
  FOREIGN KEY(categorias_codigo)
    REFERENCES categorias(codigo));



CREATE INDEX livros_FKIndex2 ON livros (editoras_codigo);

CREATE INDEX livros_FKIndex3 ON livros (autores_codigo);

CREATE INDEX livros_FKIndex3 ON livros (categorias_codigo);



CREATE INDEX IFK_Rel_02 ON livros (editoras_codigo);

CREATE INDEX IFK_Rel_03 ON livros (autores_codigo);

CREATE INDEX IFK_Rel_07 ON livros (categorias_codigo);



CREATE TABLE emprestimos (
  codigo INTEGER  NOT NULL   IDENTITY ,
  livros_autores_codigo INTEGER  NOT NULL  ,
  livros_ISBN INTEGER  NOT NULL  ,
  clientes_codigo INTEGER  NOT NULL  ,
  dataEmprestimo DATE  NOT NULL  ,
  dataDevolucao INTEGER  NOT NULL    ,
PRIMARY KEY(codigo)    ,
  FOREIGN KEY(clientes_codigo)
    REFERENCES clientes(codigo),
  FOREIGN KEY(livros_ISBN, livros_autores_codigo, livros_categorias_codigo)
    REFERENCES livros(ISBN, autores_codigo, categorias_codigo));



CREATE INDEX emprestimos_FKIndex1 ON emprestimos (clientes_codigo);

CREATE INDEX emprestimos_FKIndex2 ON emprestimos (livros_ISBN, livros_autores_codigo);



CREATE INDEX IFK_Rel_05 ON emprestimos (clientes_codigo);

CREATE INDEX IFK_Rel_06 ON emprestimos (livros_ISBN, livros_autores_codigo, livros_categorias_codigo);





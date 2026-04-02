CREATE TABLE clientes (
  codigo INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  nome VARCHAR(40)  NULL  ,
  email VARCHAR(40)  NULL  ,
  CPF VARCHAR(12)  NULL  ,
  rua VARCHAR(40)  NULL  ,
  cep INTEGER(8) UNSIGNED  NULL  ,
  bairro VARCHAR(30)  NULL    ,
PRIMARY KEY(codigo));



CREATE TABLE editoras (
  codigo INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  nome VARCHAR(30)  NULL    ,
PRIMARY KEY(codigo));



CREATE TABLE autores (
  codigo INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  email VARCHAR(30)  NULL  ,
  nome VARCHAR(30)  NULL    ,
PRIMARY KEY(codigo));



CREATE TABLE categorias (
  codigo INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  nome VARCHAR(20)  NULL    ,
PRIMARY KEY(codigo));



CREATE TABLE livros (
  ISBN INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  autores_codigo INTEGER UNSIGNED  NOT NULL  ,
  categorias_codigo INTEGER UNSIGNED  NOT NULL  ,
  editoras_codigo INTEGER UNSIGNED  NOT NULL  ,
  edicao VARCHAR(10)  NULL  ,
  custo INTEGER(7,2) UNSIGNED  NULL  ,
  titulo VARCHAR(30)  NULL    ,
PRIMARY KEY(ISBN, autores_codigo, categorias_codigo)  ,
INDEX livros_FKIndex2(editoras_codigo)  ,
INDEX livros_FKIndex3(autores_codigo)  ,
INDEX livros_FKIndex3(categorias_codigo),
  FOREIGN KEY(editoras_codigo)
    REFERENCES editoras(codigo)
      ON DELETE NO ACTION
      ON UPDATE NO ACTION,
  FOREIGN KEY(autores_codigo)
    REFERENCES autores(codigo)
      ON DELETE NO ACTION
      ON UPDATE NO ACTION,
  FOREIGN KEY(categorias_codigo)
    REFERENCES categorias(codigo)
      ON DELETE NO ACTION
      ON UPDATE NO ACTION);



CREATE TABLE emprestimos (
  codigo INTEGER UNSIGNED  NOT NULL   AUTO_INCREMENT,
  livros_autores_codigo INTEGER UNSIGNED  NOT NULL  ,
  livros_ISBN INTEGER UNSIGNED  NOT NULL  ,
  clientes_codigo INTEGER UNSIGNED  NOT NULL  ,
  dataEmprestimo DATE  NOT NULL  ,
  dataDevolucao INTEGER UNSIGNED  NOT NULL    ,
PRIMARY KEY(codigo)  ,
INDEX emprestimos_FKIndex1(clientes_codigo)  ,
INDEX emprestimos_FKIndex2(livros_ISBN, livros_autores_codigo),
  FOREIGN KEY(clientes_codigo)
    REFERENCES clientes(codigo)
      ON DELETE NO ACTION
      ON UPDATE NO ACTION,
  FOREIGN KEY(livros_ISBN, livros_autores_codigo, livros_categorias_codigo)
    REFERENCES livros(ISBN, autores_codigo, categorias_codigo)
      ON DELETE NO ACTION
      ON UPDATE NO ACTION);





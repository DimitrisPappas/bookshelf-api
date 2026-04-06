CREATE TABLE authors(
    id SERIAL PRIMARY KEY ,
    first_name VARCHAR(50) NOT NULL ,
    last_name VARCHAR(50) NOT NULL ,
    country VARCHAR(50) NOT NULL ,
    number_of_books_published SMALLINT NOT NULL ,
    UNIQUE(first_name, last_name) 
);

INSERT INTO authors (
    first_name, last_name, country, number_of_books_published
) VALUES
      (
          'First',
          'Last',
          'Greece',
          2
      ),
      (
          'One',
          'Two',
          'Italy',
          1
      );
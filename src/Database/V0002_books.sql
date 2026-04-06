CREATE TYPE BOOK_CATEGORY AS ENUM ('Fantasy', 'Scifi', 'Mystery', 'Science', 'Cooking');

CREATE TABLE books(
    id SERIAL PRIMARY KEY ,
    title VARCHAR(100) NOT NULL ,
    publication_date DATE NOT NULL ,
    category BOOK_CATEGORY NOT NULL ,
    number_of_pages INT NOT NULL ,
    author_id INT NOT NULL , 
    UNIQUE (title, author_id) ,
    CONSTRAINT fk_book_author FOREIGN KEY (author_id) REFERENCES authors(id) ON DELETE CASCADE
);

INSERT INTO books (
    title, publication_date, category, number_of_pages, author_id
) VALUES
      (
          'This is a book',
          '2000-01-20',
          'Fantasy',
          550,
          1
      ),
      (
          'The story of a dotnet developer',
          '2025-09-25',
          'Scifi',
          986,
          1
      ),
      (
          'Once upon a time there was a little engineer',
          '2011-02-08',
          'Mystery',
          1234,
          2
      );
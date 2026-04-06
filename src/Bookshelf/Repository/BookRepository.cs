using Bookshelf.Dtos;
using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Utility;
using Bookshelf.Wrapper;
using Npgsql;
using NpgsqlTypes;

namespace Bookshelf.Repository;

public interface IBookRepository
{
    /// <summary>
    /// Retrieves a list of all books from the database.
    /// </summary>
    /// <returns>A wrapper containing the operation status and a list of books.</returns>
    Task<OperationResult<List<Book>?>> GetBooksAsync();

    /// <summary>
    /// Retrieves a list of books from the database using pagination with an offset.
    /// </summary>
    /// <param name="offset">The number of books to skip before starting to collect the result set.</param>
    /// <returns>A wrapper containing the operation status and a list of one hundred books.</returns>
    Task<OperationResult<List<Book>?>> GetBooksByOffsetAsync(int offset);

    /// <summary>
    /// Retrieves a book by its ID from the database.
    /// </summary>
    /// <param name="id">The ID of the book to retrieve.</param>
    /// <returns>A wrapper containing the operation status and the book.</returns>
    Task<OperationResult<Book?>> GetBookByIdAsync(int id);

    /// <summary>
    /// Creates a new book in the database.
    /// </summary>
    /// <param name="book">The book to create.</param>
    /// <returns>A wrapper containing the operation status and the created book.</returns>
    Task<OperationResult<Book?>> CreateBookAsync(Book book);

    /// <summary>
    /// Updates an existing book by its ID in the database.
    /// </summary>
    /// <param name="id">The ID of the book to update.</param>
    /// <param name="book">The updated book information.</param>
    /// <returns>A wrapper containing the operation status and the updated book.</returns>
    Task<OperationResult<Book?>> UpdateBookAsync(int id, Book book);

    /// <summary>
    /// Deletes a book by its ID from the database.
    /// </summary>
    /// <param name="id">The ID of the book to delete.</param>
    /// <returns>A wrapper containing the operation status and the deleted book.</returns>
    Task<OperationResult<Book?>> DeleteBookAsync(int id);

    /// <summary>
    /// Searches for books based on various search criteria.
    /// </summary>
    /// <param name="searchBookRequestDto">The search criteria for books.</param>
    /// <returns>A wrapper containing the operation status and a list of matching books.</returns>
    Task<OperationResult<List<SearchBookResponseDto>?>> SearchBooksAsync(SearchBookRequestDto searchBookRequestDto);
}

public class BookRepository : IBookRepository
{
    private DatabaseConnector _databaseConnector;

    public BookRepository(DatabaseConnector databaseConnector)
    {
        _databaseConnector = databaseConnector;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<Book>?>> GetBooksAsync()
    {
        try
        {
            var result = new List<Book>();
            const string query =
                """
                SELECT * FROM books
                """;

            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                await using var reader = await command.ExecuteReaderAsync();

                var idOrdinal = reader.GetOrdinal("id");
                var titleOrdinal = reader.GetOrdinal("title");
                var publicationDateOrdinal = reader.GetOrdinal("publication_date");
                var categoryOrdinal = reader.GetOrdinal("category");
                var numberOfPagesOrdinal = reader.GetOrdinal("number_of_pages");
                var authorIdOrdinal = reader.GetOrdinal("author_id");

                while (await reader.ReadAsync())
                {
                    var book = new Book(
                        id: reader.GetInt32(idOrdinal),
                        title: reader.GetString(titleOrdinal),
                        publicationDate: reader.GetDateTime(publicationDateOrdinal),
                        category: Enum.Parse<BookCategory>(reader.GetString(categoryOrdinal), ignoreCase: true),
                        numberOfPages: reader.GetInt32(numberOfPagesOrdinal),
                        authorId: reader.GetInt32(authorIdOrdinal));
                    result.Add(book);
                }
            }
            return new OperationResult<List<Book>?>(OperationStatus.Success, result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<List<Book>?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<Book>?>> GetBooksByOffsetAsync(int offset)
    {
        try
        {
            var result = new List<Book>();
            const string query =
                """
                SELECT * FROM books
                ORDER BY id
                OFFSET @offset
                LIMIT 100
                """;
        
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query,  connection);
                command.Parameters.AddWithValue("offset", offset);
                await using var reader = await command.ExecuteReaderAsync();
            
                var idOrdinal = reader.GetOrdinal("id");
                var titleOrdinal = reader.GetOrdinal("title");
                var publicationDateOrdinal = reader.GetOrdinal("publication_date");
                var categoryOrdinal = reader.GetOrdinal("category");
                var numberOfPagesOrdinal = reader.GetOrdinal("number_of_pages");
                var authorIdOrdinal = reader.GetOrdinal("author_id");

                while (await reader.ReadAsync())
                {
                    var book = new Book(
                        id: reader.GetInt32(idOrdinal),
                        title: reader.GetString(titleOrdinal),
                        publicationDate: reader.GetDateTime(publicationDateOrdinal),
                        category: Enum.Parse<BookCategory>(reader.GetString(categoryOrdinal), ignoreCase: true),
                        numberOfPages: reader.GetInt32(numberOfPagesOrdinal),
                        authorId: reader.GetInt32(authorIdOrdinal));
                    result.Add(book);
                }
            }
            return new OperationResult<List<Book>?>(OperationStatus.Success, result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<List<Book>?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> GetBookByIdAsync(int id)
    {
        try
        {
            const string query = 
                """
                SELECT * FROM books
                WHERE id = @id
                LIMIT 1
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);
                await using var reader = await command.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    return new OperationResult<Book?>(OperationStatus.NotFound, null);
                }
                var result = new Book(
                    id: reader.GetInt32(reader.GetOrdinal("id")),
                    title: reader.GetString(reader.GetOrdinal("title")),
                    publicationDate: reader.GetDateTime(reader.GetOrdinal("publication_date")),
                    category: Enum.Parse<BookCategory>(reader.GetString(reader.GetOrdinal("category")), ignoreCase: true),
                    numberOfPages: reader.GetInt32(reader.GetOrdinal("number_of_pages")),
                    authorId: reader.GetInt32(reader.GetOrdinal("author_id")));
                return new OperationResult<Book?>(OperationStatus.Success, result);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Book?>(OperationStatus.Failure, null);
        }
    }
    
    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> CreateBookAsync(Book book)
    {
        try
        {
            const string query = 
                """
                INSERT INTO books (title, publication_date, category, number_of_pages, author_id)
                VALUES (@title, @publication_date, @category::book_category, @number_of_pages, @author_id)
                RETURNING id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("title", book.Title);
                command.Parameters.AddWithValue("publication_date", book.PublicationDate);
                command.Parameters.AddWithValue("category", book.Category.ToString());
                command.Parameters.AddWithValue("number_of_pages", book.NumberOfPages);
                command.Parameters.AddWithValue("author_id", book.AuthorId);
                var createId = await command.ExecuteScalarAsync();
                if (createId == null)
                {
                    return new OperationResult<Book?>(OperationStatus.Failure, null);
                }
                var newId = Convert.ToInt32(createId);
                var result = new Book(newId, book.Title, book.PublicationDate, book.Category, book.NumberOfPages, book.AuthorId);
                return new OperationResult<Book?>(OperationStatus.Success, result);
            }
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.UniqueViolation)
        {
            Console.WriteLine("Duplicate book: " + e.Message);
            return new OperationResult<Book?>(OperationStatus.Duplicate, null);
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.ForeignKeyViolation)
        {
            Console.WriteLine("Foreign key violation: " + e.Message);
            return new OperationResult<Book?>(OperationStatus.InvalidForeignKey, null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Book?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> UpdateBookAsync(int id, Book book)
    {
        try
        {
            const string updateBookQuery = 
                """
                UPDATE books
                SET 
                    title = @title, 
                    publication_date = @publication_date, 
                    category = @category::book_category, 
                    number_of_pages = @number_of_pages, 
                    author_id = @author_id
                WHERE id = @id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();
            
            {
                await using var command = new NpgsqlCommand(updateBookQuery, connection);
                command.Parameters.AddWithValue("id", id);
                command.Parameters.AddWithValue("title", book.Title);
                command.Parameters.AddWithValue("publication_date", book.PublicationDate);
                command.Parameters.AddWithValue("category", book.Category.ToString());
                command.Parameters.AddWithValue("number_of_pages", book.NumberOfPages);
                command.Parameters.AddWithValue("author_id", book.AuthorId);
                var isBookUpdated = await command.ExecuteNonQueryAsync() > 0;
                book.Id = id;
                
                return isBookUpdated
                    ? new OperationResult<Book?>(OperationStatus.Success, book)
                    : new OperationResult<Book?>(OperationStatus.NotFound, null);
            }
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.UniqueViolation)
        {
            Console.WriteLine("Duplicate book: " + e.Message);
            return new OperationResult<Book?>(OperationStatus.Duplicate, null);
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.ForeignKeyViolation)
        {
            Console.WriteLine("Foreign key violation: " + e.Message);
            return new OperationResult<Book?>(OperationStatus.InvalidForeignKey, null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Book?>(OperationStatus.Failure, null);
        }
    }
    
    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> DeleteBookAsync(int id)
    {
        try
        {
            const string query = 
                """
                DELETE FROM books
                WHERE id = @id
                RETURNING id, title, publication_date, category, number_of_pages, author_id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();
            
            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);
                await using var reader = await command.ExecuteReaderAsync();
                
                if (!await reader.ReadAsync())
                {
                    return new OperationResult<Book?>(OperationStatus.NotFound, null);
                }
                var result = new Book(
                    id: reader.GetInt32(reader.GetOrdinal("id")),
                    title: reader.GetString(reader.GetOrdinal("title")),
                    publicationDate: reader.GetDateTime(reader.GetOrdinal("publication_date")),
                    category: Enum.Parse<BookCategory>(reader.GetString(reader.GetOrdinal("category")), ignoreCase: true),
                    numberOfPages: reader.GetInt32(reader.GetOrdinal("number_of_pages")),
                    authorId: reader.GetInt32(reader.GetOrdinal("author_id")));
                
                return new OperationResult<Book?>(OperationStatus.Success, result);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Book?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<SearchBookResponseDto>?>> SearchBooksAsync(
        SearchBookRequestDto searchBookRequestDto)
    {
        try
        {
            var (query, parameters) = GenerateDynamicSearchQuery(searchBookRequestDto);
            var result = new List<SearchBookResponseDto>();
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddRange(parameters.ToArray());
                await using var reader = await command.ExecuteReaderAsync();

                var titleOrdinal = reader.GetOrdinal("title");
                var publicationDateOrdinal = reader.GetOrdinal("publication_date");
                var categoryOrdinal = reader.GetOrdinal("category");
                var numberOfPagesOrdinal = reader.GetOrdinal("number_of_pages");
                var authorFirstNameOrdinal = reader.GetOrdinal("first_name");
                var authorLastNameOrdinal = reader.GetOrdinal("last_name");

                while (await reader.ReadAsync())
                {
                    var book = new SearchBookResponseDto(
                        title: reader.GetString(titleOrdinal),
                        publicationDate: reader.GetDateTime(publicationDateOrdinal),
                        category: Enum.Parse<BookCategory>(reader.GetString(categoryOrdinal), ignoreCase: true),
                        numberOfPages: reader.GetInt32(numberOfPagesOrdinal),
                        authorFirstName: reader.GetString(authorFirstNameOrdinal),
                        authorLastName: reader.GetString(authorLastNameOrdinal));
                    result.Add(book);
                }
            }
            return new OperationResult<List<SearchBookResponseDto>?>(OperationStatus.Success, result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<List<SearchBookResponseDto>?>(OperationStatus.Failure, null);
        }
    }

    /// <summary>
    /// Generates a dynamic SQL query based on the provided search criteria.
    /// </summary>
    /// <param name="searchBookRequestDto">The search criteria for books.</param>
    /// <returns>A tuple containing the generated SQL query and the associated parameters.</returns>
    private (string, List<NpgsqlParameter>) GenerateDynamicSearchQuery(SearchBookRequestDto searchBookRequestDto)
    {
        string query = 
            """
            SELECT * FROM books AS b
            JOIN authors AS a
            ON b.author_id = a.id
            WHERE true
            """;

        var parameters = new List<NpgsqlParameter>();

        if (searchBookRequestDto.Category.HasValue && Enum.IsDefined(typeof(BookCategory), searchBookRequestDto.Category))
        {
            const string addQueryFilter = "\nAND b.category = @category::book_category";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("category", NpgsqlDbType.Text)
            {
                Value = searchBookRequestDto.Category.ToString()
            });
        }

        if (searchBookRequestDto.PublicationYear.HasValue)
        {
            const string addQueryFilter = "\nAND EXTRACT(YEAR FROM publication_date) = @year";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("year", NpgsqlDbType.Smallint)
            {
                Value = searchBookRequestDto.PublicationYear
            });
        }

        if (IsValidNumberOfPages(searchBookRequestDto.MinNumberOfPages))
        {
            const string addQueryFilter = "\nAND b.number_of_pages >= @minNumberOfPages";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("minNumberOfPages", NpgsqlDbType.Integer)
            {
                Value = searchBookRequestDto.MinNumberOfPages
            });
        }

        if (IsValidNumberOfPages(searchBookRequestDto.MaxNumberOfPages))
        {
            const string addQueryFilter = "\nAND b.number_of_pages <= @maxNumberOfPages";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("maxNumberOfPages", NpgsqlDbType.Integer)
            {
                Value = searchBookRequestDto.MaxNumberOfPages
            });
        }

        if (!string.IsNullOrEmpty(searchBookRequestDto.Title))
        {
            const string addQueryFilter = "\nAND b.title ILIKE @title";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("title", NpgsqlDbType.Text)
            {
                Value = $"%{searchBookRequestDto.Title}%"
            });
        }

        if (!string.IsNullOrEmpty(searchBookRequestDto.Author))
        {
            const string addQueryFilter = "\nAND (a.first_name || ' ' || a.last_name) ILIKE @author";
            query += addQueryFilter;
            parameters.Add(new NpgsqlParameter("author", NpgsqlDbType.Text)
            {
                Value = $"%{searchBookRequestDto.Author}%"
            });
        }
        return (query, parameters);
    }
    
    /// <summary>
    /// Validates if the number of pages is a positive integer.
    /// </summary>
    /// <param name="pages">The number of pages to validate.</param>
    /// <returns>True if the number of pages is valid; otherwise, false.</returns>
    private bool IsValidNumberOfPages(int? pages)
    {
        return pages.HasValue && pages > 0;
    }
}
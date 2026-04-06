using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Utility;
using Bookshelf.Wrapper;
using Npgsql;

namespace Bookshelf.Repository;

public interface IAuthorRepository
{
    /// <summary>
    /// Retrieves a list of all authors from the database.
    /// </summary>
    /// <returns>A wrapper containing the operation status and the list of authors.</returns>
    Task<OperationResult<List<Author>?>> GetAuthorsAsync();

    /// <summary>
    /// Retrieves an author by their ID from the database.
    /// </summary>
    /// <param name="id">The ID of the author.</param>
    /// <returns>A wrapper containing the operation status and the author.</returns>
    Task<OperationResult<Author?>> GetAuthorByIdAsync(int id);

    /// <summary>
    /// Creates a new author in the database.
    /// </summary>
    /// <param name="author">The author to create.</param>
    /// <returns>A wrapper containing the operation status and the created author.</returns>
    Task<OperationResult<Author?>> CreateAuthorAsync(Author author);

    /// <summary>
    /// Updates an existing author by their ID in the database.
    /// </summary>
    /// <param name="id">The ID of the author to update.</param>
    /// <param name="author">The updated author information.</param>
    /// <returns>A wrapper containing the operation status and the updated author.</returns>
    Task<OperationResult<Author?>> UpdateAuthorAsync(int id, Author author);

    /// <summary>
    /// Deletes an author by their ID from the database.
    /// </summary>
    /// <param name="id">The ID of the author to delete.</param>
    /// <returns>A wrapper containing the operation status and a boolean indicating success.</returns>
    Task<OperationResult<bool>> DeleteAuthorAsync(int id);

    /// <summary>
    /// Updates the author's number of books published after a book modification.
    /// </summary>
    /// <param name="id">The ID of the author to update.</param>
    /// <returns>True if the update was successful, otherwise false.</returns>
    Task<bool> UpdateAuthorAfterBookModification(int id);
}

public class AuthorRepository : IAuthorRepository
{
    private DatabaseConnector _databaseConnector;
    
    public AuthorRepository(DatabaseConnector databaseConnector)
    {
        _databaseConnector = databaseConnector;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<Author>?>> GetAuthorsAsync()
    {
        try
        {
            var result = new List<Author>();
            const string query = 
                """
                SELECT * FROM authors
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                await using var reader = await command.ExecuteReaderAsync();

                var idOrdinal = reader.GetOrdinal("id");
                var firstNameOrdinal = reader.GetOrdinal("first_name");
                var lastNameOrdinal = reader.GetOrdinal("last_name");
                var countryOrdinal = reader.GetOrdinal("country");
                var numberOfBooksPublishedOrdinal = reader.GetOrdinal("number_of_books_published");

                while (await reader.ReadAsync())
                {
                    var author = new Author(
                        reader.GetInt32(idOrdinal),
                        reader.GetString(firstNameOrdinal),
                        reader.GetString(lastNameOrdinal),
                        reader.GetString(countryOrdinal),
                        reader.GetInt16(numberOfBooksPublishedOrdinal));
                    result.Add(author);
                }
            }
            return new OperationResult<List<Author>?>(OperationStatus.Success, result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<List<Author>?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Author?>> GetAuthorByIdAsync(int id)
    {
        try
        {
            const string query = 
                """
                SELECT * FROM authors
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
                    return new OperationResult<Author?>(OperationStatus.NotFound, null);
                }
                var result = new Author(
                    reader.GetInt32(reader.GetOrdinal("id")),
                    reader.GetString(reader.GetOrdinal("first_name")),
                    reader.GetString(reader.GetOrdinal("last_name")),
                    reader.GetString(reader.GetOrdinal("country")),
                    reader.GetInt16(reader.GetOrdinal("number_of_books_published")));
                return new OperationResult<Author?>(OperationStatus.Success, result);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Author?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Author?>> CreateAuthorAsync(Author author)
    {
        try
        {
            const string query = 
                """
                INSERT INTO authors (first_name, last_name, country, number_of_books_published)
                VALUES (@first_name, @last_name, @country, @number_of_books_published)
                RETURNING id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("first_name", author.FirstName);
                command.Parameters.AddWithValue("last_name", author.LastName);
                command.Parameters.AddWithValue("country", author.Country);
                command.Parameters.AddWithValue("number_of_books_published", author.NumberOfBooksPublished);
                var createId = await command.ExecuteScalarAsync();
                Author? result = null;
                OperationStatus status = OperationStatus.Failure;
                if (createId != null)
                {
                    status = OperationStatus.Success;
                    var newId = Convert.ToInt32(createId);
                    result = new Author(newId, author.FirstName, author.LastName, author.Country, author.NumberOfBooksPublished);
                }

                return new OperationResult<Author?>(status, result);
            }
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.UniqueViolation)
        {
            Console.WriteLine("Duplicate author: " + e.Message);
            return new OperationResult<Author?>(OperationStatus.Duplicate, null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Author?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Author?>> UpdateAuthorAsync(int id, Author author)
    {
        try
        {
            const string query = 
                """
                UPDATE authors
                SET 
                    first_name = @first_name, 
                    last_name = @last_name,  
                    country = @country, 
                    number_of_books_published = @number_of_books_published
                WHERE id = @id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);
                command.Parameters.AddWithValue("first_name", author.FirstName);
                command.Parameters.AddWithValue("last_name", author.LastName);
                command.Parameters.AddWithValue("country", author.Country);
                command.Parameters.AddWithValue("number_of_books_published", author.NumberOfBooksPublished);
                var isUpdated = await command.ExecuteNonQueryAsync() > 0;
                author.Id = id;

                return isUpdated
                    ? new OperationResult<Author?>(OperationStatus.Success, author)
                    : new OperationResult<Author?>(OperationStatus.NotFound, null);
            }
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.UniqueViolation)
        {
            Console.WriteLine("Duplicate author: " + e.Message);
            return new OperationResult<Author?>(OperationStatus.Duplicate, null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<Author?>(OperationStatus.Failure, null);
        }
    }

    /// <inheritdoc/>
    public async Task<OperationResult<bool>> DeleteAuthorAsync(int id)
    {
        try
        {
            const string query = 
                """
                DELETE FROM authors
                WHERE id = @id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);
                var result = await command.ExecuteNonQueryAsync() > 0;
                return result
                    ? new OperationResult<bool>(OperationStatus.Success, true)
                    : new OperationResult<bool>(OperationStatus.NotFound, false);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new OperationResult<bool>(OperationStatus.Failure, false);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAuthorAfterBookModification(int id)
    {
        try
        {
            const string query =
                """
                UPDATE authors AS a
                SET number_of_books_published = count_books.books_published
                FROM (
                	SELECT 
                	    a.id AS author_id,
                	    COUNT(b.author_id) AS books_published
                	FROM authors AS a
                	LEFT JOIN books AS b
                	ON a.id = b.author_id
                	GROUP BY a.id
                ) AS count_books
                WHERE a.id = @id AND a.id = count_books.author_id
                """;

            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();

            {
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);
                var isUpdated = await command.ExecuteNonQueryAsync() > 0;
                return isUpdated;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}
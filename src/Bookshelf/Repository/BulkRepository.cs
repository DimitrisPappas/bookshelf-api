using Bookshelf.Model;
using Bookshelf.Utility;
using Npgsql;

namespace Bookshelf.Repository;

public interface IBulkRepository
{
    /// <summary>
    /// Inserts or updates a batch of books in the database.
    /// </summary>
    /// <param name="batchOfBooks">The array of books to insert or update.</param>
    /// <returns>A boolean indicating the success of the operation.</returns>
    Task<bool> UpsertBatchOfBooksAsync(Book[] batchOfBooks);

    /// <summary>
    /// Updates the number of books published for each author after a bulk upsert operation.
    /// </summary>
    /// <returns>A boolean indicating the success of the operation.</returns>
    Task<bool> UpdateAuthorsAfterBulkUpsertAsync();
}

public class BulkRepository : IBulkRepository
{
    private DatabaseConnector _databaseConnector;

    public BulkRepository(DatabaseConnector databaseConnector)
    {
        _databaseConnector = databaseConnector;
    }

    /// <inheritdoc/>
    public async Task<bool> UpsertBatchOfBooksAsync(Book[] batchOfBooks)
    {
        try
        {
            const string query = 
                """
                INSERT INTO books (title, publication_date, category, number_of_pages, author_id) 
                VALUES (@title, @publication_date, @category::book_category, @number_of_pages, @author_id)
                ON CONFLICT (title, author_id)
                DO UPDATE 
                SET 
                    title = EXCLUDED.title,
                    publication_date = EXCLUDED.publication_date,
                    category = EXCLUDED.category::book_category,
                    number_of_pages = EXCLUDED.number_of_pages,
                    author_id = EXCLUDED.author_id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            {
                foreach (var book in batchOfBooks)
                {
                    var command = new NpgsqlCommand(query, connection, transaction);
                    command.Parameters.AddWithValue("title", book.Title);
                    command.Parameters.AddWithValue("publication_date", book.PublicationDate);
                    command.Parameters.AddWithValue("category", book.Category.ToString());
                    command.Parameters.AddWithValue("number_of_pages", book.NumberOfPages);
                    command.Parameters.AddWithValue("author_id", book.AuthorId);
                    await command.ExecuteNonQueryAsync();
                }
                await transaction.CommitAsync();
                return true;
            }
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.UniqueViolation)
        {
            Console.WriteLine("Duplicate book: " + e.Message);
            return false;
        }
        catch (PostgresException e) when (e.SqlState == SqlStateHelper.ForeignKeyViolation)
        {
            Console.WriteLine("Foreign key violation: " + e.Message);
            return false;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateAuthorsAfterBulkUpsertAsync()
    {
        try
        {
            const string query = 
                """
                UPDATE authors AS a
                SET number_of_books_published = count_books.books_published
                FROM (
                    SELECT 
                        b.author_id AS author_id, 
                        COUNT(*) AS books_published
                    FROM books AS b
                    GROUP BY b.author_id
                ) AS count_books
                WHERE a.id = count_books.author_id
                """;
            
            await using var connection = await _databaseConnector.DataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(query, connection); 
            var isUpdated = await command.ExecuteNonQueryAsync() > 0;
            return isUpdated;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}
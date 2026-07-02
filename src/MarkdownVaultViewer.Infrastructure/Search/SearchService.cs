using MarkdownVaultViewer.Core.Models;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;

namespace MarkdownVaultViewer.Infrastructure.Search;

public class SearchService
{
    private readonly string _dbPath;
    private SqliteConnection? _connection;
    private readonly ConcurrentDictionary<string, bool> _indexedFiles = new();
    
    public SearchService(string vaultPath)
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appDataPath, "MarkdownVaultViewer");
        
        if (!Directory.Exists(appFolder))
        {
            Directory.CreateDirectory(appFolder);
        }
        
        _dbPath = Path.Combine(appFolder, "search_index.db");
        InitializeDatabase();
    }
    
    private void InitializeDatabase()
    {
        _connection = new SqliteConnection($"Data Source={_dbPath}");
        _connection.Open();
        
        // Create FTS5 virtual table
        var createTableCmd = _connection.CreateCommand();
        createTableCmd.CommandText = @"
            CREATE VIRTUAL TABLE IF NOT EXISTS notes_fts USING fts5(
                title,
                content,
                tags,
                filepath,
                tokenize='unicode61'
            );
        ";
        createTableCmd.ExecuteNonQuery();
        
        // Create metadata table
        var createMetaCmd = _connection.CreateCommand();
        createMetaCmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS index_metadata (
                filepath TEXT PRIMARY KEY,
                last_modified TEXT,
                indexed_at TEXT
            );
        ";
        createMetaCmd.ExecuteNonQuery();
    }
    
    public async Task IndexNoteAsync(NoteFile note)
    {
        if (_connection == null) return;
        
        // Check if already indexed and not modified
        if (_indexedFiles.ContainsKey(note.FilePath))
        {
            var checkCmd = _connection.CreateCommand();
            checkCmd.CommandText = @"
                SELECT last_modified FROM index_metadata 
                WHERE filepath = $filepath
            ";
            checkCmd.Parameters.AddWithValue("$filepath", note.FilePath);
            
            var lastModified = checkCmd.ExecuteScalar()?.ToString();
            if (lastModified == note.LastModified.ToString("O"))
            {
                return; // Already indexed
            }
        }
        
        // Delete old index if exists
        var deleteCmd = _connection.CreateCommand();
        deleteCmd.CommandText = @"
            DELETE FROM notes_fts WHERE filepath = $filepath
        ";
        deleteCmd.Parameters.AddWithValue("$filepath", note.FilePath);
        deleteCmd.ExecuteNonQuery();
        
        // Insert new index
        var insertCmd = _connection.CreateCommand();
        insertCmd.CommandText = @"
            INSERT INTO notes_fts (title, content, tags, filepath)
            VALUES ($title, $content, $tags, $filepath)
        ";
        insertCmd.Parameters.AddWithValue("$title", note.Title);
        insertCmd.Parameters.AddWithValue("$content", note.RawMarkdown);
        insertCmd.Parameters.AddWithValue("$tags", string.Join(" ", note.Tags.Select(t => t.Name)));
        insertCmd.Parameters.AddWithValue("$filepath", note.FilePath);
        insertCmd.ExecuteNonQuery();
        
        // Update metadata
        var metaCmd = _connection.CreateCommand();
        metaCmd.CommandText = @"
            INSERT OR REPLACE INTO index_metadata 
            (filepath, last_modified, indexed_at)
            VALUES ($filepath, $last_modified, $indexed_at)
        ";
        metaCmd.Parameters.AddWithValue("$filepath", note.FilePath);
        metaCmd.Parameters.AddWithValue("$last_modified", note.LastModified.ToString("O"));
        metaCmd.Parameters.AddWithValue("$indexed_at", DateTime.Now.ToString("O"));
        metaCmd.ExecuteNonQuery();
        
        _indexedFiles[note.FilePath] = true;
    }
    
    public async Task IndexVaultAsync(List<NoteFile> notes, IProgress<int>? progress = null)
    {
        var total = notes.Count;
        var indexed = 0;
        
        foreach (var note in notes)
        {
            await IndexNoteAsync(note);
            indexed++;
            
            if (progress != null)
            {
                progress.Report((indexed * 100) / total);
            }
        }
    }
    
    public List<SearchResult> Search(string query, int limit = 50)
    {
        if (_connection == null) return new List<SearchResult>();
        
        var results = new List<SearchResult>();
        
        var searchCmd = _connection.CreateCommand();
        searchCmd.CommandText = @"
            SELECT title, filepath, snippet(notes_fts, 1, '<mark>', '</mark>', '...', 20) as snippet
            FROM notes_fts
            WHERE notes_fts MATCH $query
            ORDER BY bm25(notes_fts)
            LIMIT $limit
        ";
        searchCmd.Parameters.AddWithValue("$query", query);
        searchCmd.Parameters.AddWithValue("$limit", limit);
        
        using var reader = searchCmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new SearchResult
            {
                Title = reader.GetString(0),
                FilePath = reader.GetString(1),
                Snippet = reader.GetString(2)
            });
        }
        
        return results;
    }
    
    public void Close()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}

public class SearchResult
{
    public string Title { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Snippet { get; set; } = string.Empty;
    public double Score { get; set; }
}
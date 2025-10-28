using Microsoft.Data.SqlClient;
using System.Data;

namespace Infra.DB;
public class HelloDb : IDisposable {
    private bool disposedValue;

    private IDbConnection _connection;

    public IDbConnection Connection { get { return _connection; } }

    public HelloDb(string connectionString) {
        _connection = new SqlConnection(connectionString);
    }

    protected virtual void Dispose(bool disposing) {
        if (!disposedValue) {
            if (disposing) {
                // TODO: dispose managed state (managed objects)
                if (_connection != null) {
                    _connection.Dispose();
                    _connection = null;
                }
            }

            // TODO: free unmanaged resources (unmanaged objects) and override finalizer
            // TODO: set large fields to null
            disposedValue = true;
        }
    }

    // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
    // ~CCISDapper()
    // {
    //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    //     Dispose(disposing: false);
    // }

    public void Dispose() {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Stroy
{
    // SQLite входит в состав Windows 10 и 11. Все текстовые параметры передаются в UTF-16.
    internal sealed class Database : IDisposable
    {
        private const string Library = "winsqlite3.dll";
        private const CallingConvention Cdecl = CallingConvention.Cdecl;
        private IntPtr handle;

        [DllImport(Library, CallingConvention = Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int sqlite3_open16(string path, out IntPtr database);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_close(IntPtr database);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern IntPtr sqlite3_errmsg16(IntPtr database);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_busy_timeout(IntPtr database, int milliseconds);
        [DllImport(Library, CallingConvention = Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int sqlite3_prepare16_v2(IntPtr database, string sql, int length, out IntPtr statement, IntPtr tail);
        [DllImport(Library, CallingConvention = Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int sqlite3_bind_text16(IntPtr statement, int index, string value, int length, IntPtr destructor);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_bind_null(IntPtr statement, int index);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_step(IntPtr statement);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_column_count(IntPtr statement);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern IntPtr sqlite3_column_text16(IntPtr statement, int index);
        [DllImport(Library, CallingConvention = Cdecl)]
        private static extern int sqlite3_finalize(IntPtr statement);

        public Database(string path)
        {
            Check(sqlite3_open16(path, out handle));
            Check(sqlite3_busy_timeout(handle, 3000));
            Query("PRAGMA foreign_keys = ON");
        }

        private void Check(int code)
        {
            if (code != 0)
                throw new IOException("Ошибка базы данных. Проверьте права на запись и повторите действие.\n" +
                    Marshal.PtrToStringUni(sqlite3_errmsg16(handle)));
        }

        public List<string[]> Query(string sql, params object[] args)
        {
            var rows = new List<string[]>();
            IntPtr statement;
            Check(sqlite3_prepare16_v2(handle, sql, -1, out statement, IntPtr.Zero));
            try
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i] == null)
                        Check(sqlite3_bind_null(statement, i + 1));
                    else
                        Check(sqlite3_bind_text16(statement, i + 1, args[i].ToString(), -1, new IntPtr(-1)));
                }
                int result;
                while ((result = sqlite3_step(statement)) == 100)
                {
                    var row = new string[sqlite3_column_count(statement)];
                    for (int i = 0; i < row.Length; i++)
                        row[i] = Marshal.PtrToStringUni(sqlite3_column_text16(statement, i));
                    rows.Add(row);
                }
                if (result != 101)
                    Check(result);
                return rows;
            }
            finally
            {
                sqlite3_finalize(statement);
            }
        }

        public string Scalar(string sql, params object[] args)
        {
            var rows = Query(sql, args);
            return rows.Count == 0 ? null : rows[0][0];
        }

        public void Transaction(Action action)
        {
            Query("BEGIN IMMEDIATE");
            try
            {
                action();
                Query("COMMIT");
            }
            catch
            {
                Query("ROLLBACK");
                throw;
            }
        }

        public void Dispose()
        {
            if (handle != IntPtr.Zero)
                sqlite3_close(handle);
            handle = IntPtr.Zero;
        }
    }
}

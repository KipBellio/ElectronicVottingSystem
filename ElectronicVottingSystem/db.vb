Imports MySql.Data.MySqlClient

Module db
    ' Global MySQL connection
    Public conn As New MySqlConnection("server=localhost;user id=root;password=;database=electronic_voting")
End Module
$connStr = "Server=localhost;Database=QuanLyCLB_UTC2;Trusted_Connection=True;TrustServerCertificate=True;"
try {
    $conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
    $conn.Open()
    Write-Output "Successfully connected to SQL Server using System.Data.SqlClient!"
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = "SELECT COUNT(*) FROM HOAT_DONG"
    $count = $cmd.ExecuteScalar()
    Write-Output "Total activities in HOAT_DONG: $count"
    $conn.Close()
} catch {
    Write-Error $_.Exception.Message
}

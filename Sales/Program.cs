using Newtonsoft.Json; 

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");
var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);   

var salesFiles = FindFiles(storesDirectory);
var salesTotal = CalculateSalesTotal(salesFiles);

File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

ShowSalesReport(salesTotal, salesFiles);

var reportFilePath = Path.Combine(salesTotalDir, "SalesReport.txt");
GenerateSalesReport(salesTotal, salesFiles, reportFilePath);


IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;
    
    // Loop over each file path in salesFiles
    foreach (var file in salesFiles)
    {      
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);
    
        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
    
        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }
    
    return salesTotal;
}

void ShowSalesReport(double salesTotal, IEnumerable<string> salesFiles)
{
    Console.WriteLine($@"
    Sales Summary
    ----------------------------
    Total Sales: ${salesTotal:F2}

    Details:");
    
    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        
        string folder = Path.GetFileName(Path.GetDirectoryName(file));
        Console.WriteLine($"      {folder}/{Path.GetFileName(file)}: ${data?.Total:F2}");
    }
}

void GenerateSalesReport(double salesTotal, IEnumerable<string> salesFiles, string reportPath)
{
    using (StreamWriter writer = new StreamWriter(reportPath))
    {
        writer.WriteLine("Sales Summary");
        writer.WriteLine("----------------------------");
        writer.WriteLine($" Total Sales: ${salesTotal:F2}");
        writer.WriteLine();
        writer.WriteLine(" Details:");

        foreach (var file in salesFiles)
        {
            string salesJson = File.ReadAllText(file);
            SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
            
            string folder = Path.GetFileName(Path.GetDirectoryName(file));
            writer.WriteLine($"  {folder}/{Path.GetFileName(file)}: ${data?.Total:F2}");
        }
    }
}

record SalesData (double Total);
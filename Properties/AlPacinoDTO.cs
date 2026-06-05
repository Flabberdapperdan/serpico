public class AlPacinoDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int? Age { get; set; }
    public string? Occupation { get; set; }

    public AlPacinoDTO() { }
    public AlPacinoDTO(AlPacino alPacino)
    {
        Id = alPacino.Id;
        Name = alPacino.Name;
        Age = alPacino.Age;
        Occupation = alPacino.Occupation;
    }
}

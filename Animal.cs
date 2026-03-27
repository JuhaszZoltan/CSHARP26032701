class Animal
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string Species { get; set; }
    public float Age { get; set; }
    public Department Department { get; set; }
    public Zookeeper Zookeeper { get; set; }

    public override string ToString() => 
        $"\t{Species} {(Name is null ? "(" : $"(name: {Name}, ")}{Age:0.00} yo)";
}

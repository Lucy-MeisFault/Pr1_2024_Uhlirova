internal class Task
{
    private string name;
    private int importance;
    private bool isdone = false;
    private string description;
    private DateTime? timeFinished;

    public string Description
    {
        get { return description; }
        set { description = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Importance
    {
        get { return importance; }
        set { importance = value; }
    }

    public bool Isdone
    {
        get { return isdone; }
        set { isdone = value; }
    }

    public DateTime? TimeFinished
    {
        get { return timeFinished; }
        set { timeFinished = value; }
    }

    public Task(string name, int importance, string description, DateTime? timefinished)
    {
        this.name = name;
        this.importance = importance;
        this.description = description;
        this.timeFinished = timefinished;
    }

    public override string ToString()
    {
        return $"{name}, {description}    {timeFinished}";
    }
}

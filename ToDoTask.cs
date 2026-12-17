namespace ToDoAppFK {
    internal class ToDoTask

{
        public string Tytul
        {
            get;
            set;
        }

    public DateTime? Date {
        get;
        set;
    }

    public ToDoTask(string tytul, DateTime? date) {
        Tytul = tytul;
        Date = date;
    }

    public override string ToString() {
        return $"{Tytul} - {Date:dd.MM.yyyy}";
            }

        }
}

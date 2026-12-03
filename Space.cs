/* Space class for modeling spaces (rooms, caves, ...)
SPACE CLASS GIVES NAMES TO SPACES (WHICH ARE NODES)
AND ALSO DISPLAYS LOCATION AND CURRENT EXITS.
 */

class Space : Node {
    private Decision? decision;
    private string description;
    private Document? document;
    private string art;

    public Space (String name, String description, string art) : base(name)
    {
      this.description = description;
      this.art = art;
    }

  public void SetDecision(Decision decision){
      this.decision = decision;
  }

  public Decision? GetDecision(){
      return decision;
  }

  public void SetDocument(Document? document){
      this.document = document;
  }

  public Document? GetDocument(){
      return document;
  }

  public void SetArt(string art){
      this.art = art;
  }

  public void Welcome () {
    Console.Write("Du er nu ved ");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write(name);
    Console.ResetColor();
    Console.WriteLine(art);

    if(GetDocument() != null){
        Console.Write("Der findes et dokument i denne lokation (psst skriv '");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("tag");
        Console.ResetColor();
        Console.WriteLine("')\n");
    } else {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("Der findes ingen dokumenter her....");
        Console.ResetColor();
        Console.WriteLine();
    }

    Console.WriteLine(description);

    if(decision != null){
        if(decision.IsMade()){
            Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nBeslutningen her er allerede truffet.");
                Console.ResetColor();
        } else{
            Console.WriteLine(decision.Describe());
        }
    }

 PrintLocation();

  }
public void PrintLocation(){
      HashSet<string> exits = edges.Keys.ToHashSet();
      Console.WriteLine("\n\x1b[1mTilgængelige områder:\x1b[0m");
    foreach (String exit in exits) {
      Console.Write(" - ");
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine(exit);
      Console.ResetColor();
    }
  }

  public void Goodbye () {
  }

  public override Space FollowEdge (string direction) {
    return (Space) (base.FollowEdge(direction));
  }
}

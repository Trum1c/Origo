/* Context class to hold all context relevant to a session.
 */

class Context {
    private Space current;
    private City city;
    private bool done = false;
    private World world;
    private Inventory inventory = new Inventory();

    public Context (Space node, City city, World world) {
    current = node;
    this.city = city;
    this.world = world;
    }

  public Space GetCurrent() {
    return current;
  }

  public void Transition (string direction) {
      Space next;

      try{
          next = current.FollowEdge(direction);
      } catch (KeyNotFoundException) {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Du er forvirret og går rundt i en cirkel hvor du leder for '" + direction + "'. Til sidst giver du op 😩 \n");
            Console.ResetColor();
            Console.WriteLine("Prøv at skrive '\x1b[93mhjælp\x1b[0m'");
            return;
      }
      current.Goodbye();
      current = next;
      current.Welcome();
    }

    public bool Choose (int number) {
      Decision? decision = current.GetDecision();

      if (decision == null) {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Her er ingen beslutning at træffe.");
            Console.ResetColor();

        return false;
      }

      Option? option = decision.Choose(number);

      if (option == null) {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("Det valg kan du ikke træffe. Måske er beslutningen allerede truffet, eller nummeret findes ikke.");
        Console.ResetColor();
        return false;
      }

      city.ApplyOption(option);

      // check for coal plant
      if(city.HasChosen("Sæt kulkraftværket i stand") && current.GetName() == "Kraftværk"){
         current.SetArt(@"
                   (  )   (   )
                  (    ) (     )
                    (  )   (  )
                     ||     ||
                     ||     ||
                _____||_____||______
               |   KULKRAFTVÆRK     |____
               |  []   []   []      |    |
               |  []   []   []   _  | [] |
               |_____________|_|_|__|____|
           ===================================");
      }
      if(city.HasChosen("Luk kulkraftværket") && current.GetName() == "Kraftværk"){
          current.SetArt(@"
                     ___________
                    |  LUKKET   |
                    |___________|
                      ||     ||
                      ||     ||
                 _____||_____||______
                |   KULKRAFTVÆRK     |____
                |  []   []   []      |    |
                |  []   []   []   _  | [] |
                |_____________|_|_|__|____|
            ===================================");
      }

      // check for cycle path
      if(city.HasChosen("Byg en cykelsti i torvet") && current.GetName() == "Torv"){
      current.SetArt(@"
              ________________________
             |  VEDVARENDE ENERGI ER  |
             |  ENERGI, DER IKKE      |
             |  SLIPPER OP: VIND, SOL |
             |________________________|
                       |  |
              ______   |  |                 __o
          ___/  ||  \__|  |               _ \<_
         |_O________O__|  |              (_)/(_)
        ==========================================");
      }
      // check for game ends conditions
      if (city.GetEconomy() <= 0) {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("Din by har ingen penge tilbage!");
        Console.ResetColor();
        Console.WriteLine(city.GetSummary());
        done = true;
      } else if (world.AllDecisionsMade()) {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Du har truffet alle beslutninger!");
        Console.ResetColor();
        if (city.HasChosen("Byg et storcenter i byen.")) {
          Option futureSquareMall = new Option("Nu hvor storcentret er bygget færdigt, har det givet dig:", 30, 10, 5);
          city.ApplyOption(futureSquareMall);
        }
        Console.WriteLine(city.GetSummary());
        done = true;
      }

      return true;
    }

    public Inventory GetInventory(){
        return inventory;
    }

    public Document? Take(){
        Document? document = current.GetDocument();
        if(document != null){
            inventory.AddDocument(document);
            current.SetDocument(null);
            return document;
        }

        return null;
    }

    public void MakeDone () {
        done = true;
    }

    public bool IsDone () {
        return done;
    }
}

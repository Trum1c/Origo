/* Main class for launching the game
THE FRONT END THAT ALLOWS INPUTS THAT CONNECTS TO THE BACKEND
MEANING, USER WRITES SOMETHING AND CODE RUNS OFF OF IT.

 */

class Game {
  static World    world    = new World();
  static City     city     = new City(50,50,50);
  static Context  context  = new Context(world.GetEntry(), city, world);  
  
  static void Main (string[] args) {
    Console.Clear();
    Console.WriteLine("Velkommen til borgmesterens by!");
    
    context.GetCurrent().Welcome();
    
    while (context.IsDone()==false) {
      Console.Write("> ");
      string? line = Console.ReadLine();
      if (line==null) continue;
      
      // parse line
      string[] elements = line.Split(" ");
      string command = elements[0];
      string[] parameters = GetParameters(elements);
      
      switch (command) {
        case "stop":
        case "udgang":
        case "farvel":
          context.MakeDone();
        break;
        case "vælg":
        Console.Clear();
            if (parameters.Length != 1) {
              Console.WriteLine("Skriv fx: vælg 1");
              break;
            }
            if (int.TryParse(parameters[0], out int number) == false) {
              Console.WriteLine("Skriv et tal efter vælg, fx: vælg 1");
              break;
            }
            if (context.Choose(number)) {
              if (context.IsDone() == false) {
                context.GetCurrent().Welcome(); 
                Console.WriteLine(city.GetStatus());
              }
            }
            break;
        case "status":
        Console.Clear();
          Console.WriteLine(city.GetStatus());
          break;
        case "gå":
        Console.Clear();
          if (parameters.Length!=1) {
            Console.WriteLine("Jeg ved ikke hvor det ligger for søren 🤔\nPrøv at skrive 'hjælp'");
            continue;
          }
          context.Transition(parameters[0]);
          break; 
          case "tag":
          Console.Clear();
          Document? document = context.Take();
          if(document != null){
              Console.WriteLine("Du tog "+document.GetName()+", skriv 'mappe' for at se din mappe");   
          } else {
              Console.WriteLine("Der findes ikke en dokument der kan tages."); 
          }
          break;
          case"mappe":
          Console.Clear();
          Console.WriteLine(context.GetInventory());
          context.GetCurrent().PrintLocation();
          break;
          case "kig":
          Console.Clear();
          Console.WriteLine("Du er i "+context.GetCurrent().GetName());
          context.GetCurrent().PrintLocation();
          break;
        case "hjælp":
        Console.Clear();
          Console.WriteLine(" - stop     Stop spillet.");
          Console.WriteLine(" - udgang   Stop spillet.");
          Console.WriteLine(" - farvel   Stop spillet.");
          Console.WriteLine(" - gå       Gå til et område.");
          Console.WriteLine(" - hjælp    Viser disse beskeder.");
          Console.WriteLine(" - status   Viser byens status.");
          Console.WriteLine(" - vælg     Vælg en mulighed, fx: vælg 1.");
          Console.WriteLine(" - tag      Læg dokumentet i din mappe.");
          Console.WriteLine(" - mappe    Læs dokumenter der findes i din mappe.");
          Console.WriteLine(" - kig      Kig rundt og se hvor du er.");
          break;
        default:
        Console.Clear();
          Console.WriteLine("Hovsa! Jeg forstår ikke '"+command+"' 😕");
          break;
      }
    }
    Console.WriteLine("Game over");
  }
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}

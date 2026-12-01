/* Main class for launching the game
THE FRONT END THAT ALLOWS INPUTS THAT CONNECTS TO THE BACKEND
MEANING, USER WRITES SOMETHING AND CODE RUNS OFF OF IT.

 */

class Game {
  static World    world    = new World();
  static City     city     = new City(50,50,50);
  static Context  context  = new Context(world.GetEntry(), city, world);  
  
  static void Main (string[] args) {
      Console.WriteLine("+----------------------------------+");
      Console.WriteLine("| \x1b[1mVelkommen til borgmesterens by!\x1b[0m  |");
      Console.WriteLine("+----------------------------------+\n");    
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
            Console.WriteLine("Jeg ved ikke hvor det ligger for søren 🤔");
            continue;
          }
          context.Transition(parameters[0]);
          break; 
          case "tag":
          Console.Clear();
          Document? document = context.Take();
          if(document != null){
              Console.WriteLine("Du tog "+document.GetName()+"");
              Console.Write("\nskriv '");
              Console.ForegroundColor = ConsoleColor.Yellow;
              Console.Write("mappe");
              Console.ResetColor();
              Console.WriteLine("' for at se din mappe");
          } else {
              Console.ForegroundColor = ConsoleColor.DarkRed;
              Console.WriteLine("Der findes ikke en dokument der kan tages.");
              Console.ResetColor();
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
        Console.WriteLine(" - \x1b[93mstop\x1b[0m     Stop spillet.");
        Console.WriteLine(" - \x1b[93mudgang\x1b[0m   Stop spillet.");
        Console.WriteLine(" - \x1b[93mfarvel\x1b[0m   Stop spillet.");
        Console.WriteLine(" - \x1b[93mgå\x1b[0m       Gå til et område.");
        Console.WriteLine(" - \x1b[93mhjælp\x1b[0m    Viser disse beskeder.");
        Console.WriteLine(" - \x1b[93mstatus\x1b[0m   Viser byens status.");
        Console.WriteLine(" - \x1b[93mvælg\x1b[0m     Vælg en mulighed, fx: vælg 1.");
        Console.WriteLine(" - \x1b[93mtag\x1b[0m      Læg dokumentet i din mappe.");
        Console.WriteLine(" - \x1b[93mmappe\x1b[0m    Læs dokumenter der findes i din mappe.");
        Console.WriteLine(" - \x1b[93mkig\x1b[0m      Kig rundt og se hvor du er.");
          break;
        default:
        Console.Clear();
          Console.WriteLine("Hovsa! Jeg forstår ikke '"+command+"' 😕");
          break;
      }
    }
    Console.WriteLine("Øv bøv, game over 😥");
  }
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}

public class City {
    private int economy;
    private int satisfaction;
    private int co2;
    private List<Option> choices = new List<Option>();    

    public City (int economy, int satisfaction, int co2) {
    this.economy = economy;
    this.satisfaction = satisfaction;
    this.co2 = co2;
    }
    
    public void ApplyOption(Option option) {
        this.economy += option.GetEconomyChange();
        this.satisfaction += option.GetSatisfactionChange();
        this.co2 += option.GetCo2Change();

        choices.Add(option);
    } 
    public string GetStatus (){
        return "--------------\n\x1b[36mØkonomi\x1b[0m: "+economy+"\n\x1b[36mTilfredshed\x1b[0m: "+satisfaction+"\n\x1b[36mCO2\x1b[0m: "+co2+"\n--------------";
    }

    public string GetSummary(){
        string summary = "\nDine Valg:\n";

        foreach(Option option in choices){
            summary += "\n"+option.GetName()+"\n";
            summary += "Økonomi: "+option.GetEconomyChange();
            summary += " | Tilfredshed: "+option.GetSatisfactionChange();
            summary += " | CO2: "+option.GetCo2Change()+"\n";
        }
        
        summary += "\n"+GetStatus()+"\n";
        
        if(this.economy < 25){
            summary += "- dårlig økonomi\n";
        } else {
            summary += "- god økonomi\n";
        }
        if(this.satisfaction < 25){
            summary += "- dårlig tilfredshed\n";
        } else {
            summary += "- god tilfredshed\n";
        }
        if(this.co2 < 25){
            summary += "- dårlig CO2\n";
        } else {
            summary += "- god CO2\n";
        }
        return summary;

    
    }
    public int GetEconomy(){
        return economy;
    }

    public bool HasChosen(string name){
    foreach(Option option in choices){
        if(option.GetName() == name){
            return true;
        }
    }
    return false;
}
}

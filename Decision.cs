/*
Decision class represents a question the player must answer.
Each object contains a question and a list of options the player must choose.
When the player answers the question. the chosen attribute is set to the answer.
*/

class Decision{
    private string question;
    private List<Option> options = new List<Option>();
    private Option? chosen;

    public Decision(string question){
        this.question = question;
    }

    public void AddOption(Option option){
        this.options.Add(option);
    }

    // Returns the question and options to choose from.
    public string Describe(){
        string allOptions = "";
        int optionNumber = 1;

        // build the string by looping through each option and adding them.
        foreach(Option option in options){
            allOptions += "\n\x1b[1m"+optionNumber+". "+option.GetName()+"\x1b[0m\n";
            allOptions += "\x1b[36mØkonomi\x1b[0m: "+ColourChange(option.GetEconomyChange(), true)+"\n";
            allOptions += "\x1b[36mTilfredshed\x1b[0m: "+ColourChange(option.GetSatisfactionChange(), true)+"\n";
            allOptions += "\x1b[36mCO2\x1b[0m: "+ColourChange(option.GetCo2Change(), false)+"\n";

            optionNumber++;
        }
        return this.question+"\n"+allOptions;
    }

    private string ColourChange(int change, bool positiveIsGood){
        if (change == 0){
            return "0";
        }
    
        if (change > 0 && positiveIsGood){
            return "\x1b[92m+"+change+"\x1b[0m";
        }
    
        if (change < 0 && !positiveIsGood){
            return "\x1b[92m"+change+"\x1b[0m";
        }
        
        if (change > 0 && !positiveIsGood){
            return "\x1b[31m+"+change+"\x1b[0m";
        }
        
        return "\x1b[31m"+change+"\x1b[0m";
    }
    
    public Option? Choose(int number){
        // Remember to check in Game.cs if this returns null.
        // null = already answered question or invalid option.
        if(chosen != null){
            return null; // checks if the question has already been answered.
        }
        int index = number - 1;
        if(index < 0 || index >= options.Count){
            return null; // checks if the option chosen is actually an option.
        }
        
        this.chosen = options[index];
        return chosen;
    }

    public bool IsMade(){
        return chosen != null;
    }
    
    public Option? GetChosen(){
        return chosen;
    }
}
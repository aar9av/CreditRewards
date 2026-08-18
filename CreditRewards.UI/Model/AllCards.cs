using System;
using System.Collections.Generic;
using System.Linq;

namespace CreditRewards.UI.Model;

public class AllCards
{
    public string Bank { get; set; }
    public List<string> Cards { get; set; }

    public AllCards(string bank, List<string>? cards = null)
    {
        if (string.IsNullOrWhiteSpace(bank))
        {
            throw new ArgumentException("Bank name cannot be null or whitespace.", nameof(bank));
        }

        Bank = bank;
        Cards = cards != null 
            ? cards.Where(c => !string.IsNullOrWhiteSpace(c)).ToList() 
            : new List<string>();
    }
}

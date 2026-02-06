namespace CommissionManager.Models;

public enum StatutDemande
{
    Nouvelle = 0,
    EnCours = 1,
    Gagnee = 2,
    Perdue = 3
}

public enum StatutCommission
{
    Brouillon = 0,
    Generee = 1,
    Facturee = 2,
    Payee = 3,
    EnRetard = 4
}

public enum StatutFacture
{
    Brouillon = 0,
    Envoyee = 1,
    Payee = 2,
    EnRetard = 3
}

public enum TypeDemande
{
    Contact = 0,
    Devis = 1,
    Reservation = 2,
    Autre = 3
}
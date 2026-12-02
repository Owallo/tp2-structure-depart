using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        ChargeResponse response = stripo.CreateCharge(new ChargeRequest((double)montantEuros, moyen, "EUR"));
        if (response.Status == "succeeded")
        {
            return new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté");
        }
        else
        {
            return new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé ({response.FailureCode})");
        }
    }
}

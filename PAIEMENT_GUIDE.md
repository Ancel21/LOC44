# 💡 GUIDE : Comment accepter les paiements avant création d'entreprise

## 🎯 Solutions recommandées

### 1. Stripe Express (Recommandé ⭐)

**Avantages:**
- Accepte les comptes personnels
- Paiements en ligne sécurisés
- Facile à intégrer
- Commission raisonnable (1,5% + 0,25€)

**Mise en place:**
1. Créer un compte sur https://stripe.com
2. Utiliser votre nom personnel
3. Intégrer Stripe dans l'application
4. Transition facile vers compte entreprise plus tard

**Code d'intégration:**
```typescript
// Frontend
import { loadStripe } from '@stripe/stripe-js';

const stripe = await loadStripe('pk_test_...');
const { error } = await stripe.redirectToCheckout({
  lineItems: [{ price: 'price_xxx', quantity: 1 }],
  mode: 'payment',
  successUrl: 'http://localhost:3000/success',
  cancelUrl: 'http://localhost:3000/cancel',
});
```

### 2. PayPal Business (Simple)

**Avantages:**
- Très connu et rassurant
- Compte gratuit
- Paiements instantanés
- Pas besoin d'entreprise

**Mise en place:**
1. Créer compte PayPal Business
2. Générer boutons de paiement
3. Intégrer via API ou boutons

**Frais:** ~3,4% + 0,35€ par transaction

### 3. Virement bancaire manuel (Gratuit)

**Workflow:**
1. Client réserve sur le site
2. Vous recevez notification email
3. Vous envoyez IBAN + référence unique
4. Client fait virement
5. Vous confirmez manuellement après réception

**Code à ajouter:**
```csharp
// Backend - BookingController.cs
[HttpPost("{id}/send-payment-instructions")]
public async Task<IActionResult> SendPaymentInstructions(Guid id)
{
    var booking = await _bookingService.GetBookingByIdAsync(id);
    var reference = $"BOOKING-{booking.Id.ToString().Substring(0, 8)}";

    var emailBody = $@"
        Bonjour {booking.UserName},

        Pour finaliser votre réservation, effectuez un virement de {booking.TotalAmount}€

        IBAN: FR76 XXXX XXXX XXXX XXXX XXXX XXX
        Référence: {reference}

        ⚠️ Important: Mentionnez bien la référence !
    ";

    await _emailService.SendEmailAsync(booking.UserEmail, "Instructions de paiement", emailBody);
    return Ok();
}
```

### 4. Lydia Pro / Sumup (Mobile)

**Avantages:**
- Application mobile simple
- QR code pour paiement
- Commission faible
- Pas besoin d'entreprise au début

**Lydia:** ~1,5% de commission
**Sumup:** Terminal gratuit, 1,69% par transaction

### 5. Solution hybride (La meilleure ?)

**Phase 1 - Avant entreprise:**
- Réservations via site
- Paiement par virement ou PayPal
- Gestion manuelle

**Phase 2 - Après création entreprise:**
- Intégration Stripe complète
- Paiements automatiques
- Cautions en ligne

## 🔧 Implémentation recommandée

### Option A : Système actuel (Paiement manuel)

Le code actuel est parfait ! Il permet :
1. Client fait demande de réservation
2. Vous recevez notification
3. Vous confirmez ou rejetez
4. Vous envoyez instructions de paiement par email
5. Client paie (virement/PayPal/cash)
6. Vous marquez comme "payé" dans le système

**Rien à coder de plus !** Utilisez les endpoints existants.

### Option B : Ajouter Stripe plus tard

Quand vous aurez l'entreprise :

```bash
npm install @stripe/stripe-js stripe
```

```typescript
// Nouveau service
export const paymentService = {
  async createPaymentIntent(bookingId: string) {
    const response = await api.post('/payments/create-intent', { bookingId });
    return response.data;
  }
};
```

```csharp
// Nouveau controller
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IConfiguration _configuration;

    [HttpPost("create-intent")]
    public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentDto dto)
    {
        var secretKey = _configuration["Stripe:SecretKey"];
        StripeConfiguration.ApiKey = secretKey;

        var options = new PaymentIntentCreateOptions
        {
            Amount = (long)(dto.Amount * 100), // en centimes
            Currency = "eur",
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
            {
                Enabled = true,
            },
        };

        var service = new PaymentIntentService();
        var paymentIntent = await service.CreateAsync(options);

        return Ok(new { clientSecret = paymentIntent.ClientSecret });
    }
}
```

## 💼 Aspect légal

### Avant création d'entreprise

**Autorisé :**
- Ventes occasionnelles
- Auto-entrepreneur immédiat
- Micro-entreprise

**Important :**
- Déclarer les revenus aux impôts
- Conserver toutes les factures
- Limites : ~176k€/an de CA (location meublée)

### Créer une entreprise

**Auto-entrepreneur (Simple) :**
- Gratuit
- En ligne en 15 min
- Charges : ~22% du CA
- Idéal pour démarrer

**SASU/SARL (Plus tard) :**
- Protection juridique
- Image professionnelle
- Plus de flexibilité comptable

**Démarches :**
1. https://www.autoentrepreneur.urssaf.fr
2. Choisir "Location de véhicules"
3. Obtenir SIRET
4. Ouvrir compte pro
5. Mettre à jour site avec mentions légales

## 📋 Mentions légales à ajouter

```html
<!-- Page à créer : /mentions-legales -->
<div>
  <h1>Mentions Légales</h1>

  <h2>Éditeur du site</h2>
  <p>
    [Votre Nom]<br>
    Auto-entrepreneur<br>
    SIRET: [À obtenir]<br>
    Email: contact@votresite.com<br>
    Téléphone: +33 X XX XX XX XX
  </p>

  <h2>Hébergement</h2>
  <p>
    Azure / Vercel / OVH<br>
    [Adresse hébergeur]
  </p>

  <h2>Conditions Générales de Location</h2>
  <p>...</p>
</div>
```

## 🎯 Roadmap paiement

**Semaine 1-4 :** Lancement avec paiement manuel
- Site en ligne
- Réservations par formulaire
- Virements bancaires

**Mois 2 :** Créer auto-entrepreneur
- Démarches URSSAF
- Compte bancaire pro
- Mentions légales

**Mois 3 :** Intégration PayPal
- Boutons paiement
- Semi-automatique

**Mois 6+ :** Stripe complet
- Paiements 100% automatiques
- Cautions en ligne
- Remboursements auto

## 💰 Comparaison des coûts

| Solution | Frais fixes | Frais transaction | Setup |
|----------|-------------|-------------------|-------|
| Virement | 0€ | 0€ | 5 min ⭐ |
| PayPal | 0€ | 3,4% + 0,35€ | 30 min |
| Stripe | 0€ | 1,5% + 0,25€ | 2h |
| Lydia | 0€ | 1,5% | 15 min |
| Cash | 0€ | 0€ | Immédiat ⭐ |

## ✅ Conclusion

**Pour démarrer MAINTENANT :**
1. Utilisez le système actuel avec paiements manuels
2. Mentions : "Paiement par virement ou en personne"
3. Créez auto-entrepreneur dans le mois
4. Ajoutez PayPal en mois 2
5. Stripe en mois 3-6

**Votre plateforme est déjà prête pour ça ! 🚀**

Le code actuel permet tout ce workflow. Il suffit d'ajouter vos coordonnées de paiement dans les emails de confirmation.

---

Des questions ? Je suis là pour vous aider !

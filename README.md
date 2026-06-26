# AccesBlocWebV2

## Configurare locală

Pentru a rula proiectul local:

1. Copiază `appsettings.example.json` și redenumește-l `appsettings.json`
2. Completează cu propriile date:
   - Email Gmail + parolă de aplicație (pentru notificări)
   - Chei Stripe (pentru plăți test)
3. Rulează proiectul cu `dotnet run` sau din Visual Studio (F5)

**Date de test Stripe (card):**
- Număr card: `4242 4242 4242 4242`
- Expirare: `12/29`
- CVC: `123`

**Login admin:**
- Username: `admin`
- Parolă: `admin123`
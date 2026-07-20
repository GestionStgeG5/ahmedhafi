# Formulaire de création d'offre de stage (projet complet et exécutable)

Ce projet est **autonome** : backend (C# / ASP.NET Core / SQLite) + frontend (Vue.js).
Contient UNIQUEMENT la fonctionnalité "Créer une offre" (pas la suppression).

---

## PARTIE 1 : Backend

### Étape 1 - Ouvre un terminal et va dans le dossier Backend
```powershell
cd CreateOfferFeature\Backend
```

### Étape 2 - Restaure les packages
```powershell
dotnet restore
```

### Étape 3 - Crée la migration initiale
```powershell
dotnet ef migrations add InitialCreate
```

### Étape 4 - Applique la migration (crée la base de données)
```powershell
dotnet ef database update
```

### Étape 5 - Lance le backend
```powershell
dotnet run
```
Tu dois voir : `Now listening on: http://localhost:5000`
**Laisse ce terminal ouvert, ne touche à rien dedans.**

Vérifie que ça marche : ouvre `http://localhost:5000/swagger` dans le navigateur.

---

## PARTIE 2 : Frontend

### Étape 1 - Ouvre un NOUVEAU terminal (une fenêtre différente, ne ferme pas le premier)
```powershell
cd CreateOfferFeature\Frontend
```

### Étape 2 - Installe les dépendances
```powershell
npm install
```

### Étape 3 - Lance le frontend
```powershell
npm run dev
```

Ouvre `http://localhost:5173` dans le navigateur.

---

## Résumé (copier-coller)

**Terminal 1 :**
```powershell
cd CreateOfferFeature\Backend
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

**Terminal 2 :**
```powershell
cd CreateOfferFeature\Frontend
npm install
npm run dev
```

---

## Critères d'acceptation couverts
- ✅ Champs : Intitulé (obligatoire), Département (obligatoire), Description (obligatoire), Technologies, Durée en mois, Niveau d'étude, Nombre de postes
- ✅ Validation des champs obligatoires avant soumission (frontend ET backend)
- ✅ Enregistrement en base de données après soumission réussie
- ✅ Message de confirmation visuel (bandeau vert)
- ✅ L'offre créée apparaît immédiatement dans la liste, sans recharger la page
- ✅ Statut par défaut "Publiée" (imposé côté serveur, non modifiable par le client)

## En cas d'erreur
Copie-colle le message d'erreur EXACT du terminal et je corrige.

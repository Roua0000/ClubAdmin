# Rapport PFE Technique - ClubAdmin

## 1. Présentation générale

### 1.1. Intitulé du projet
**ClubAdmin** est une application web de gestion administrative de clubs développée avec **ASP.NET Core MVC** et **.NET 8**.  
Le dépôt contient parfois le nom historique **ClubManager** dans certains fichiers de documentation, mais le nom technique réel du projet, de la solution et du code source est **ClubAdmin**.

### 1.2. Finalité
L'application centralise les opérations administratives liées à plusieurs clubs :
- gestion des membres ;
- affectation des membres aux clubs ;
- suivi des paiements ;
- génération des factures ;
- gestion des ressources matérielles ;
- visualisation des indicateurs et statistiques.

### 1.3. Contexte
Dans une structure associative ou universitaire, la gestion quotidienne est souvent éclatée entre fichiers Excel, documents papier et échanges manuels. Cela crée plusieurs problèmes :
- difficulté à suivre les membres actifs et archivés ;
- absence de vision globale des paiements encaissés et des impayés ;
- manque de traçabilité sur les prêts de ressources ;
- difficulté à rattacher les opérations à un club donné ;
- absence de tableaux de bord pour piloter l'activité.

ClubAdmin répond à ce besoin en réunissant dans une seule application l'administration métier, le suivi opérationnel et la restitution visuelle.

### 1.4. Positionnement fonctionnel
Le produit livré est en réalité plus qu'une simple gestion de club unique. Le code montre un **système multi-clubs** avec :
- une entité `Club` dédiée ;
- une table d'association `MembreClub` ;
- des paiements rattachables à un club ;
- des ressources rattachables à un club ;
- des statistiques globales et statistiques par club.

## 2. Objectifs du projet

### 2.1. Objectif général
Développer une application web de gestion de clubs capable de couvrir le cycle administratif complet d'un membre, depuis son inscription jusqu'au suivi de ses paiements, de ses clubs d'appartenance et de ses emprunts de ressources.

### 2.2. Objectifs spécifiques
- enregistrer et modifier les fiches membres ;
- archiver les membres inactifs sans suppression physique ;
- affecter un membre à un ou plusieurs clubs ;
- gérer les paiements avec état `Payé`, `Impayé` ou `Annulé` ;
- générer automatiquement une facture liée à un paiement ;
- suivre les ressources disponibles, prêtées ou en retard ;
- afficher un tableau de bord global avec indicateurs visuels ;
- produire des statistiques détaillées par club.

## 3. Périmètre fonctionnel

### 3.1. Acteur principal
Le code ne contient **aucun module d'authentification**. L'acteur implicite du système est donc :
- **Administrateur** : utilisateur interne qui accède à toutes les fonctionnalités.

### 3.2. Fonctions couvertes
- Tableau de bord global
- Gestion des membres
- Gestion des clubs
- Gestion des paiements
- Gestion des factures
- Gestion des ressources
- Statistiques analytiques

### 3.3. Fonctions non couvertes
- authentification et gestion des rôles ;
- paiement en ligne ;
- notifications e-mail ou SMS ;
- export PDF natif côté serveur ;
- API REST publique ;
- historique complet des prêts sous forme de journal transactionnel ;
- tests unitaires et tests d'intégration automatisés.

## 4. Analyse fonctionnelle détaillée

### 4.1. Gestion des membres
Le module membres permet :
- la création d'un membre avec nom, prénom, e-mail, téléphone et date d'inscription ;
- la modification de ses données ;
- l'archivage logique via le champ `Archive` ;
- la restauration d'un membre archivé ;
- la consultation d'une fiche détaillée contenant :
  - ses paiements ;
  - ses ressources associées ;
  - ses clubs actifs.

Le module prévoit aussi un filtrage par :
- mot-clé ;
- statut archivé / non archivé ;
- club d'appartenance.

### 4.2. Gestion des clubs
Le module clubs introduit une logique multi-clubs :
- création et modification d'un club ;
- désactivation logique d'un club via le champ `Actif` ;
- couleur d'identification par club ;
- affichage des membres, ressources et paiements d'un club ;
- ajout et retrait de membres dans un club ;
- écran statistique dédié à chaque club.

Le rattachement membre-club est porté par la table `MembreClub`, qui permet :
- une relation plusieurs-à-plusieurs ;
- la mémorisation de la date d'adhésion ;
- le suivi d'un état actif / retiré.

### 4.3. Gestion des paiements
Chaque paiement contient :
- un montant ;
- une date de paiement ;
- un statut ;
- une description ;
- un membre obligatoire ;
- un club optionnel.

Règles métier observées dans le code :
- un paiement doit être lié à un membre valide ;
- un club, s'il est renseigné, doit être actif ;
- lors de la création d'un paiement non annulé, une facture est générée automatiquement si elle n'existe pas ;
- un impayé peut être marqué comme payé ;
- un paiement peut être annulé ;
- les paiements sont filtrables par texte, statut et club.

### 4.4. Gestion des factures
Le module factures repose sur une relation **un-à-un** avec les paiements :
- chaque facture référence un paiement unique ;
- le numéro de facture suit le format `FAC-00001` ;
- la facture contient la date de génération et le montant ;
- les factures peuvent être recherchées par numéro, membre ou e-mail ;
- une vue détaillée permet l'impression via le navigateur.

### 4.5. Gestion des ressources
Une ressource représente un bien ou matériel géré par le club :
- nom ;
- description ;
- disponibilité ;
- date de prêt ;
- date de retour prévue ;
- date de retour réelle ;
- dernier membre lié ;
- club optionnel.

Scénario métier :
1. l'administrateur crée la ressource ;
2. il peut l'affecter à un club ;
3. il lance un prêt à un membre actif ;
4. la ressource devient indisponible ;
5. une date de retour future est exigée ;
6. si la date est dépassée, la ressource apparaît en retard ;
7. lors du retour, la disponibilité repasse à `true` et la date réelle de retour est enregistrée.

### 4.6. Tableau de bord et statistiques
Le tableau de bord global affiche :
- nombre de membres actifs ;
- nombre de membres archivés ;
- nombre total de paiements ;
- nombre d'impayés ;
- nombre total de factures ;
- nombre total de ressources ;
- nombre de ressources disponibles ;
- nombre de ressources empruntées ;
- nombre de ressources en retard ;
- total des recettes payées.

Il affiche aussi :
- les derniers membres inscrits ;
- les derniers impayés ;
- les derniers paiements ;
- les ressources en retard ;
- les statistiques de chaque club.

Le système exploite également **Chart.js** pour des visualisations :
- chiffre d'affaires par club ;
- membres actifs par club ;
- évolution mensuelle du chiffre d'affaires ;
- répartition des statuts de paiement ;
- évolution globale des revenus ;
- statistiques dédiées à chaque club sur 6 mois.

## 5. Cas d'utilisation métier

### 5.1. Parcours membre
1. création du membre ;
2. consultation de sa fiche ;
3. affectation à un ou plusieurs clubs ;
4. enregistrement de ses paiements ;
5. suivi des ressources empruntées ;
6. archivage en fin de cycle.

### 5.2. Parcours paiement
1. sélection d'un membre ;
2. saisie du montant, statut, date et description ;
3. rattachement éventuel à un club ;
4. enregistrement du paiement ;
5. génération automatique d'une facture si le paiement n'est pas annulé ;
6. traitement ultérieur d'un impayé ou annulation si nécessaire.

### 5.3. Parcours ressource
1. création de la ressource ;
2. affectation éventuelle à un club ;
3. prêt à un membre actif ;
4. surveillance de l'échéance ;
5. détection automatique des retards ;
6. enregistrement du retour.

### 5.4. Parcours pilotage par club
1. création d'un club ;
2. ajout des membres ;
3. rattachement des ressources ;
4. saisie des paiements du club ;
5. consultation des statistiques et des tendances.

## 6. Architecture technique

### 6.1. Stack technologique
- **.NET 8**
- **ASP.NET Core MVC**
- **Entity Framework Core 8**
- **SQL Server LocalDB**
- **Bootstrap 5.3.3**
- **Bootstrap Icons 1.11.3**
- **Chart.js 4.4.x**
- **Razor Views**

### 6.2. Architecture logicielle
L'application suit une architecture MVC classique :

```text
Utilisateur
   ->
Razor Views + Bootstrap + JavaScript
   ->
Controllers ASP.NET Core MVC
   ->
Entity Framework Core / AppDbContext
   ->
SQL Server LocalDB
```

### 6.3. Nature de l'architecture
Le projet adopte une architecture légère, pragmatique et cohérente pour un PFE :
- **couche présentation** : vues Razor, CSS, JavaScript, graphiques ;
- **couche application** : contrôleurs MVC qui portent la logique de traitement ;
- **couche persistance** : `AppDbContext`, migrations EF Core, base SQL Server.

Il n'existe pas de couche `Service` ou `Repository` séparée. Les contrôleurs dialoguent directement avec `AppDbContext`.

### 6.4. Configuration du démarrage
Le point d'entrée `Program.cs` configure :
- l'injection de dépendances ;
- l'enregistrement du DbContext ;
- la connexion SQL Server ;
- la résilience réseau via `EnableRetryOnFailure(5, 10s)` ;
- le routage MVC ;
- la gestion des erreurs en production ;
- les fichiers statiques et HTTPS.

## 7. Conception de la base de données

### 7.1. Approche retenue
Le projet suit une approche **Code First** avec **Entity Framework Core**.  
Le schéma est généré à partir des classes métier puis matérialisé par migrations.

### 7.2. Entités principales

| Entité | Rôle |
|---|---|
| `Membre` | représente un adhérent |
| `Club` | représente une structure ou section |
| `MembreClub` | table d'association membre-club |
| `Paiement` | enregistre une cotisation ou un règlement |
| `Facture` | matérialise le document de facturation |
| `Ressource` | représente un bien prêté ou disponible |

### 7.3. Attributs essentiels

#### Membre
- `MembreId`
- `Nom`
- `Prenom`
- `Email`
- `Telephone`
- `DateInscription`
- `Archive`

#### Club
- `ClubId`
- `Nom`
- `Description`
- `Couleur`
- `Actif`

#### MembreClub
- `MembreClubId`
- `MembreId`
- `ClubId`
- `DateAdhesion`
- `Actif`

#### Paiement
- `PaiementId`
- `Montant`
- `DatePaiement`
- `Statut`
- `Description`
- `MembreId`
- `ClubId`

#### Facture
- `FactureId`
- `NumeroFacture`
- `DateGeneration`
- `Montant`
- `PaiementId`

#### Ressource
- `RessourceId`
- `Nom`
- `Description`
- `Disponible`
- `DatePret`
- `DateRetourPrevue`
- `DateRetourReelle`
- `MembreId`
- `ClubId`

### 7.4. Relations entre entités

```text
Membre 1 ----- * Paiement
Paiement 1 --- 1 Facture
Membre 1 ----- * Ressource
Club 1 ------- * Paiement (optionnel)
Club 1 ------- * Ressource (optionnel)
Membre * ----- * Club via MembreClub
```

### 7.5. Contraintes de base de données
- précision monétaire `decimal(18,2)` pour `Paiement.Montant` et `Facture.Montant` ;
- index unique sur `Facture.PaiementId` pour garantir une seule facture par paiement ;
- index unique composite sur `(MembreId, ClubId)` dans `MembreClub` ;
- suppression en cascade entre `Paiement` et `Facture` ;
- mise à `null` des références `ClubId` et `MembreId` sur certaines relations pour préserver l'historique.

### 7.6. Données initiales
Le `DbContext` injecte automatiquement quatre clubs de départ :
- Club Robotique ;
- Club Musique ;
- Club AI ;
- Club Marketing.

## 8. Description détaillée des composants du code

### 8.1. Modèles
Les modèles sont regroupés dans `Models/` et jouent deux rôles :
- définir la structure des données persistées ;
- porter les règles de validation via les annotations.

Exemples :
- `Required` pour les champs obligatoires ;
- `StringLength` pour les limites de saisie ;
- `EmailAddress` pour la validation de l'e-mail ;
- `Range` pour la validité des montants.

### 8.2. Contrôleurs

#### `HomeController`
Responsabilités :
- agrégation des indicateurs globaux ;
- calcul des recettes ;
- chargement des données des graphiques ;
- synthèse des statistiques par club.

#### `MembresController`
Responsabilités :
- CRUD membres ;
- archivage et restauration ;
- filtrage ;
- affectation d'un membre aux clubs ;
- consultation complète d'une fiche membre.

#### `ClubsController`
Responsabilités :
- CRUD clubs ;
- désactivation logique ;
- ajout et retrait des membres ;
- consultation transverse des ressources et finances du club ;
- statistiques avancées par club.

#### `PaiementsController`
Responsabilités :
- création et modification des paiements ;
- filtrage multi-critères ;
- liste des impayés ;
- annulation ;
- marquage comme payé ;
- génération automatique de facture.

#### `FacturesController`
Responsabilités :
- recherche des factures ;
- affichage détaillé ;
- génération manuelle si nécessaire.

#### `RessourcesController`
Responsabilités :
- CRUD ressources ;
- prêt ;
- retour ;
- détection des retards ;
- historique des prêts.

### 8.3. Vues
Les vues Razor sont organisées par domaine :
- `Views/Home`
- `Views/Membres`
- `Views/Clubs`
- `Views/Paiements`
- `Views/Factures`
- `Views/Ressources`
- `Views/Shared`

L'interface est en français et repose sur :
- une barre latérale d'administration ;
- des cartes de statistiques ;
- des tableaux Bootstrap responsives ;
- des badges de statut ;
- des messages `TempData` pour le retour utilisateur.

### 8.4. Front-end
Le style principal est porté par `wwwroot/css/admin.css`.  
Le script `wwwroot/js/admin.js` gère :
- l'ouverture et fermeture de la sidebar sur mobile ;
- la surbrillance du lien actif ;
- les confirmations d'actions sensibles ;
- la fermeture automatique des alertes.

Les vues `Home/Index` et `Clubs/Statistiques` exploitent **Chart.js** pour la BI.

## 9. Règles métier importantes

### 9.1. Règles liées aux membres
- un membre archivé n'est plus proposé dans les sélections actives ;
- par défaut, la liste des membres masque les archivés ;
- l'archivage est une suppression logique, pas physique.

### 9.2. Règles liées aux clubs
- un club supprimé est en réalité désactivé ;
- un membre ne peut pas avoir plusieurs associations identiques actives avec le même club ;
- une affectation retirée peut être réactivée.

### 9.3. Règles liées aux paiements
- le montant doit être strictement positif ;
- le membre est obligatoire ;
- la facture est créée automatiquement sauf si le paiement est annulé ;
- les recettes globales sont calculées uniquement à partir des paiements `Payé`.

### 9.4. Règles liées aux ressources
- une ressource empruntée ne peut pas être supprimée ;
- la date de retour prévue doit être postérieure à la date du jour ;
- une ressource en retard est une ressource non disponible dont la date prévue est dépassée ;
- le retour enregistre la date réelle.

## 10. Ergonomie et expérience utilisateur

Le projet présente une interface moderne d'administration :
- menu latéral fixe sur desktop ;
- comportement responsive sur mobile ;
- écrans denses mais lisibles ;
- usage cohérent des couleurs par statut ;
- badges colorés pour les clubs ;
- alertes de confirmation pour les actions critiques ;
- vue facture imprimable.

L'ergonomie est pensée pour un usage administratif interne, avec accès direct aux listes, filtres et actions rapides.

## 11. Sécurité, validation et robustesse

### 11.1. Validation
Le projet protège la saisie via :
- annotations de validation sur les modèles ;
- `ModelState.IsValid` dans les formulaires ;
- sélecteurs limités aux membres et clubs actifs.

### 11.2. Protection des formulaires
Les actions POST sont décorées avec :
- `ValidateAntiForgeryToken`

Cela protège contre les attaques CSRF sur les formulaires MVC.

### 11.3. Accès aux données
L'utilisation d'Entity Framework Core permet :
- requêtes paramétrées ;
- réduction du risque d'injection SQL ;
- navigation sécurisée via `Include` et LINQ.

### 11.4. Robustesse
Le code utilise fréquemment :
- `AsNoTracking()` pour optimiser les lectures ;
- `NotFound()` sur les ressources absentes ;
- `try/catch` sur les cas de concurrence de mise à jour ;
- `EnableRetryOnFailure` sur la connexion SQL Server.

### 11.5. Limite majeure
L'absence d'authentification signifie que, dans son état actuel, l'application doit être considérée comme un outil d'administration interne non exposé publiquement sans protection supplémentaire.

## 12. Méthodologie de réalisation et proposition de sprints

### 12.1. Important
Le dépôt ne contient pas de backlog Scrum, de board Jira, ni d'historique explicite des sprints.  
La planification ci-dessous est donc une **reconstruction cohérente de type PFE**, basée sur le produit livré.

### 12.2. Sprint 0 - Cadrage et conception
Objectifs :
- formaliser le besoin ;
- choisir l'architecture MVC ;
- préparer le modèle de données initial ;
- configurer l'environnement .NET 8 + EF Core.

Livrables :
- solution ASP.NET Core ;
- `AppDbContext` ;
- première structure des modèles ;
- connexion SQL Server.

### 12.3. Sprint 1 - Gestion des membres
Objectifs :
- créer le module membres ;
- mettre en place CRUD ;
- ajouter l'archivage logique ;
- construire la fiche détaillée membre.

Livrables :
- modèle `Membre` ;
- `MembresController` ;
- vues de création, édition, détail et listing.

### 12.4. Sprint 2 - Paiements et factures
Objectifs :
- gérer les paiements ;
- gérer les statuts ;
- produire les factures ;
- afficher les impayés.

Livrables :
- modèle `Paiement` ;
- modèle `Facture` ;
- génération automatique de facture ;
- contrôleurs et vues financières.

### 12.5. Sprint 3 - Ressources matérielles
Objectifs :
- suivre les ressources ;
- implémenter le prêt et le retour ;
- détecter les retards ;
- sécuriser la suppression.

Livrables :
- modèle `Ressource` ;
- écrans de prêt, retards, historique ;
- règles de disponibilité.

### 12.6. Sprint 4 - Passage au multi-clubs
Objectifs :
- introduire les clubs ;
- rattacher membres, ressources et paiements ;
- créer l'association plusieurs-à-plusieurs ;
- enrichir la navigation.

Livrables :
- modèle `Club` ;
- modèle `MembreClub` ;
- `ClubsController` ;
- migration `AddClubFeature`.

### 12.7. Sprint 5 - BI, statistiques et finition
Objectifs :
- construire le tableau de bord ;
- ajouter les graphiques ;
- améliorer l'UX et le responsive ;
- finaliser la documentation.

Livrables :
- dashboard global ;
- statistiques par club ;
- graphiques Chart.js ;
- interface d'administration finalisée.

## 13. Validation et état technique observé

### 13.1. Validation de compilation
Le projet a été vérifié par compilation le **19 mai 2026** :
- `dotnet build`
- résultat : **succès**
- **0 erreur**
- **0 warning**

### 13.2. Validations fonctionnelles déductibles du code
- création / modification / archivage / restauration de membre ;
- ajout / retrait d'un membre d'un club ;
- création et filtrage des paiements ;
- génération et consultation des factures ;
- prêt, retour et détection des retards ;
- tableaux de bord globaux et statistiques par club.

### 13.3. Limite de validation
Le dépôt ne contient pas de projet de tests automatisés.  
La validation actuelle repose donc essentiellement sur :
- la compilation ;
- la cohérence du code ;
- les scénarios métier implémentés ;
- les vues opérationnelles.

## 14. Points forts du projet

- architecture MVC claire et adaptée à un PFE ;
- bonne couverture fonctionnelle des besoins métier ;
- vraie gestion multi-clubs ;
- intégration de statistiques et graphiques ;
- validations métier présentes ;
- séparation convenable entre modèles, contrôleurs et vues ;
- interface responsive et professionnelle ;
- base de données cohérente avec contraintes utiles.

## 15. Limites et remarques critiques

### 15.1. Limites fonctionnelles
- pas d'authentification ni de rôles ;
- pas d'export PDF serveur réel, seulement impression navigateur ;
- pas de journal détaillé de tous les prêts passés ;
- pas d'envoi automatique de rappels pour impayés ou retards ;
- pas d'import/export Excel ou CSV.

### 15.2. Limites de conception
- la logique métier est concentrée dans les contrôleurs ;
- absence de couche service dédiée ;
- absence de tests unitaires ;
- absence de journalisation métier.

### 15.3. Point d'attention métier
Dans l'état actuel du code, si un paiement déjà facturé est ensuite annulé, la facture n'est pas automatiquement supprimée. Pour un usage réel, il faudrait décider de la règle métier officielle :
- conserver la facture avec statut annulé ;
- générer un avoir ;
- ou interdire l'annulation après facturation.

### 15.4. Point d'attention historique des ressources
Le module "Historique" se base sur les informations stockées sur la ressource elle-même. Il mémorise essentiellement le **dernier cycle de prêt**, et non un historique complet transaction par transaction.

## 16. Perspectives d'amélioration

- ajouter une authentification avec rôles `Admin`, `Trésorier`, `ResponsableClub` ;
- créer une couche `Service` pour isoler les règles métier ;
- générer de vrais PDF de facture ;
- ajouter des notifications d'impayés et de retards ;
- créer une table d'historique des prêts ;
- ajouter des tests unitaires et d'intégration ;
- exposer une API REST ;
- gérer des rapports exportables Excel / CSV ;
- ajouter des tableaux de bord plus avancés par période et par membre.

## 17. Conclusion

ClubAdmin est un projet de gestion administrative complet, bien dimensionné pour un mémoire ou rapport PFE.  
Il ne se limite pas à un CRUD simple : il couvre plusieurs domaines cohérents autour d'un même métier, avec :
- une gestion multi-clubs ;
- un cycle membre complet ;
- un suivi financier ;
- une génération documentaire ;
- une gestion de ressources ;
- un volet analytique.

D'un point de vue académique, le projet permet de démontrer :
- la maîtrise d'ASP.NET Core MVC ;
- l'usage d'Entity Framework Core en Code First ;
- la conception relationnelle ;
- l'implémentation de règles métier ;
- la construction d'une interface web d'administration ;
- l'intégration de la visualisation décisionnelle.

En l'état, ClubAdmin constitue une base sérieuse, exploitable et crédible pour un rapport technique détaillé de type PFE.

## 18. Annexes utiles

### 18.1. Structure principale du projet
```text
ClubAdmin/
|- Controllers/
|- Data/
|- Migrations/
|- Models/
|- Views/
|- wwwroot/
|- Program.cs
|- appsettings.json
|- ClubAdmin.csproj
```

### 18.2. Fichiers techniques clés
- `Program.cs`
- `Data/AppDbContext.cs`
- `Controllers/HomeController.cs`
- `Controllers/MembresController.cs`
- `Controllers/ClubsController.cs`
- `Controllers/PaiementsController.cs`
- `Controllers/FacturesController.cs`
- `Controllers/RessourcesController.cs`
- `Models/Membre.cs`
- `Models/Club.cs`
- `Models/MembreClub.cs`
- `Models/Paiement.cs`
- `Models/Facture.cs`
- `Models/Ressource.cs`
- `Views/Home/Index.cshtml`
- `Views/Clubs/Statistiques.cshtml`
- `wwwroot/css/admin.css`
- `wwwroot/js/admin.js`

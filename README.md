# RazorPagesMovie

Application web **ASP.NET Core Razor Pages** (.NET 10) réalisée à partir du tutoriel Microsoft
« Bien démarrer avec Razor Pages », avec quelques ajouts :

- gestion des films (liste, ajout, modification, suppression) avec **Entity Framework Core** et **SQL Server LocalDB** ;
- une **image** par film ;
- une page **Catalogue** qui affiche les films sous forme de cartes ;
- un **panier** stocké dans un **cookie** du navigateur.

---

## Le panier

### Principe

Le panier est enregistré dans un **cookie** nommé `Cart`, dans le navigateur de l'utilisateur.
Il n'y a pas besoin de compte ni de connexion, et le panier est gardé **30 jours**,
même si on ferme le navigateur ou si on redémarre l'application.

Le cookie contient seulement l'**Id des films** et leur **quantité**, au format JSON :

```json
{"7":2,"8":1}
```

Ici : 2 exemplaires du film n°7 et 1 exemplaire du film n°8.

Le titre, l'image et le **prix** ne sont **jamais** dans le cookie : ils sont toujours relus
dans la base de données. Modifier le cookie à la main ne permet donc pas de changer un prix.

Toute la logique du panier est dans **un seul service** : `Services/CartService.cs`.
Les pages ne touchent jamais au cookie : elles appellent les méthodes du service
(`Add`, `SetQuantity`, `Remove`, `Clear`…), reçu par injection de dépendances.

### Quand je clique sur « Ajouter au panier » (page Catalogue)

1. Le formulaire de la carte envoie l'Id du film :
   `POST /Catalogue?handler=AddToCart&id=7`
2. La méthode `OnPostAddToCartAsync(id)` (`Pages/Catalogue/Index.cshtml.cs`) vérifie
   que le film existe dans la base.
3. Elle appelle `_cart.Add(id)` (`CartService`) :
   - `GetItems()` lit le cookie et le transforme en dictionnaire (**désérialisation**) ;
   - si le film est déjà dans le panier, sa quantité augmente de **1**, sinon il est ajouté avec la quantité **1** ;
   - `Save()` retransforme le dictionnaire en JSON (**sérialisation**) et réécrit le cookie.
4. Un message « … a été ajouté au panier » est préparé (`TempData`).
5. `RedirectToPage()` réaffiche le catalogue (modèle **POST → Redirect → GET** :
   appuyer sur F5 n'ajoute pas le film une deuxième fois).
6. Le compteur **Panier (n)** du menu se met à jour (`Count()`).

### Quand j'ouvre la page Panier

1. Le navigateur envoie automatiquement le cookie `Cart` avec la requête.
2. `OnGetAsync()` (`Pages/Cart/Index.cshtml.cs`) lit le panier avec `_cart.GetItems()`.
3. Elle va chercher les films correspondants dans la base (titre, image, prix).
4. Elle crée une ligne `CartLine` par film (film, quantité, total = prix × quantité)
   et calcule le **total général**.

### Quand je modifie la quantité (page Panier)

1. Je change le nombre dans le champ quantité, puis je clique sur **OK**.
2. Le formulaire envoie l'Id du film et la nouvelle quantité :
   `POST /Cart?handler=Update&id=7` avec `quantity=3`.
3. `OnPostUpdate(id, quantity)` appelle `_cart.SetQuantity(id, quantity)` :
   - la quantité est **remplacée** par la valeur saisie (elle n'est pas ajoutée) ;
   - si la quantité vaut **0 ou moins**, le film est retiré du panier.
4. Le cookie est réécrit, puis la page Panier est réaffichée avec les nouveaux totaux.

### Retirer un film / vider le panier

- **Retirer** : `OnPostRemove(id)` → `_cart.Remove(id)` enlève le film du dictionnaire et réécrit le cookie.
- **Vider le panier** : `OnPostClear()` → `_cart.Clear()` supprime le cookie `Cart`.

### Fichiers concernés

| Fichier | Rôle |
|---|---|
| `Services/CartService.cs` | Lecture / écriture du cookie et règles du panier |
| `Pages/Catalogue/Index.cshtml` + `.cs` | Cartes des films et bouton « Ajouter au panier » |
| `Pages/Cart/Index.cshtml` + `.cs` | Page Panier : tableau, quantité, retirer, vider, total |
| `Pages/Shared/_Layout.cshtml` | Lien « Panier (n) » dans le menu |
| `Program.cs` | Enregistrement du service (`AddHttpContextAccessor`, `AddScoped<CartService>`) |

### Diagramme de classes

![Diagramme de classes du panier](docs/diagramme-classes-panier.png)

### Limites

- Le panier est lié à **un navigateur** : il n'est pas partagé entre deux appareils.
- Si l'utilisateur supprime ses cookies, le panier est perdu.
- Un cookie est limité à environ 4 Ko (suffisant pour quelques films).

---

## Lancer le projet

1. Ouvrir `RazorPagesMovie.slnx` dans Visual Studio.
2. Dans la **Console du Gestionnaire de package**, créer la base de données :
   ```
   Update-Database
   ```
3. Lancer l'application avec **F5**. Les films d'exemple sont ajoutés automatiquement au premier démarrage.

# Rapport de projet — TowerDefence

## 1. Introduction

Dans le cadre du cours de programmation orientée objet, nous avons réalisé un jeu de type Tower Defense en C#, en utilisant le framework graphique Avalonia UI.

L'objectif du projet est de développer un jeu dans lequel le joueur doit protéger une base contre différentes vagues d'ennemis en construisant, en améliorant et en gérant des tours.

Au-delà de la réalisation d'un jeu fonctionnel, ce projet nous permet de mettre en pratique différentes notions abordées durant le cours, notamment :

- L'encapsulation
- L'héritage et le polymorphisme
- Les classes abstraites et les interfaces
- Les principes SOLID
- Les design patterns
- La séparation entre la logique métier et l'interface graphique.

---

## 2. Présentation du jeu

### 2.1. Principe général

Le joueur dispose d'une base à défendre, d'une quantité initiale d'or et d'une carte composée de différentes cases.

La carte comporte quatre types de cases :

- Les cases constructibles
- Les cases constituant le chemin des ennemis
- Le point d'apparition des ennemis
- La base du joueur

Les ennemis apparaissent progressivement et se déplacent vers la base. Le joueur doit placer ses tours de manière stratégique afin de les éliminer avant qu'ils ne l'atteignent.

### 2.2. Les tours

J'ai implémenté trois types de tours possédant des comportements différents.

| Tour | Prix | Comportement |

| BasicTower | 50 | Inflige des dégâts à un seul ennemi. |
| AreaTower | 75 | Inflige des dégâts aux ennemis situés dans une zone autour de la cible. |
| SlowTower | 60 | Inflige des dégâts et ralentit temporairement sa cible. |

Chaque tour possède différentes caractéristiques, telles que sa portée, ses dégâts, sa fréquence de tir et son niveau.

Les tours peuvent être améliorées jusqu'au niveau 3. Chaque amélioration augmente les dégâts de 25 % et la portée de 10 %.

Le coût d'une amélioration est calculé à partir du prix initial de la tour et de son niveau actuel :

```csharp
public int UpgradeCost => Cost * Level / 2;
```

Il est également possible de revendre une tour. Le joueur récupère alors la moitié de la somme totale investie dans sa construction et ses améliorations, arrondie à l'entier inférieur.

```csharp
public int SellValue => TotalInvested / 2;
```

### 2.3. Les ennemis

Trois types d'ennemis sont disponibles.

| Ennemi | Comportement |

| FastEnemy | Ennemi rapide possédant relativement peu de points de vie. |
| TankEnemy | Ennemi lent possédant davantage de points de vie. |
| FlyingEnemy | Ennemi volant se déplaçant directement vers la base sans suivre le chemin terrestre. |

Chaque ennemi possède sa propre vitesse, ses points de vie, sa récompense en or et les dégâts qu'il inflige lorsqu'il atteint la base.

Cette diversité oblige le joueur à adapter sa stratégie en fonction des ennemis rencontrés.

### 2.4. Les stratégies de ciblage

Le joueur peut choisir entre deux stratégies de ciblage pour chacune de ses tours :

- **NearestTargeting** : sélectionne l'ennemi le plus proche de la tour.
- **WeakestTargeting** : sélectionne l'ennemi possédant le moins de points de vie.

Ces stratégies peuvent être modifiées durant la partie.

La sélection de la cible est indépendante du comportement d'attaque de la tour. Une tour de zone peut donc, par exemple, cibler l'ennemi le plus proche ou le plus faible.

### 2.5. Conditions de victoire et de défaite

La victoire est obtenue lorsque toutes les vagues ont été générées, qu'il ne reste aucun ennemi sur la carte et que la base possède encore des points de vie.

La défaite intervient lorsque les points de vie de la base atteignent zéro.

### 2.6. Système de score

Le score récompense à la fois la gestion économique du joueur et sa capacité à protéger sa base.

Il est calculé selon la formule suivante :

**Score = Or restant + (Points de vie restants × 100)**

Cette formule est implémentée dans la classe `GameEngine` :

```csharp
public int Score => Gold + BaseHealth * 100;
```

Par exemple, un joueur terminant une partie avec 250 pièces d'or et 15 points de vie obtient un score de 1750 points.

Les scores sont enregistrés automatiquement après une victoire dans un fichier JSON. Chaque niveau possède son propre classement, permettant de comparer les performances des joueurs sur une même carte.

L'interface affiche les dix meilleurs scores du niveau sélectionné.

---

## 3. Fonctionnalités supplémentaires

En complément des fonctionnalités obligatoires, j'ai développé plusieurs fonctionnalités permettant d'améliorer l'expérience de jeu.

### 3.1. Modification de la vitesse du jeu

J'ai ajouté la possibilité de modifier la vitesse de déroulement de la partie.

Trois vitesses sont disponibles :

- ×1 : vitesse normale ;
- ×2 : vitesse doublée ;
- ×3 : vitesse triplée.

Le fonctionnement repose sur la multiplication du temps écoulé par un facteur de vitesse dans la méthode `Update()` du moteur.

```csharp
dt *= GameSpeed;
```

Cette solution permet d'accélérer simultanément les déplacements des ennemis, leur apparition, les attaques des tours et la durée des effets temporaires.

Les animations sont également actualisées en tenant compte de la vitesse sélectionnée.

L'intérêt de cette fonctionnalité est de permettre au joueur d'accélérer les phases durant lesquelles aucune intervention particulière n'est nécessaire.

### 3.2. Animations des attaques

Afin de rendre les combats plus compréhensibles, j'ai ajouté une représentation visuelle des attaques.

Les attaques simples sont représentées par une ligne entre la tour et sa cible, tandis que les attaques de zone sont représentées par un cercle autour de la cible.

Le modèle transmet les informations relatives à l'attaque à travers un événement. Le ViewModel utilise ensuite ces informations pour créer une animation temporaire.

La logique d'attaque reste ainsi indépendante de sa représentation graphique.

---

## 4. Architecture du projet

### 4.1. Architecture MVVM

Cette architecture permet de séparer les règles du jeu de leur représentation graphique.

#### Model

Le modèle contient les données et la logique métier du jeu.

Il comprend notamment :

- `GameEngine` ;
- `Map` et `Tile` ;
- `Tower` et ses classes dérivées ;
- `Enemy` et ses classes dérivées ;
- `WaveSpawner` ;
- Les stratégies de ciblage ;
- Les effets temporaires.

#### View

La View correspond à l'interface graphique réalisée avec Avalonia UI.

Elle est responsable de l'affichage de la carte, des tours, des ennemis, des animations, des boutons et des informations relatives à la partie.

Elle transmet également les interactions du joueur au ViewModel.

#### ViewModel

Le ViewModel constitue un intermédiaire entre le modèle et la View.

La classe `GameViewModel` expose notamment les informations nécessaires à l'affichage :

- La quantité d'or ;
- Les points de vie de la base ;
- Le score ;
- Les tours et les ennemis présents ;
- L'état actuel de la partie.

Elle expose également des commandes permettant au joueur d'interagir avec le jeu.

Les collections observables et les notifications de changement de propriétés permettent à l'interface de s'actualiser lorsque les données évoluent.

```mermaid
flowchart TD
    V["View — Avalonia UI"]
    VM["ViewModel — GameViewModel"]
    M["Model — GameEngine"]

    V -->|Commandes et interactions| VM
    VM -->|Appels de méthodes| M
    M -->|Données et événements| VM
    VM -->|Data binding| V
```

### 4.2. La boucle de jeu

Le jeu fonctionne en temps réel grâce à un `DispatcherTimer` situé dans le ViewModel.

Ce timer possède un intervalle de 16 millisecondes, correspondant théoriquement à environ 60 actualisations par seconde.

La méthode `OnTick()` calcule le temps réellement écoulé depuis la précédente actualisation, puis appelle la méthode `Update()` du moteur.

Le moteur réalise les opérations suivantes :

1. Génération des nouveaux ennemis ;
2. Déplacement des ennemis et actualisation des effets ;
3. Gestion des ennemis ayant atteint la base ;
4. Actualisation des tours et de leurs attaques ;
5. Suppression des ennemis éliminés et attribution des récompenses ;
6. Vérification des conditions de victoire et de défaite.

Le ViewModel synchronise ensuite les données du modèle avec l'interface.

L'utilisation du temps écoulé, plutôt que d'un déplacement fixe à chaque actualisation, permet de rendre les déplacements et les attaques moins dépendants de la fréquence d'actualisation.

## 5. Diagrammes UML

Les diagrammes suivants représentent les principales classes et interactions du projet.

Afin de préserver leur lisibilité, certains attributs, méthodes secondaires et classes utilitaires ne sont pas représentés.

### 5.1. Diagramme de classes du modèle

```mermaid
classDiagram
    direction TB

    class GameEngine {
        +int Gold
        +int BaseHealth
        +int Score
        +GameState State
        +int GameSpeed
        +Start()
        +Pause()
        +Resume()
        +Update(dt)
        +BuildTower(tower) bool
        +UpgradeTower(tower) bool
        +SellTower(tower) bool
    }

    class Map {
        +int Width
        +int Height
        +IsInside(x, y) bool
    }

    class Tile {
        +TileType Type
        +bool CanBuild
    }

    class Tower {
        <<abstract>>
        +int Level
        +int Cost
        +double Range
        +double Damage
        +double FireRate
        +int UpgradeCost
        +int SellValue
        +Update(dt, enemies)
        +IsInRange(enemy) bool
        #Attack(target, enemies)*
        ~Upgrade() bool
    }

    class BasicTower
    class AreaTower
    class SlowTower

    class Enemy {
        <<abstract>>
        +Vector2 Position
        +double Health
        +double Speed
        +int Reward
        +int BaseDamage
        +bool IsAlive
        +bool HasReachedBase
        +Update(dt)
        +TakeDamage(amount)
        +ApplyEffect(effect)
    }

    class FastEnemy
    class TankEnemy
    class FlyingEnemy

    class IDamageable {
        <<interface>>
        +bool IsAlive
        +TakeDamage(amount)
    }

    class ITargetingStrategy {
        <<interface>>
        +SelectTarget(tower, candidates) Enemy
    }

    class NearestTargeting
    class WeakestTargeting

    class IStatusEffect {
        <<interface>>
        +bool IsExpired
        +Apply(enemy)
        +Update(enemy, dt)
        +Refresh(effect)
    }

    class SlowEffect

    class WaveSpawner {
        +bool IsFinished
        +Update(dt, path)
    }

    class SpawnGroup {
        +int Count
        +double Interval
        +Func Create
    }

    GameEngine --> "1" Map
    GameEngine --> "0..*" Tower
    GameEngine --> "0..*" Enemy
    GameEngine --> "0..1" WaveSpawner

    Map *-- "1..*" Tile
    Tile --> "0..1" Tower

    Tower <|-- BasicTower
    Tower <|-- AreaTower
    Tower <|-- SlowTower

    Enemy <|-- FastEnemy
    Enemy <|-- TankEnemy
    Enemy <|-- FlyingEnemy
    IDamageable <|.. Enemy

    Tower --> "1" ITargetingStrategy
    ITargetingStrategy <|.. NearestTargeting
    ITargetingStrategy <|.. WeakestTargeting

    Enemy --> "0..*" IStatusEffect
    IStatusEffect <|.. SlowEffect
    SlowTower ..> SlowEffect
    Tower ..> Enemy

    WaveSpawner --> "0..*" SpawnGroup
    SpawnGroup ..> Enemy : crée
```

La classe `GameEngine` constitue le point central du modèle. Elle coordonne les différents objets participant à une partie.

Les classes abstraites `Tower` et `Enemy` regroupent les caractéristiques communes de leurs classes dérivées.

Les interfaces permettent de dissocier les comportements spécifiques, notamment le ciblage et les effets temporaires, du fonctionnement général du jeu.

### 5.2. Diagramme de classes de l'architecture MVVM

```mermaid
classDiagram
    direction TB

    namespace Views {
        class GameView
    }

    namespace ViewModels {
        class ViewModelBase
        class MainViewModel

        class GameViewModel {
            +int Gold
            +int BaseHealth
            +int Score
            +GameState State
            +LevelDefinition SelectedLevel
            +Restart()
            +OnBoardClicked(x, y)
            -OnTick()
            -RefreshView()
        }

        class TowerViewModel
        class EnemyViewModel
        class TileViewModel
        class ShotViewModel
        class TowerOptionViewModel
    }

    namespace Models {
        class GameEngine
        class Tower
        class Enemy
        class Tile
        class TowerDefinition
    }

    GameView ..> GameViewModel : Data binding

    MainViewModel --> "1" GameViewModel

    ViewModelBase <|-- MainViewModel
    ViewModelBase <|-- GameViewModel
    ViewModelBase <|-- TowerViewModel
    ViewModelBase <|-- EnemyViewModel
    ViewModelBase <|-- TileViewModel
    ViewModelBase <|-- ShotViewModel
    ViewModelBase <|-- TowerOptionViewModel

    GameViewModel --> "1" GameEngine
    GameViewModel --> "0..*" TowerViewModel
    GameViewModel --> "0..*" EnemyViewModel
    GameViewModel --> "0..*" TileViewModel
    GameViewModel --> "0..*" ShotViewModel
    GameViewModel --> "0..*" TowerOptionViewModel

    TowerViewModel --> Tower
    EnemyViewModel --> Enemy
    TileViewModel --> Tile
    TowerOptionViewModel --> TowerDefinition
```

Ce diagramme met en évidence le sens des dépendances entre les différentes couches.

Les ViewModels connaissent le modèle, mais le modèle ne connaît pas les ViewModels ni les vues.

Cette séparation permet notamment de modifier l'apparence du jeu sans modifier ses règles.

### 5.3. Diagramme de classes de l'extensibilité et de la persistance

```mermaid
classDiagram
    direction TB

    class MainViewModel
    class GameViewModel

    class LevelCatalog {
        +Load(directory)$
    }

    class LevelDefinition {
        +string Name
        +string FilePath
    }

    class LevelLoader {
        +Load(filePath, registry)$ GameEngine
        +Parse(json, registry)$ GameEngine
    }

    class LevelData {
        +int StartingGold
        +int BaseHealth
        +string[] Map
    }

    class WaveData {
        +string Type
        +int Count
        +double Interval
    }

    class EnemyRegistry {
        +Register(type, factory)
        +GetFactory(type)
        +CreateDefault()$
    }

    class TowerRegistry {
        +Register(definition)
        +CreateDefault()$
    }

    class TowerDefinition {
        +string Name
        +int Cost
        +Func Create
    }

    class IScoreRepository {
        <<interface>>
        +Load()
        +Save(entry)
    }

    class JsonScoreRepository {
        -string _filePath
        +Load()
        +Save(entry)
    }

    class ScoreEntry {
        +string PlayerName
        +int Score
        +DateTime Date
    }

    class GameEngine
    class Tower
    class Enemy
    class MapParser
    class WaveSpawner

    MainViewModel ..> LevelCatalog
    MainViewModel ..> TowerRegistry
    MainViewModel ..> JsonScoreRepository
    MainViewModel --> GameViewModel

    LevelCatalog ..> LevelDefinition : crée
    GameViewModel --> "1..*" LevelDefinition
    GameViewModel ..> LevelLoader

    LevelLoader ..> LevelData
    LevelData --> "0..*" WaveData
    LevelLoader ..> MapParser
    LevelLoader ..> WaveSpawner
    LevelLoader ..> GameEngine : crée
    LevelLoader ..> EnemyRegistry

    EnemyRegistry ..> Enemy : factory
    TowerRegistry --> "0..*" TowerDefinition
    TowerDefinition ..> Tower : factory

    GameViewModel --> IScoreRepository
    IScoreRepository <|.. JsonScoreRepository
    IScoreRepository ..> ScoreEntry
```

Ce diagramme présente les mécanismes permettant de charger de nouvelles configurations, d'enregistrer de nouveaux types d'objets et de sauvegarder les scores.

L'utilisation d'une interface pour la sauvegarde permet de rendre le ViewModel indépendant du format de stockage utilisé.

### 5.4. Diagramme de séquence

J'ai choisi de représenter le déroulement d'une attaque de tour pendant une actualisation de la boucle de jeu.

Ce scénario permet d'illustrer les interactions entre le moteur, les ennemis, les tours, les stratégies de ciblage et le ViewModel.

```mermaid
sequenceDiagram
    participant Timer as DispatcherTimer
    participant VM as GameViewModel
    participant GE as GameEngine
    participant WS as WaveSpawner
    participant E as Enemy
    participant T as Tower
    participant S as ITargetingStrategy

    Timer->>VM: OnTick()
    VM->>VM: Calculer dt et actualiser les tirs
    VM->>GE: Update(dt)

    GE->>GE: Appliquer GameSpeed
    GE->>WS: Update(dt, Path)
    WS-->>GE: Nouveaux ennemis

    loop Pour chaque ennemi
        GE->>E: Update(dt)
        E-->>GE: Retour
    end

    GE->>GE: Gérer les ennemis arrivés à la base

    loop Pour chaque tour
        GE->>T: Update(dt, enemies)
        T->>T: Actualiser le cooldown

        alt Tour prête à tirer
            T->>T: Filtrer les ennemis à portée
            T->>S: SelectTarget(this, candidates)
            S-->>T: Cible ou null

            alt Une cible existe
                T->>T: Attack(target, enemies)

                alt Attaque de zone
                    loop Ennemis vivants dans la zone
                        T->>E: TakeDamage(Damage)
                    end
                else Attaque simple ou ralentissante
                    T->>E: TakeDamage(Damage)

                    opt SlowTower
                        T->>E: ApplyEffect(SlowEffect)
                    end
                end

                T->>T: Réinitialiser le cooldown
                T->>GE: Événement Fired
                GE->>VM: Événement TowerFired
                VM->>VM: Créer un ShotViewModel
            else Aucune cible
                Note over T: Aucun tir
            end
        else Cooldown non terminé
            Note over T: Attendre
        end

        T-->>GE: Retour
    end

    GE->>GE: Récompenser et retirer les ennemis morts
    GE->>GE: Vérifier victoire ou défaite
    GE-->>VM: Retour

    opt Victoire
        VM->>VM: SaveScore()
    end

    VM->>VM: Synchroniser les ViewModels
    VM->>VM: RefreshView()

    opt Partie terminée
        VM->>Timer: Stop()
    end
```

Lorsqu'une tour est prête à tirer, elle délègue le choix de sa cible à sa stratégie de ciblage.

Elle exécute ensuite son comportement d'attaque spécifique. L'événement `Fired` permet de transmettre les informations nécessaires à la création d'une animation sans introduire de dépendance vers Avalonia dans le modèle.

### 5.5. Diagramme d'activité

Le diagramme d'activité représente le déroulement général d'une partie ainsi que les différentes décisions prises par le joueur et le moteur.

```mermaid
flowchart TD
    A((Début)) --> B[Charger le catalogue de niveaux]
    B --> C[Charger le niveau sélectionné]
    C --> D[Initialiser la carte, l'or et les PV]
    D --> E[État Ready]

    E --> F{Action du joueur}
    F -->|Changer de niveau ou rejouer| C
    F -->|Gérer une tour| G[Vérifier les conditions et appliquer si autorisé]
    G --> F
    F -->|Démarrer| H[État Playing]

    H --> I{Action ou tick suivant}

    I -->|Pause| J[État Paused]
    J --> K{Action du joueur}
    K -->|Reprendre| H
    K -->|Rejouer| C

    I -->|Rejouer| C
    I -->|Gérer les tours| L[Vérifier et appliquer si autorisé]
    L --> I

    I -->|Tick| M[Calculer dt selon la vitesse]
    M --> N[Faire apparaître les ennemis]
    N --> O[Déplacer les ennemis et actualiser les effets]
    O --> P[Infliger les dégâts à la base et retirer les ennemis arrivés]
    P --> Q[Exécuter les attaques des tours]
    Q --> R[Retirer les ennemis morts et attribuer l'or]

    R --> S{PV de la base inférieurs ou égaux à 0 ?}

    S -->|Oui| T[État Lost]
    S -->|Non| U{Toutes les vagues terminées et aucun ennemi restant ?}

    U -->|Non| V[Actualiser l'interface]
    V --> I

    U -->|Oui| W[État Won]
    W --> X[Calculer et tenter de sauvegarder le score]
    X --> Y[Actualiser le classement si sauvegarde réussie]

    T --> Z[Actualiser l'interface et arrêter la boucle]
    Y --> Z

    Z --> AA{Action du joueur}
    AA -->|Rejouer| C
    AA -->|Changer de niveau| C
    AA -->|Quitter| AB((Fin))
```

Ce diagramme met en évidence la répétition des opérations de la boucle de jeu tant qu'aucune condition de fin de partie n'est satisfaite.

Il représente également la possibilité de mettre la partie en pause, de la recommencer ou de sélectionner un autre niveau.

### 5.6. Diagramme d'états complémentaire

```mermaid
stateDiagram-v2
    [*] --> Ready

    Ready --> Playing : Start()
    Playing --> Paused : Pause()
    Paused --> Playing : Resume()

    Playing --> Won : Vagues terminées et aucun ennemi
    Playing --> Lost : BaseHealth <= 0

    Ready --> Ready : Restart ou changement de niveau
    Playing --> Ready : Restart()
    Paused --> Ready : Restart()
    Won --> Ready : Restart ou changement de niveau
    Lost --> Ready : Restart ou changement de niveau
```

L'utilisation de l'énumération `GameState` permet de représenter explicitement les différents états possibles d'une partie.

Chaque état détermine les actions autorisées. Par exemple, la construction d'une tour est uniquement possible lorsque la partie est prête à démarrer ou en cours.

Lors d'un redémarrage, une nouvelle instance de `GameEngine` est créée afin de réinitialiser complètement la partie.

---

## 6. Notions de programmation orientée objet

### 6.1. L'encapsulation

L'encapsulation consiste à contrôler l'accès aux données internes d'un objet afin de protéger son état et de garantir le respect de ses règles.

En C#, elle est notamment réalisée grâce aux modificateurs d'accès tels que `public`, `private` et `protected`.

Dans mon projet, la quantité d'or du joueur est déclarée de la manière suivante :

```csharp
public int Gold { get; private set; }
```

Cette propriété peut être consultée depuis l'extérieur de la classe `GameEngine`, mais elle ne peut être modifiée que depuis cette classe.

Cela empêche, par exemple, le ViewModel de modifier directement la quantité d'or du joueur lors de la construction d'une tour.

Il doit passer par la méthode `BuildTower()`, qui vérifie que les conditions de construction sont respectées.

L'encapsulation permet donc de protéger les données et de centraliser les règles métier.

### 6.2. L'héritage

L'héritage permet à une classe dérivée de récupérer les caractéristiques et les comportements d'une classe de base.

Dans mon projet, les trois types de tours héritent de la classe abstraite `Tower`.

```csharp
public class BasicTower : Tower
```

Cette classe de base contient les propriétés et comportements communs aux tours, tels que :

- Le prix ;
- Le niveau ;
- La portée ;
- Les dégâts ;
- La fréquence de tir ;
- La gestion des améliorations ;
- La sélection d'une cible.

Les classes dérivées définissent uniquement leurs caractéristiques et leurs comportements spécifiques.

Le même principe est appliqué aux différents types d'ennemis.

Cette organisation réduit la duplication de code et facilite la maintenance.

### 6.3. L'abstraction

L'abstraction consiste à représenter les caractéristiques essentielles d'un objet sans imposer tous les détails de son implémentation.

Une classe abstraite ne peut pas être instanciée directement. Elle peut contenir des propriétés, des méthodes déjà implémentées et des méthodes abstraites devant être redéfinies par ses classes dérivées.

Dans la classe `Tower`, j'ai défini la méthode abstraite suivante :

```csharp
protected abstract void Attack(Enemy target, IEnumerable<Enemy> allEnemies);
```

Toutes les tours doivent posséder un comportement d'attaque, mais ce comportement dépend du type de tour.

La classe abstraite impose donc l'existence de cette méthode tout en laissant ses classes dérivées définir son fonctionnement.

### 6.4. Le polymorphisme

Le polymorphisme permet de manipuler des objets de types différents à travers un type commun.

Dans mon projet, le moteur conserve les différentes tours dans une collection de type `Tower`.

```csharp
private readonly List<Tower> _towers = new();
```

Cette collection peut contenir des instances de `BasicTower`, `AreaTower` et `SlowTower`.

Lors de l'actualisation du jeu, le moteur appelle la même méthode pour chacune des tours :

```csharp
foreach (var tower in _towers)
    tower.Update(dt, _enemies);
```

Le comportement spécifique de chaque attaque est ensuite déterminé par la redéfinition de la méthode `Attack()`.

Le moteur n'a donc pas besoin de connaître le type concret de chaque tour.

Cela permet d'ajouter de nouveaux comportements sans introduire une succession de conditions vérifiant le type des objets.

### 6.5. Les interfaces en C#

Une interface définit un contrat que les classes qui l'implémentent doivent respecter.

Elle permet de spécifier les opérations qu'un objet doit proposer sans imposer la manière dont celles-ci sont réalisées.

Contrairement à une classe abstraite, une interface ne sert généralement pas à partager l'état interne d'une famille d'objets.

En C#, une classe ne peut hériter que d'une seule classe de base, mais elle peut implémenter plusieurs interfaces.

#### Exemple : IStatusEffect

Dans mon projet, l'interface `IStatusEffect` définit le comportement attendu d'un effet temporaire appliqué à un ennemi.

```csharp
public interface IStatusEffect
{
    bool IsExpired { get; }

    void Apply(Enemy enemy);

    void Update(Enemy enemy, double dt);

    void Refresh(IStatusEffect effect);
}
```

Chaque membre possède une responsabilité précise :

| Membre | Responsabilité |

| `IsExpired` | Indique si l'effet est terminé. |
| `Apply()` | Applique initialement l'effet à l'ennemi. |
| `Update()` | Actualise l'effet en fonction du temps écoulé. |
| `Refresh()` | Actualise un effet déjà présent sur l'ennemi. |

La classe `SlowEffect` implémente cette interface.

```csharp
public class SlowEffect : IStatusEffect
```

Lorsqu'un ralentissement est appliqué, la vitesse de déplacement de l'ennemi est divisée par deux.

```csharp
public void Apply(Enemy enemy)
{
    enemy.SpeedMultiplier = 0.5;
}
```

La durée restante est ensuite diminuée à chaque actualisation.

Lorsque l'effet expire, la vitesse normale de l'ennemi est rétablie.

La classe `Enemy` conserve les effets dans une collection du type de l'interface :

```csharp
private readonly List<IStatusEffect> _effects = new();
```

Elle peut donc actualiser tous ses effets de manière générique.

```csharp
foreach (var effect in _effects)
{
    effect.Update(this, dt);
}

_effects.RemoveAll(effect => effect.IsExpired);
```

L'ennemi n'a pas besoin de connaître le fonctionnement interne de chaque effet.

Cette organisation facilite l'ajout d'autres effets, comme des dégâts de poison ou de brûlure.

#### Gestion des effets déjà présents

Lorsqu'un effet est appliqué à un ennemi, celui-ci vérifie si un effet du même type est déjà actif.

Si c'est le cas, la méthode `Refresh()` est utilisée plutôt que d'ajouter une nouvelle instance.

Dans le cas du ralentissement, la durée restante est conservée ou prolongée en fonction de la durée du nouvel effet.

Cela évite qu'un ennemi subisse une multiplication incontrôlée des ralentissements.

#### Autres interfaces utilisées

| Interface | Utilité |

| `ITargetingStrategy` | Définir un contrat commun pour les stratégies de ciblage. |
| `IScoreRepository` | Définir les opérations de sauvegarde et de chargement des scores. |
| `IDamageable` | Représenter un objet pouvant recevoir des dégâts. |

### 6.6. Différence entre une interface et une classe abstraite

| Classe abstraite | Interface |

| Peut partager des attributs et un état interne. | Définit principalement un contrat. |
| Peut fournir des comportements communs. | Permet différentes implémentations d'un comportement. |
| Une classe ne peut hériter que d'une seule classe de base. | Une classe peut implémenter plusieurs interfaces. |
| Représente généralement une famille d'objets. | Représente généralement une capacité ou un comportement. |

J'utilise les classes abstraites `Tower` et `Enemy` pour partager des données et des comportements communs et les interfaces pour représenter des comportements interchangeables, comme les stratégies de ciblage, les effets temporaires et la sauvegarde.

### 6.7. Les delegates et les expressions lambda

Un delegate en C# représente une référence vers une méthode possédant une signature déterminée.

Le type générique `Func` permet de représenter une fonction recevant des paramètres et retournant une valeur.

Dans mon projet, une définition de tour contient notamment une fonction de création.

```csharp
public record TowerDefinition(string Name, int Cost, Func<GridPosition, Tower> Create);
```

Cette fonction reçoit une position et retourne une instance de `Tower`.

Par exemple :

```csharp
pos => new BasicTower(pos)
```

Cette expression lambda permet de transmettre le comportement de création d'une tour sans devoir créer une classe supplémentaire uniquement pour cette opération.

Les mêmes mécanismes sont utilisés dans `EnemyRegistry` pour enregistrer les fonctions de création des ennemis.

---

## 7. Design patterns utilisés

Un design pattern est une solution réutilisable à un problème de conception régulièrement rencontré dans le développement logiciel.

J'ai utilisé plusieurs patterns afin de réduire le couplage entre les classes et de faciliter l'évolution du projet.

### 7.1. Strategy Pattern

#### Problème rencontré

Les tours doivent pouvoir sélectionner leurs cibles selon différents critères.

Une première solution aurait été d'intégrer toutes les stratégies directement dans la classe `Tower` à l'aide de conditions.

Cette solution aurait nécessité de modifier la classe à chaque ajout d'une nouvelle stratégie.

Elle aurait également mélangé la logique d'attaque avec la logique de sélection des cibles.

#### Solution choisie

J'ai utilisé le Strategy Pattern.

Ce pattern consiste à encapsuler différents algorithmes derrière une interface commune afin de pouvoir les rendre interchangeables.

Dans mon projet, cette interface est `ITargetingStrategy`.

```csharp
public interface ITargetingStrategy
{
    Enemy? SelectTarget(Tower tower, IEnumerable<Enemy> candidates);
}
```

Deux implémentations sont disponibles :

- `NearestTargeting` ;
- `WeakestTargeting`.

La classe `Tower` possède une propriété de type `ITargetingStrategy`.

```csharp
public ITargetingStrategy Targeting { get; set; } = new NearestTargeting();
```

Lorsqu'elle doit sélectionner une cible, elle délègue cette opération à sa stratégie.

```csharp
var target = Targeting.SelectTarget(this, inRange);
```

```mermaid
classDiagram
    class Tower
    class ITargetingStrategy {
        <<interface>>
        +SelectTarget(tower, candidates)
    }
    class NearestTargeting
    class WeakestTargeting

    Tower --> ITargetingStrategy
    ITargetingStrategy <|.. NearestTargeting
    ITargetingStrategy <|.. WeakestTargeting
```

#### Justification

Ce pattern permet de modifier la stratégie de ciblage d'une tour durant la partie sans modifier son comportement d'attaque.

Il permet également d'ajouter de nouvelles stratégies sans modifier la logique de `Tower.Update()`.

L'ajout d'une stratégie accessible au joueur nécessiterait toutefois de l'intégrer aux options proposées par le ViewModel.

### 7.2. Template Method Pattern

#### Problème rencontré

Les différents types de tours possèdent des comportements d'attaque spécifiques, mais leur fonctionnement général reste identique.

Toutes les tours doivent notamment :

- Gérer leur temps de recharge ;
- Vérifier les ennemis à portée ;
- Sélectionner une cible ;
- Exécuter une attaque ;
- Réinitialiser leur temps de recharge ;
- Signaler qu'une attaque a été effectuée.

Implémenter ces opérations dans chaque type de tour entraînerait une duplication importante de code.

#### Solution choisie

J'ai utilisé le Template Method Pattern.

Ce pattern consiste à définir le squelette d'un algorithme dans une classe de base tout en permettant aux classes dérivées de personnaliser certaines étapes.

Dans mon projet, la méthode `Update()` de la classe `Tower` représente ce squelette.

```csharp
public void Update(double dt, IEnumerable<Enemy> enemies)
{
    _cooldown -= dt;

    if (_cooldown > 0)
        return;

    var inRange = enemies.Where(e => e.IsAlive && IsInRange(e));

    var target = Targeting.SelectTarget(this, inRange);

    if (target == null)
        return;

    Attack(target, enemies);

    _cooldown = 1.0 / FireRate;

    Fired?.Invoke(this, target.Position);
}
```

L'étape personnalisable est représentée par la méthode abstraite `Attack()`.

Par exemple, la tour simple inflige uniquement des dégâts :

```csharp
protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
{
    target.TakeDamage(Damage);
}
```

La tour ralentissante applique également un effet :

```csharp
protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
{
    target.TakeDamage(Damage);
    target.ApplyEffect(new SlowEffect(1.2));
}
```

#### Justification

Ce pattern permet de centraliser le fonctionnement commun des tours et de limiter les classes dérivées à leurs comportements spécifiques.

Il évite également qu'une nouvelle tour oublie certaines étapes essentielles, telles que la gestion du temps de recharge ou l'émission de l'événement d'attaque.

### 7.3. Repository Pattern

#### Problème rencontré

Le jeu doit sauvegarder les scores de manière persistante.

Une solution aurait été d'intégrer directement la lecture et l'écriture des fichiers JSON dans le ViewModel.

Cependant, cela aurait mélangé la gestion de l'interface avec les détails techniques de la persistance.

#### Solution choisie

J'ai utilisé le Repository Pattern afin d'isoler les opérations de stockage derrière une interface.

```csharp
public interface IScoreRepository
{
    IReadOnlyList<ScoreEntry> Load();

    void Save(ScoreEntry entry);
}
```

La classe `JsonScoreRepository` implémente cette interface et se charge de lire et d'écrire les fichiers JSON.

```mermaid
classDiagram
    class GameViewModel
    class IScoreRepository {
        <<interface>>
        +Load()
        +Save(entry)
    }
    class JsonScoreRepository

    GameViewModel --> IScoreRepository
    IScoreRepository <|.. JsonScoreRepository
```

#### Justification

Le ViewModel utilise les opérations de sauvegarde sans devoir connaître leur implémentation.

Il serait donc possible de remplacer les fichiers JSON par une base de données en créant une nouvelle implémentation de `IScoreRepository` et en l'injectant dans le ViewModel.

Cette séparation facilite également les tests de la persistance.

### 7.4. Observer Pattern et événements C#

#### Problème rencontré

Lorsqu'une tour attaque, l'interface graphique doit pouvoir afficher une animation.

Cependant, le modèle ne doit pas dépendre de l'interface graphique.

#### Solution choisie

J'ai utilisé les événements C#, qui permettent de mettre en œuvre un mécanisme de notification correspondant au principe du Observer Pattern.

La classe `Tower` déclare un événement :

```csharp
public event Action<Tower, Vector2>? Fired;
```

Lorsqu'une attaque est réalisée, cet événement est déclenché.

```csharp
Fired?.Invoke(this, target.Position);
```

Le moteur s'abonne à cet événement lors de la construction d'une tour.

```csharp
tower.Fired += OnTowerFired;
```

Il transmet ensuite l'information à travers son propre événement `TowerFired`.

Le ViewModel peut alors créer une animation correspondant à l'attaque.

```mermaid
flowchart LR
    T[Tower] -->|Fired| G[GameEngine]
    G -->|TowerFired| V[GameViewModel]
    V --> S[ShotViewModel]
```

#### Justification

La tour peut signaler qu'une attaque a eu lieu sans connaître les objets qui réagissent à cette information.

Ce mécanisme réduit le couplage entre le modèle et l'interface.

Lorsqu'une tour est revendue ou qu'une partie est réinitialisée, les abonnements concernés sont retirés afin d'éviter de conserver inutilement des références ou des notifications.

### 7.5. Mécanisme de factories et registres

#### Problème rencontré

Le chargement des niveaux nécessite de créer différents types d'ennemis à partir d'un identifiant présent dans un fichier JSON.

De même, l'interface doit proposer les différents types de tours disponibles.

Une création centralisée dans de grandes structures conditionnelles aurait rendu l'ajout de nouveaux types plus contraignant.

#### Solution choisie

J'ai introduit des registres contenant des fonctions de création.

La classe `EnemyRegistry` associe un identifiant à une fonction capable de créer un ennemi.

```csharp
private readonly Dictionary<string, Func<IEnumerable<Vector2>, Enemy>> _factories = new();
```

Les ennemis sont enregistrés de la manière suivante :

```csharp
registry.Register("fast", p => new FastEnemy(p));
registry.Register("tank", p => new TankEnemy(p));
registry.Register("flying", p => new FlyingEnemy(p));
```

La classe `TowerRegistry` utilise une approche similaire pour les tours, à travers les objets `TowerDefinition`.

#### Justification

La création des objets est séparée de leur utilisation.

Le moteur et le chargeur de niveaux peuvent manipuler les objets à travers leurs types de base sans connaître toutes leurs classes concrètes.

L'ajout d'un nouveau type nécessite principalement la création d'une classe et son enregistrement dans le registre correspondant.

Cette approche repose sur des factories sous forme de delegates. Elle ne constitue pas nécessairement une implémentation stricte du Factory Method Pattern classique.

---

## 8. Application des principes SOLID

Les principes SOLID sont cinq principes de conception orientée objet visant à améliorer la maintenabilité, l'extensibilité et la qualité du code.

### 8.1. Single Responsibility Principle — SRP

Le principe de responsabilité unique indique qu'une classe devrait avoir une seule raison principale de changer.

Dans mon projet, les responsabilités sont réparties entre plusieurs classes.

| Classe | Responsabilité principale |

| `GameEngine` | Coordination de la logique du jeu. |
| `WaveSpawner` | Génération des ennemis. |
| `LevelLoader` | Chargement des configurations. |
| `PathBuilder` | Construction du chemin des ennemis. |
| `JsonScoreRepository` | Persistance des scores. |
| `SlowEffect` | Gestion du ralentissement temporaire. |
| `GameViewModel` | Adaptation de l'état du jeu à l'interface. |

Par exemple, une modification du format de sauvegarde des scores concerne principalement `JsonScoreRepository`, sans nécessiter de modifier le moteur du jeu.

Cette séparation facilite la maintenance et la création de tests ciblés.

### 8.2. Open/Closed Principle — OCP

Le principe ouvert/fermé indique qu'une entité logicielle doit être ouverte à l'extension, mais fermée à la modification.

Dans mon projet, les classes abstraites et les interfaces permettent d'ajouter de nouveaux comportements sans modifier les algorithmes principaux.

Par exemple, une nouvelle tour peut hériter de `Tower` et redéfinir `Attack()`.

Le moteur peut ensuite la manipuler comme n'importe quelle autre tour.

De même, un nouvel effet peut implémenter `IStatusEffect` sans nécessiter de modifier la boucle de mise à jour des effets dans `Enemy`.

L'ajout de nouveaux niveaux respecte également ce principe, puisqu'il suffit de créer un fichier JSON compatible.

Une limite subsiste cependant : les nouveaux types de tours et d'ennemis doivent être enregistrés dans leurs registres respectifs.

Le principe est donc principalement respecté au niveau de la logique métier, tandis que la configuration des types disponibles doit encore être adaptée.

### 8.3. Liskov Substitution Principle — LSP

Le principe de substitution de Liskov indique qu'un objet d'une classe dérivée doit pouvoir remplacer un objet de sa classe de base sans compromettre le fonctionnement attendu du programme.

Dans mon projet, le moteur manipule les différentes tours à travers le type `Tower`.

Il peut appeler `Update()` sur chacune d'entre elles, indépendamment de leur type concret.

Les classes dérivées respectent le fonctionnement général défini par la classe abstraite.

Le même principe est appliqué aux ennemis.

Par exemple, un `FlyingEnemy` possède un chemin différent de celui des ennemis terrestres, mais il respecte toujours les comportements attendus d'un `Enemy` :

- Se déplacer ;
- Recevoir des dégâts ;
- Atteindre la base ;
- Fournir une récompense lorsqu'il est éliminé.

Ces exemples illustrent la substituabilité recherchée dans mon architecture.

### 8.4. Interface Segregation Principle — ISP

Le principe de ségrégation des interfaces indique qu'une classe ne devrait pas être obligée de dépendre de méthodes dont elle n'a pas besoin.

J'ai choisi de créer plusieurs interfaces spécialisées plutôt qu'une interface générale regroupant tous les comportements du jeu.

Par exemple, `ITargetingStrategy` contient uniquement la méthode nécessaire à la sélection d'une cible.

L'interface `IScoreRepository` contient uniquement les opérations de chargement et de sauvegarde des scores.

L'interface `IDamageable` représente uniquement la capacité à recevoir des dégâts et à indiquer si un objet est vivant.

Chaque interface correspond donc à un besoin précis.

### 8.5. Dependency Inversion Principle — DIP

Le principe d'inversion des dépendances indique que les composants de haut niveau ne devraient pas dépendre directement des détails d'implémentation, mais plutôt d'abstractions.

Dans mon projet, la classe `Tower` dépend de l'interface `ITargetingStrategy` et non d'une stratégie concrète particulière pour sélectionner ses cibles.

De même, `GameViewModel` utilise une référence de type `IScoreRepository`.

La création de l'implémentation concrète `JsonScoreRepository` est réalisée dans `MainViewModel`, qui fournit une fonction de création du repository au ViewModel.

Cette approche permet de remplacer certaines implémentations sans modifier les classes qui les utilisent.

Elle illustre également le mécanisme d'injection de dépendances.

---

## 9. Démonstration de l'extensibilité

L'un des objectifs principaux du projet est de faciliter l'ajout de nouvelles fonctionnalités.

Les exemples suivants présentent des extensions possibles de mon architecture. Ils ne correspondent pas à des fonctionnalités supplémentaires déjà intégrées au jeu.

### 9.1. Ajouter un nouveau type de tour

Nous souhaitons ajouter une tour de type `SniperTower`, possédant une grande portée et des dégâts élevés, mais une faible fréquence de tir.

#### Étape 1 : créer la classe

Nous créons un fichier `SniperTower.cs` dans le dossier `Models/Towers`.

```csharp
using System.Collections.Generic;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers;

public class SniperTower : Tower
{
    public const int Price = 120;

    public override string Color => "Purple";

    public SniperTower(GridPosition position) : base(position, cost: Price)
    {
        Range = 5;
        Damage = 50;
        FireRate = 0.4;
    }

    protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
    {
        target.TakeDamage(Damage);
    }
}
```

Cette classe hérite automatiquement de la gestion des améliorations, de la revente, du ciblage et du temps de recharge.

#### Étape 2 : enregistrer la tour

Dans la méthode `CreateDefault()` de `TowerRegistry`, nous ajoutons :

```csharp
registry.Register(new TowerDefinition("Sniper", SniperTower.Price, pos => new SniperTower(pos)));
```

La nouvelle tour peut alors être proposée automatiquement dans les options de construction, puisque celles-ci sont générées à partir des définitions enregistrées.

La couleur est également récupérée depuis la propriété `Color` de la tour.

Aucune modification de `GameEngine`, de la classe abstraite `Tower` ou des autres types de tours n'est nécessaire.

#### Étape 3 : ajouter un test unitaire

```csharp
[Fact]
public void SniperTower_has_correct_stats()
{
    var tower = new SniperTower(new GridPosition(0, 0));

    Assert.Equal(120, tower.Cost);
    Assert.Equal(5.0, tower.Range);
    Assert.Equal(50.0, tower.Damage);
    Assert.Equal(0.4, tower.FireRate);
}
```

Ce test permet de vérifier que la nouvelle tour possède les caractéristiques attendues.

Des tests complémentaires pourraient vérifier son comportement d'attaque et son intégration au registre.

### 9.2. Ajouter un nouveau type d'ennemi

Nous souhaitons ajouter un ennemi de type `ArmoredEnemy`, possédant davantage de points de vie et une vitesse réduite.

#### Étape 1 : créer la classe

Nous créons un fichier `ArmoredEnemy.cs` dans le dossier `Models/Enemies`.

```csharp
using System.Collections.Generic;

namespace TowerDefence.Models.Enemies;

public class ArmoredEnemy : Enemy
{
    public override string Color => "Silver";

    public ArmoredEnemy(IEnumerable<Vector2> path) : base(
            path,
            maxHealth: 350,
            speed: 0.4,
            reward: 40,
            baseDamage: 5)
    {
    }
}
```

Cette classe bénéficie automatiquement du système de déplacement, de gestion des points de vie et des effets temporaires défini dans `Enemy`.

#### Étape 2 : enregistrer l'ennemi

Dans la méthode `CreateDefault()` de `EnemyRegistry`, nous ajoutons :

```csharp
registry.Register("armored", p => new ArmoredEnemy(p));
```

#### Étape 3 : ajouter l'ennemi dans une vague

Dans un fichier de configuration JSON, nous pouvons ensuite ajouter une vague contenant ce nouveau type d'ennemi.

```json
{
  "type": "armored",
  "count": 5,
  "interval": 2.5
}
```

Le chargeur de niveaux utilise automatiquement la factory associée à l'identifiant `armored`.

Aucune modification de `WaveSpawner`, de `LevelLoader` ou de `GameEngine` n'est nécessaire.

#### Étape 4 : ajouter un test unitaire

```csharp
[Fact]
public void ArmoredEnemy_has_correct_stats()
{
    var path = new[]
    {
        new Vector2(0, 0),
        new Vector2(5, 0)
    };

    var enemy = new ArmoredEnemy(path);

    Assert.Equal(350.0, enemy.Health);
    Assert.Equal(0.4, enemy.Speed);
    Assert.Equal(40, enemy.Reward);
    Assert.Equal(5, enemy.BaseDamage);
}
```

### 9.3. Ajouter un nouvel effet temporaire

Grâce à l'interface `IStatusEffect`, il est également possible d'ajouter de nouveaux effets.

Par exemple, un effet de poison pourrait infliger progressivement des dégâts à un ennemi pendant une durée déterminée.

Pour cela, il suffirait de créer une classe `PoisonEffect` implémentant les membres suivants :

- `IsExpired` ;
- `Apply()` ;
- `Update()` ;
- `Refresh()`.

Une tour pourrait ensuite appliquer cet effet en utilisant :

```csharp
target.ApplyEffect(new PoisonEffect(3.0));
```

La classe `Enemy` pourrait gérer cet effet à travers sa collection existante, sans modification de sa boucle de mise à jour des effets.

### 9.4. Ajouter un nouveau niveau

L'ajout d'un niveau ne nécessite aucune nouvelle classe C#.

Il suffit de créer un fichier JSON respectant la structure attendue par `LevelLoader`.

Par exemple, un fichier `level4.json` pourrait contenir :

```json
{
  "startingGold": 150,
  "baseHealth": 20,
  "map": ["S####", "....#", "....B"],
  "waves": [
    {
      "type": "fast",
      "count": 5,
      "interval": 2.0
    },
    {
      "type": "tank",
      "count": 3,
      "interval": 1.5
    }
  ]
}
```

Ce fichier doit être placé dans le dossier `Data` et être disponible dans le dossier de sortie de l'application.

Le catalogue détecte automatiquement le nouveau niveau.

Cet exemple démontre l'intérêt de séparer les données de configuration du code source.

---

## 10. Tests unitaires

### 10.1. Objectif

Les tests unitaires permettent de vérifier automatiquement le comportement de différentes parties du programme.

Grâce à la séparation entre le modèle et l'interface graphique, la majorité des règles du jeu peuvent être testées sans démarrer Avalonia.

### 10.2. Fonctionnalités testées

Les tests couvrent notamment les éléments suivants :

| Composant | Vérifications |

| Carte | Dimensions, validité des cases et parsing. |
| Chemin | Continuité du chemin et gestion des configurations invalides. |
| Ennemis | Déplacements, dégâts et caractéristiques. |
| Tours | Portée, attaques et comportements spécifiques. |
| Stratégies | Sélection correcte des cibles. |
| Effets | Application, actualisation et expiration du ralentissement. |
| Vagues | Apparition progressive des ennemis. |
| Moteur | Construction, économie, états, victoire et défaite. |
| Niveaux | Chargement JSON et détection des fichiers. |
| Scores | Sauvegarde, chargement et classement. |

### 10.3. Exemple de test

Le test suivant vérifie que le catalogue trie correctement les niveaux, y compris lorsque leur numéro dépasse neuf.

```csharp
[Fact]
public void Catalog_sorts_levels_numerically()
{
    CreateFile("level10.json");
    CreateFile("level2.json");
    CreateFile("level1.json");

    var levels = LevelCatalog.Load(_directory);

    Assert.Equal("level1", levels[0].Name);
    Assert.Equal("level2", levels[1].Name);
    Assert.Equal("level10", levels[2].Name);
}
```

Ce test suit les trois étapes du principe Arrange, Act, Assert :

- **Arrange** : préparer les fichiers nécessaires au test ;
- **Act** : exécuter la méthode à tester ;
- **Assert** : vérifier que le résultat correspond au comportement attendu.

### 10.4. Exécution des tests

Les tests peuvent être exécutés depuis la racine du dépôt avec la commande suivante :

```bash
dotnet test TD.Tests/TD.Tests.csproj
```

L'utilisation de tests unitaires permet de détecter rapidement les régressions lorsqu'une nouvelle fonctionnalité est ajoutée ou lorsqu'une partie du code est refactorisée.

---

## 11. Limites et améliorations possibles

Bien que le projet soit conçu pour être extensible, certaines améliorations restent envisageables.

### 11.1. Enregistrement automatique des types

Les nouvelles tours et les nouveaux ennemis doivent actuellement être enregistrés dans leurs registres respectifs.

Une évolution possible serait d'introduire un mécanisme de découverte automatique des classes disponibles.

Cela permettrait d'ajouter de nouveaux types sans modifier les méthodes de configuration des registres.

Cependant, cette solution introduirait également davantage de complexité.

### 11.2. Combinaison des effets temporaires

Le système actuel permet d'appliquer plusieurs types d'effets à un ennemi et d'actualiser les effets déjà présents.

Toutefois, plusieurs effets modifiant simultanément la vitesse nécessiteraient une règle supplémentaire de combinaison des multiplicateurs.

Il serait intéressant de généraliser la gestion des caractéristiques modifiées par les effets.

### 11.3. Équilibrage du jeu

La difficulté des niveaux dépend du nombre d'ennemis, de leurs caractéristiques, de la fréquence de leur apparition et des ressources initiales du joueur.

Des sessions de jeu supplémentaires permettraient d'affiner ces paramètres afin d'obtenir une progression de difficulté plus équilibrée.

### 11.4. Gestion des stratégies de ciblage

Le fonctionnement interne des stratégies est extensible grâce à l'interface `ITargetingStrategy`.

Cependant, les stratégies proposées dans l'interface sont encore définies explicitement dans `TowerViewModel`.

Une amélioration possible serait d'introduire un registre de stratégies, similaire aux registres déjà utilisés pour les tours et les ennemis.

### 11.5. Améliorations fonctionnelles

D'autres fonctionnalités pourraient être ajoutées ultérieurement :

- Un éditeur de cartes ;
- De nouveaux types de tours et d'ennemis ;
- Des boss ;
- Un mode de jeu sans fin ;
- De nouveaux effets temporaires ;
- Des sorts utilisables directement par le joueur.

Ces fonctionnalités pourraient s'appuyer sur l'architecture existante.

---

## 12. Conclusion

Ce projet m'a permis de mettre en pratique différentes notions de programmation orientée objet dans le cadre d'une application concrète.

J'ai développé un jeu de type Tower Defense comprenant plusieurs types de tours et d'ennemis, un système économique, des vagues configurables, plusieurs stratégies de ciblage, des niveaux sélectionnables et une sauvegarde persistante des scores.

L'utilisation de l'architecture MVVM m'a permis de séparer la logique du jeu de son interface graphique, facilitant ainsi la maintenance et les tests.

Les design patterns Strategy, Template Method et Repository, ainsi que les mécanismes de notification et de création d'objets, m'ont permis de résoudre différents problèmes de conception rencontrés durant le développement.

L'application des principes SOLID m'a également amenés à réfléchir à la répartition des responsabilités, au sens des dépendances et à l'extensibilité des différentes classes.

Enfin, la réalisation de tests unitaires m'a permis de vérifier les comportements du jeu et de limiter les risques de régression lors de son évolution.

Ce projet m'a montré que la qualité d'un programme ne dépend pas uniquement de son fonctionnement, mais également de sa structure, de sa lisibilité et de sa capacité à évoluer.

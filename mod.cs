using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Loaders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Json;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Path = System.IO.Path;

namespace mod;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.mightycondor.mxlr";
    public override string Name { get; init; } = "MC-MXLR";
    public override string Author { get; init; } = "Mighty_Condor";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; } = true;
    public override string? License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class AddWeapon(
    ISptLogger<AddWeapon> logger,
    DatabaseService databaseService,
    ModHelper modHelper,
    JsonUtil jsonUtil)
    : IOnLoad
{
    public string modFolderName =  "MC-MXLR";
    public string modFullName =    "Marlin MXLR .308 ME lever-action rifle";

    public Task OnLoad()
    {
        //Trader IDs
        var Traders = new Dictionary<string, string>
        {
            { "prapor",         "54cb50c76803fa8b248b4571" },
            { "therapist",      "54cb57776803fa99248b456e" },
            { "skier",          "58330581ace78e27b8b10cee" },
            { "peacekeeper",    "5935c25fb3acc3127c3d8cd9" },
            { "mechanic",       "5a7c2eca46aef81a7ca2145d" },
            { "ragman",         "5ac3b934156ae10c4430e83c" },
            { "jaeger",         "5c0647fdd443bc2504c2d371" }
        };

        logger.LogWithColor("Loading: " + modFullName, LogTextColor.White, LogBackgroundColor.Magenta);

        //Get the server database and custom database
        var db = databaseService.GetTables();
        var mydb = loadDb();

        //Locales
        addLocales(mydb, db);

        //Items
        foreach (var item in mydb.Templates.Items)
        {
            db.Templates.Items[item.Key] = item.Value;
        }

        //Handbook & Flea Prices
        foreach (var item in mydb.Templates.Handbook.Items)
        {
            db.Templates.Handbook.Items.Add(item);
            db.Templates.Prices[item.Id] = ((Double)item.Price);
        }

        //Presets


        //Traders


        //Mod Compatibility/Conflicts


        //Mastery


        // Inform server we have finished
        return Task.CompletedTask;
    }
    
    private CustomDatabaseTables loadDb()
    {
        //Mod path
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        //Load Items
        string itemsPath = Path.Combine(pathToMod, "database", "templates", "items.json");
        string itemsString = File.ReadAllText(itemsPath);
        Dictionary<MongoId, TemplateItem> Items = jsonUtil.Deserialize<Dictionary<MongoId, TemplateItem>>(itemsString);

        //Console.WriteLine(Items["67c5412bb032bbdb530201ba"].ToString());

        //Load Handbook
        string handbookPath = Path.Combine(pathToMod, "database", "templates", "handbook.json");
        string handbookString = File.ReadAllText(handbookPath);
        CustomHandbookBase Handbook = jsonUtil.Deserialize<CustomHandbookBase>(handbookString);

        //Combine Items and Handbook into Templates object
        CustomTemplates Templates = new CustomTemplates()
        {
            Items = Items,
            Handbook = Handbook
        };

        //Load Locales
        string localesPath = Path.Combine(pathToMod, "database", "locales", "global", "en.json");
        string localesString = File.ReadAllText(localesPath);
        Dictionary<string, string> Locales = jsonUtil.Deserialize<Dictionary<string, string>>(localesString);

        //Load globals
        string globalsPath = Path.Combine(pathToMod, "database", "globals.json");
        string jsonString = File.ReadAllText(globalsPath);
        CustomGlobals Globals = jsonUtil.Deserialize<CustomGlobals>(jsonString);

        //Console.WriteLine(Globals.ItemPresets.ToString());

        CustomDatabaseTables mydb = new CustomDatabaseTables()
        {
            Locales = Locales,
            Templates = Templates,
            Globals = Globals,
        };

        return mydb;
    }

    private void addTraderAssort()
    {

    }

    private void addLocales(CustomDatabaseTables mydb, DatabaseTables db)
    {
        var locales = db.Locales.Global;
        var localesToAdd = mydb.Locales;

        foreach (var (localeName, localeDict) in locales)
        {
            //If the locale is included in the mod, add it
            if (localeName == "en")
            {
                foreach (var entry in localesToAdd)
                {
                    localeDict.AddTransformer(lazyloadedLocaleData =>
                    {
                        lazyloadedLocaleData.Add(entry.Key, entry.Value);
                        return lazyloadedLocaleData;
                    });
                }
            }
        }
    }

    private void addItemCompatibilities()
    {

    }

    private void addItemConflicts()
    {

    }
}

public record CustomDatabaseTables
{
    public virtual required Dictionary<string, string> Locales { get; init; }

    public virtual required CustomTemplates Templates { get; init; }

    //public virtual required Dictionary<MongoId, CustomTrader> Traders { get; init; }

    public virtual required CustomGlobals Globals { get; init; }
}

/*
public record CustomLocaleBase
{
    public virtual required Dictionary<string, string> en { get; init; }
}
*/

public record CustomTemplates
{
    public virtual required Dictionary<MongoId, TemplateItem> Items { get; init; }
    public virtual required CustomHandbookBase Handbook { get; init; }
}

public record CustomTrader
{
    public virtual required TraderAssort Assort { get; set; }
}

public record CustomGlobals
{
    public virtual required Dictionary<MongoId, Preset> ItemPresets { get; init; }
    public virtual required CustomConfig config { get; init; }
}

public record CustomConfig
{
    public virtual required Mastering[] Mastering { get; set; }
}

public record CustomHandbookBase
{
    public virtual required List<HandbookItem> Items { get; init; }

}

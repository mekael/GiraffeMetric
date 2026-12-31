using System.Text.Json;
using GiraffeMetric.Server.Data.Game;

namespace GiraffeMetric.Server.Features.Managers;

public class PurchaeableItemManager
{

    private readonly ILogger _logger;
    private List<PurchaseableItemDefinition> _purchaseableItemDefinitions { get; set; }
    private Dictionary<string, PurchaseableItemDefinition> _typeIdPurchaseableItemDict { get; set; }

    public PurchaeableItemManager(ILogger logger)
    {
        this._logger = logger;
        string rawJson = File.ReadAllText("./Config/Purchaseable.json");
        this._purchaseableItemDefinitions = JsonSerializer.Deserialize<List<PurchaseableItemDefinition>>(rawJson);
        this._typeIdPurchaseableItemDict = this._purchaseableItemDefinitions.ToDictionary(k => k.TypeId, v => v);
    }

    public List<PurchaseableItemDefinition> GetAllPurchaseable()
    {
        return this._purchaseableItemDefinitions;
    }

    public PurchaseableItemDefinition GetItemByTypeId(string typeId)
    {
        bool itemFound = this._typeIdPurchaseableItemDict.TryGetValue(typeId, out var purchaseableItemDefinition);

        this._logger.Log(itemFound ? LogLevel.Information : LogLevel.Error, "Item {TypeId} found : {ItemFound}", typeId, itemFound);


        return purchaseableItemDefinition;
    }
}
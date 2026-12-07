using ItemChanger.Items;
using ItemChanger.Silksong.Items;
using ItemChanger.Silksong.Modules;
using ItemChanger.Silksong.Serialization;
using ItemChanger.Silksong.Tags;
using ItemChanger.Silksong.Tags.SpecialItemTags;
using ItemChanger.Tags;

namespace ItemChanger.Silksong.RawData;

internal static partial class BaseItemList
{
    //red tools
    public static Item Cogfly => ItemChangerSavedItem.Create(
        name: ItemNames.Cogfly,
        id: "Cogwork Flier",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Cogwork_Wheel => ItemChangerSavedItem.Create(
        name: ItemNames.Cogwork_Wheel,
        id: "Cogwork Saw",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Conchcutter => ItemChangerSavedItem.Create(
        name: ItemNames.Conchcutter,
        id: "Conch Drill",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Curveclaw => ItemChangerSavedItem.Create(
        name: ItemNames.Curveclaw,
        id: "Curve Claws",
        type: BaseGameSavedItem.ItemType.ToolItem)
        .WithTag(new RequiredModuleTag<CurveclawProgressionModule>())
        .WithTag(new ProgressiveItemGroupTag() { GroupID = CurveclawProgressionModule.GROUP_ID });
    public static Item Curvesickle => ItemChangerSavedItem.Create(
        name: ItemNames.Curvesickle,
        id: "Curve Claws Upgraded",
        type: BaseGameSavedItem.ItemType.ToolItem,
        // Item granted by the ReplaceCurveclawTag, to preserve tool usages.
        givenByTag: true)
        .WithTag(new RequiredModuleTag<CurveclawProgressionModule>())
        .WithTag(new ProgressiveItemGroupTag() { GroupID = CurveclawProgressionModule.GROUP_ID })
        .WithTag(new ReplaceCurveclawTag());  // Lock and/or replace Curveclaw manually, since the Ant doesn't do it.
    public static Item Delver_s_Drill => ItemChangerSavedItem.Create(
        name: ItemNames.Delver_s_Drill,
        id: "Screw Attack",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Flea_Brew => ItemChangerSavedItem.Create(
        name: ItemNames.Flea_Brew,
        id: "Flea Brew",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Flintslate => ItemChangerSavedItem.Create(
        name: ItemNames.Flintslate,
        id: "Flintstone",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Longpin => ItemChangerSavedItem.Create(
        name: ItemNames.Longpin,
        id: "Harpoon",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Needle_Phial => ItemChangerSavedItem.Create(
        name: ItemNames.Needle_Phial,
        id: "Extractor",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Pimpillo => ItemChangerSavedItem.Create(
        name: ItemNames.Pimpillo,
        id: "Pimpilo",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Plasmium_Phial => ItemChangerSavedItem.Create(
        name: ItemNames.Plasmium_Phial,
        id: "Lifeblood Syringe",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Rosary_Cannon => ItemChangerSavedItem.Create(
        name: ItemNames.Rosary_Cannon,
        id: "Rosary Cannon",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Silkshot__Forge_Daughter => ItemChangerSavedItem.Create(
        name: ItemNames.Silkshot__Forge_Daughter,
        id: "WebShot Forge",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Silkshot__Mount_Fay => ItemChangerSavedItem.Create(
        name: ItemNames.Silkshot__Mount_Fay,
        id: "WebShot Weaver",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Silkshot__Twelfth_Architect => ItemChangerSavedItem.Create(
        name: ItemNames.Silkshot__Twelfth_Architect,
        id: "WebShot Architect",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Snare_Setter => ItemChangerSavedItem.Create(
        name: ItemNames.Snare_Setter,
        id: "Silk Snare",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Sting_Shard => ItemChangerSavedItem.Create(
        name: ItemNames.Sting_Shard,
        id: "Sting Shard",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Straight_Pin => ItemChangerSavedItem.Create(
        name: ItemNames.Straight_Pin,
        id: "Straight Pin",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Tacks => ItemChangerSavedItem.Create(
        name: ItemNames.Tacks,
        id: "Tack",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Threefold_Pin => ItemChangerSavedItem.Create(
        name: ItemNames.Threefold_Pin,
        id: "Tri Pin",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Throwing_Ring => ItemChangerSavedItem.Create(
        name: ItemNames.Throwing_Ring,
        id: "Shakra Ring",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Voltvessels => ItemChangerSavedItem.Create(
        name: ItemNames.Voltvessels,
        id: "Lightning Rod",
        type: BaseGameSavedItem.ItemType.ToolItem);


    //blue tools
    public static Item Claw_Mirror => ItemChangerSavedItem.Create(
        name: ItemNames.Claw_Mirror,
        id: "Dazzle Bind",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Claw_Mirrors => ItemChangerSavedItem.Create(
        name: ItemNames.Claw_Mirrors,
        id: "Dazzle Bind Upgraded",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Druid_s_Eye => ItemChangerSavedItem.Create(
        name: ItemNames.Druid_s_Eye,
        id: "Mosscreep Tool 1",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Druid_s_Eyes => ItemChangerSavedItem.Create(
        name: ItemNames.Druid_s_Eyes,
        id: "Mosscreep Tool 2",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Egg_of_Flealia => ItemChangerSavedItem.Create(
        name: ItemNames.Egg_of_Flealia,
        id: "Flea Charm",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Fractured_Mask => ItemChangerSavedItem.Create(
        name: ItemNames.Fractured_Mask,
        id: "Fractured Mask",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Injector_Band => ItemChangerSavedItem.Create(
        name: ItemNames.Injector_Band,
        id: "Quickbind",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Longclaw => ItemChangerSavedItem.Create(
        name: ItemNames.Longclaw,
        id: "Longneedle",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Magma_Bell => ItemChangerSavedItem.Create(
        name: ItemNames.Magma_Bell,
        id: "Lava Charm",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Memory_Crystal => ItemChangerSavedItem.Create(
        name: ItemNames.Memory_Crystal,
        id: "Revenge Crystal",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Multibinder => ItemChangerSavedItem.Create(
        name: ItemNames.Multibinder,
        id: "Multibind",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Pin_Badge => ItemChangerSavedItem.Create(
        name: ItemNames.Pin_Badge,
        id: "Pinstress Tool",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Pollip_Pouch => ItemChangerSavedItem.Create(
        name: ItemNames.Pollip_Pouch,
        id: "Poison Pouch",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Quick_Sling => ItemChangerSavedItem.Create(
        name: ItemNames.Quick_Sling,
        id: "Quick Sling",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Reserve_Bind => ItemChangerSavedItem.Create(
        name: ItemNames.Reserve_Bind,
        id: "Reserve Bind",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Sawtooth_Circlet => ItemChangerSavedItem.Create(
        name: ItemNames.Sawtooth_Circlet,
        id: "Brolly Spike",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Snitch_Pick => ItemChangerSavedItem.Create(
        name: ItemNames.Snitch_Pick,
        id: "Thief Claw",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Spool_Extender => ItemChangerSavedItem.Create(
        name: ItemNames.Spool_Extender,
        id: "Spool Extender",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Volt_Filament => ItemChangerSavedItem.Create(
        name: ItemNames.Volt_Filament,
        id: "Zap Imbuement",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Warding_Bell => ItemChangerSavedItem.Create(
        name: ItemNames.Warding_Bell,
        id: "Bell Bind",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Weavelight => ItemChangerSavedItem.Create(
        name: ItemNames.Weavelight,
        id: "White Ring",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Wispfire_Lantern => ItemChangerSavedItem.Create(
        name: ItemNames.Wispfire_Lantern,
        id: "Wisp Lantern",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Wreath_of_Purity => ItemChangerSavedItem.Create(
        name: ItemNames.Wreath_of_Purity,
        id: "Maggot Charm",
        type: BaseGameSavedItem.ItemType.ToolItem);


    //yellow tools
    public static Item Ascendant_s_Grip => ItemChangerSavedItem.Create(
        name: ItemNames.Ascendant_s_Grip,
        id: "Wallcling",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Barbed_Bracelet => ItemChangerSavedItem.Create(
        name: ItemNames.Barbed_Bracelet,
        id: "Barbed Wire",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Compass => ItemChangerSavedItem.Create(
        name: ItemNames.Compass,
        id: "Compass",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Dead_Bug_s_Purse => ItemChangerSavedItem.Create(
        name: ItemNames.Dead_Bug_s_Purse,
        id: "Dead Mans Purse",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Magnetite_Brooch => ItemChangerSavedItem.Create(
        name: ItemNames.Magnetite_Brooch,
        id: "Rosary Magnet",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Magnetite_Dice => ItemChangerSavedItem.Create(
        name: ItemNames.Magnetite_Dice,
        id: "Magnetite Dice",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Scuttlebrace => ItemChangerSavedItem.Create(
        name: ItemNames.Scuttlebrace,
        id: "Scuttlebrace",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Shard_Pendant => ItemChangerSavedItem.Create(
        name: ItemNames.Shard_Pendant,
        id: "Bone Necklace",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Shell_Satchel => ItemChangerSavedItem.Create(
        name: ItemNames.Shell_Satchel,
        id: "Shell Satchel",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Silkspeed_Anklets => ItemChangerSavedItem.Create(
        name: ItemNames.Silkspeed_Anklets,
        id: "Sprintmaster",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Spider_Strings => ItemChangerSavedItem.Create(
        name: ItemNames.Spider_Strings,
        id: "Musician Charm",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Thief_s_Mark => ItemChangerSavedItem.Create(
        name: ItemNames.Thief_s_Mark,
        id: "Thief Charm",
        type: BaseGameSavedItem.ItemType.ToolItem);
    public static Item Weighted_Belt => ItemChangerSavedItem.Create(
        name: ItemNames.Weighted_Belt,
        id: "Weighted Anklet",
        type: BaseGameSavedItem.ItemType.ToolItem);
}

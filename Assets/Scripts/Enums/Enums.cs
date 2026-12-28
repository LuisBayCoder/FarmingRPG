
public enum AnimationName
{
    idleDown,
    idleUp,
    idleRight,
    idleLeft,
    walkUp,
    walkDown,
    walkRight,
    walkLeft,
    runUp,
    runDown,
    runRight,
    runLeft,
    useToolUp,
    useToolDown,
    useToolRight,
    useToolLeft,
    swingToolUp,
    swingToolDown,
    swingToolRight,
    swingToolLeft,
    liftToolUp,
    liftToolDown,
    liftToolRight,
    liftToolLeft,
    holdToolUp,
    holdToolDown,
    holdToolRight,
    holdToolLeft,
    pickDown,
    pickUp,
    pickRight,
    pickLeft,
    count
}

public enum CharacterPartAnimator
{
    body,
    arms,
    hair,
    tool,
    hat,
    count
}
public enum PartVariantColour
{
    none,
    count
}

public enum PartVariantType
{
    none,
    carry,
    hoe,
    pickaxe,
    axe,
    scythe,
    wateringCan,
    sword_1, // Added for sword
    count
}
public enum GridBoolProperty
{
    diggable,
    canDropItem,
    canPlaceFurniture,
    isPath,
    isNPCObstacle
}


public enum InventoryLocation
{
    player,
    chest,
    store,
    keyring,
    storage,
    count
}

public enum SceneName
{
    Scene1_Farm,
    Scene2_Field,
    Scene3_Cabin,
    Scene4_Barn,
    Scene5_Store,
    Scene6_Cemetery,
    Scene7_Underworld,
    Scene8_WeirdCemetery,
    Scene9_Mausoleum,
    Scene10_Dungeon,
    Scene11_Town,
    Scene12_Bar,
    Scene13_TheOldFarm,
    Scene14_TheOldFarmRoom_1,
    Scene15_TheOldFarmRoom_2
}

public enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter,
    none,
    count
}


public enum ToolEffect
{
    none,
    watering
}


public enum HarvestActionEffect
{
    deciduousLeavesFalling,
    pineConesFalling,
    choppingTreeTrunk,
    breakingStone,
    reaping,
    none
}

public enum Weather
{
    dry,
    raining,
    snowing,
    none,
    count
}


public enum Direction
{
    up,
    down,
    left,
    right,
    none
}

public enum SoundName
{
    none = 0,
    effectFootstepSoftGround = 10,
    effectFootstepHardGround = 20,
    effectAxe = 30,
    effectPickaxe = 40,
    effectScythe = 50,
    effectHoe = 60,
    effectWateringCan = 70,
    effectBasket = 80,
    effectPickupSound = 90,
    effectRustle = 100,
    effectTreeFalling = 110,
    effectPlantingSound = 120,
    effectPluck = 130,
    effectStoneShatter = 140,
    effectWoodSplinters = 150,
    ambientCountryside1 = 1000,
    ambientCountryside2 = 1010,
    ambientIndoors1 = 1020,
    ambientDungeon1 = 1030,
    musicCalm3 = 2000,
    musicCalm1 = 2010
}

public enum ItemType
{
    //when adding new item types, ensure that the ItemTypeExtensions.GetItemTypesForSorting method is also updated
    //or add to bottom and update the count value
    Seed,
    Commodity,
    Watering_tool,
    Hoeing_tool,
    Chopping_tool,
    Breaking_tool,
    Reaping_tool,
    Collecting_tool,
    Reapable_scenary,
    Furniture,
    Sword_Weapon,
    Note,
    QuestItem,
    Key,
    GoldCoin,
    none,
    count
}

public enum ItemCode
{
    GoldCoin = 10040
}

public enum Facing
{
    none,
    front,
    back,
    right
}

public enum EnemyType //new for enemytype
{
    easy,
    normal,
    hard,
    legendary,
    none
}

public enum QuestObjectType
{
    none,
    enemy,
    item,
    furniture,
    npc,
    count
}

using HarmonyLib;

namespace CUAP;

[HarmonyPatch(typeof(SteamManager), "TryUnlockAchievement")]
// Sends an achievement's respective location after achieving it
class AchievementLocationChecker
{
    static void Prefix(string type, bool force = false)
    {
        Startup.Logger.LogMessage($"Achievement with ID {type} completed.");
        if ((!force && WorldGeneration.world && WorldGeneration.world.biomeOverride == WorldGeneration.OverrideSceneType.Tutorial))
        {
            Startup.Logger.LogMessage("Achievement cannot be checked due to not passing vanilla achievement restrictions.");
            return;
        }
        long locationID = 0;
        switch (type) // no real order to these, it's just in whatever order DNSpy gave them to me in
        {
            case "MILLIONSTOONE":
                locationID = 22318733;
                break;
            case "LEUKOCYTEOVERFLOW":
                locationID = 22318724;
                break;
            case "NOTACAREINTHEWORLD":
                locationID = 22318726;
                break;
            case "SURVIVALVETERAN":
                locationID = 22318736;
                break;
            case "ITREFUSED":
                locationID = 22318725;
                break;
            case "CENTEROFATTENTION":
                locationID = 22318757;
                break;
            case "CONSEQUENCES": // Bright Idea
                locationID = 22318735;
                break;
            case "EXPRESSROUTE":
                locationID = 22318740;
                break;
            case "TOPOFTHEFOODCHAIN":
                locationID = 22318751;
                break;
            case "READINGCOMPREHENSION":
                locationID = 22318727;
                break;
            case "LEVELONEBREACH":
                locationID = 22318731;
                break;
            case "PLAYINGWITHFIRE": // fun fact: this achievement triggers even when the shot fired from the gun is a suicide one
                locationID = 22318728;
                break;
            case "NEURALENHANCEMENT":
                locationID = 22318742;
                break;
            case "DEADMANWALKING":
                locationID = 22318750;
                break;
            case "TRANSHUMANIST":
                locationID = 22318734;
                break;
            case "GOODASNEW":
                locationID = 22318722;
                break;
            case "MINDWIPE": // ...
                locationID = 22318738;
                break;
            case "EXPECTEDOUTCOME":
                locationID = 22318720;
                break;
            case "CONSOLATIONPRIZE":
                locationID = 22318730;
                break;
            case "HEAVYMETAL":
                locationID = 22318739;
                break;
            case "WHATHAVEIDONE":
                locationID = 22318755;
                break;
            case "MYSURVIVALOVERYOURS":
                locationID = 22318737;
                break;
            case "THERMALCAMOUFLAGE":
                locationID = 22318746;
                break;
            case "GRADUATE":
                locationID = 22318741;
                break;
            case "BIOPOD": // Company's Best
                locationID = 22318745;
                break;
            case "COMPANYSWORST":
                locationID = 22318752;
                break;
            case "PACIFIST":
                locationID = 22318758;
                break;
            case "TOBECONTINUED":
                locationID = 22318754;
                break;
            case "CHARWIN0": // Cannon Fodder
                locationID = 22318744;
                break;
            case "CHARWIN1": // The Marksman
                locationID = 22318747;
                break;
            case "CHARWIN2": // The Cannibal
                locationID = 22318753;
                break;
            case "LIGHTFOOTED":
                locationID = 22318723;
                break;
            case "WRONGWAY":
                locationID = 22318721;
                break;
            default:
                Startup.Logger.LogWarning("Unknown achievement completed.");
                break;
        }
        if (locationID != 0)
        {
            APClientClass.ChecksToSend.Add(locationID);
        }
    }
}